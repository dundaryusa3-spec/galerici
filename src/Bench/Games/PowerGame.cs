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
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_f;

[Type730_o(StepKind.Power)]
[ScriptPath("res://src/Bench/Games/PowerGame.cs")]
public class PowerGame : MiniGame
{
	public class Type446_A : Type733_A
	{
		public static readonly StringName field3662_A = "Begin";

		public static readonly StringName field3663_a = "BuildSwitch";

		public static readonly StringName field3664_B = "Mesh";

		public static readonly StringName field3665_b = "SetRocker";

		public static readonly StringName field3666_C = "SetLamp";

		public static readonly StringName field3667_c = "PowerOn";

		public static readonly StringName field3668_D = "ShowSymptom";

		public static readonly StringName field3669_d = "Finish";

		public static readonly StringName field3670_E = "Tick";

		public static readonly StringName field3671_e = "OnInput";

		public static readonly StringName field3672_F = "End";
	}

	public class Type447_a : Type734_a
	{
		public static readonly StringName field3673_A = "PoweredOn";

		public static readonly StringName field3674_a = "Lit";

		public static readonly StringName field3675_B = "Shown";

		public static readonly StringName field3676_b = "SwitchPos";

		public static readonly StringName field3677_C = "Symptom";

		public static readonly StringName field3678_c = "NextButton";

		public static readonly StringName field3679_D = "Sideways";

		public static readonly StringName field3680_d = "_box";

		public static readonly StringName field3681_E = "_rocker";

		public static readonly StringName field3682_e = "_lamp";

		public static readonly StringName field3683_F = "_lampGlow";

		public static readonly StringName field3684_f = "_dial";

		public static readonly StringName field3685_G = "_lampMat";

		public static readonly StringName field3686_g = "_marker";

		public static readonly StringName field3687_H = "_tag";

		public static readonly StringName field3688_h = "_next";

		public static readonly StringName field3689_I = "_on";

		public static readonly StringName field3690_i = "_wasDown";

		public static readonly StringName field3691_J = "_shown";

		public static readonly StringName field3692_j = "_lit";

		public static readonly StringName field3693_K = "_t";

		public static readonly StringName field3694_k = "_noise";

		public static readonly StringName field3695_L = "_layer";

		public static readonly StringName field3696_l = "_beeps";
	}

	public class Type448_B : Type735_B
	{
	}

	private Node3D field3637_A;

	private Node3D field3638_a;

	private MeshInstance3D field3639_A;

	private OmniLight3D field3640_A;

	private OmniLight3D field3641_a;

	private StandardMaterial3D field3642_A;

	private Node3D field3643_B;

	private Type493_f field3644_A;

	private Type1446_h field3645_A;

	private bool field3646_A;

	private bool field3647_a;

	private bool field3648_B;

	private bool field3649_b;

	private float field3650_A;

	private float field3651_a;

	private string field3652_A;

	private int field3653_A;

	private const string field3654_a = "tube_hum_loop";

	private static readonly Color field3655_A = new Color("#4A1C16");

	private static readonly Color field3656_a = new Color("#FF6A2E");

	private static readonly Color field3657_B = new Color("#2A2420");

	private static readonly Color field3658_b = new Color("#E6DCC4");

	[CompilerGenerated]
	private string field3659_B = "";

	[CompilerGenerated]
	private bool field3660_C;

	private const float field3661_B = 0.155f;

	public bool PoweredOn => field3646_A;

	public bool Lit => field3649_b;

	public bool Shown => field3648_B;

	public Vector3 SwitchPos
	{
		get
		{
			if (field3638_a == null)
			{
				return base.Ctx.Method630_B("device");
			}
			return field3638_a.GlobalPosition;
		}
	}

	public string Symptom
	{
		[CompilerGenerated]
		get
		{
			return field3659_B;
		}
		[CompilerGenerated]
		private set
		{
			field3659_B = value;
		}
	}

	public Type1446_h NextButton => field3645_A;

	public bool Sideways
	{
		[CompilerGenerated]
		get
		{
			return field3660_C;
		}
		[CompilerGenerated]
		private set
		{
			field3660_C = value;
		}
	}

	public override void Virtual_A()
	{
		Type1308_t type1308_t = base.Ctx.Ticket?.Resto;
		int num = Type1218_G.Method12004_A(type1308_t, base.StepIndex);
		field3652_A = ((num >= 0) ? type1308_t.Item.Layers[num] : null);
		Symptom = ((type1308_t != null) ? Type1218_G.Method12005_a(type1308_t, base.StepIndex) : Type870_c.Method6855_b("Menyala dan bekerja normal."));
		base.Ctx.Hud.Drawer.Method1055_A(false, false);
		Method3264_b();
		base.Ctx.Hands.Right.Method771_A();
		base.Ctx.Hands.Right.Method772_A(HandPose.Point);
		base.Ctx.Hands.Right.Method800_a(0.03f);
		field3643_B = base.Ctx.Method650_A(SwitchPos + Vector3.Up * 0.002f, 0.016f, Type1419_p.field13943_E);
		field3644_A = new Type493_f();
		base.Ctx.Hud.World.AddChild(field3644_A, forceReadableName: false, InternalMode.Disabled);
		field3644_A.Method3680_A(Type870_c.Method6855_b("Sakelar"), Type493_f.Arrow.Right);
		base.Ctx.Hud.Method899_A(field3644_A, () => SwitchPos, new Vector2(0f - (field3644_A.Size.X * 0.5f + 46f), 0f));
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Daya: mati"));
		string text = BenchHud.Method874_A(Type870_c.Method6855_b("Klik sakelar"), Type1419_p.field13943_E);
		base.Ctx.Hud.Method919_C(Sideways ? Type870_c.Method6859_A("{0} di samping kanan barangnya. Barangnya dinyalakan dengan tutup masih terbuka: kalau masih ada yang salah, langsung kelihatan.", text) : Type870_c.Method6859_A("{0} di depan sasis. Barangnya dinyalakan dengan tutup masih terbuka: kalau masih ada yang salah, langsung kelihatan.", text));
	}

	private void Method3264_b()
	{
		Node3D node3D = base.Ctx.Method641_b("Board");
		Aabb aabb = ((node3D != null) ? base.Ctx.Method645_B(node3D) : new Aabb(base.Ctx.Method630_B("device") - new Vector3(0.13f, 0f, 0.075f), new Vector3(0.26f, 0.03f, 0.15f)));
		Vector3 vector = base.Ctx.Method628_a(new Vector3(aabb.Position.X + aabb.Size.X * 0.66f, base.Ctx.DeskY, aabb.End.Z));
		field3637_A = new Node3D
		{
			Name = "TestSwitch",
			Position = new Vector3(vector.X, 0f, vector.Z + 0.034f)
		};
		Vector3 vector2 = base.Ctx.Method628_a(aabb.GetCenter());
		if (vector.Z + 0.034f - vector2.Z > 0.155f)
		{
			Vector3 vector3 = base.Ctx.Method628_a(new Vector3(aabb.End.X, base.Ctx.DeskY, aabb.Position.Z + aabb.Size.Z * 0.62f));
			field3637_A.Position = new Vector3(vector3.X + 0.05f, 0f, vector3.Z);
			field3637_A.Rotation = new Vector3(0f, (float)Math.PI / 2f, 0f);
			Sideways = true;
		}
		AddChild(field3637_A, forceReadableName: false, InternalMode.Disabled);
		field3637_A.AddChild(Method3265_A(new BoxMesh
		{
			Size = new Vector3(0.056f, 0.012f, 0.03f)
		}, field3657_B, new Vector3(0f, 0.006f, 0f)), forceReadableName: false, InternalMode.Disabled);
		field3637_A.AddChild(Method3265_A(new BoxMesh
		{
			Size = new Vector3(0.026f, 0.002f, 0.02f)
		}, new Color("#8E8778"), new Vector3(-0.008f, 0.013f, 0f), true), forceReadableName: false, InternalMode.Disabled);
		field3638_a = new Node3D
		{
			Name = "Rocker",
			Position = new Vector3(-0.008f, 0.0145f, 0f)
		};
		field3637_A.AddChild(field3638_a, forceReadableName: false, InternalMode.Disabled);
		field3638_a.AddChild(Method3265_A(new BoxMesh
		{
			Size = new Vector3(0.018f, 0.005f, 0.012f)
		}, field3658_b, Vector3.Zero), forceReadableName: false, InternalMode.Disabled);
		field3638_a.AddChild(Method3265_A(new BoxMesh
		{
			Size = new Vector3(0.003f, 0.0054f, 0.008f)
		}, new Color("#B5352A"), new Vector3(0.0055f, 0f, 0f)), forceReadableName: false, InternalMode.Disabled);
		Method3266_A(false);
		field3642_A = new StandardMaterial3D
		{
			AlbedoColor = field3655_A,
			Roughness = 0.35f
		};
		field3639_A = new MeshInstance3D
		{
			Name = "Pilot",
			Mesh = new SphereMesh
			{
				Radius = 0.005f,
				Height = 0.008f,
				RadialSegments = 12,
				Rings = 6
			},
			Position = new Vector3(0.017f, 0.0135f, 0f),
			MaterialOverride = field3642_A
		};
		field3637_A.AddChild(field3639_A, forceReadableName: false, InternalMode.Disabled);
		field3637_A.AddChild(Method3265_A(new CylinderMesh
		{
			TopRadius = 0.0062f,
			BottomRadius = 0.0062f,
			Height = 0.002f,
			RadialSegments = 14
		}, new Color("#8E8778"), new Vector3(0.017f, 0.013f, 0f), true), forceReadableName: false, InternalMode.Disabled);
		field3640_A = new OmniLight3D
		{
			LightColor = field3656_a,
			LightEnergy = 0f,
			OmniRange = 0.09f,
			OmniAttenuation = 1.4f,
			ShadowEnabled = false,
			Position = new Vector3(0.017f, 0.03f, 0f)
		};
		field3637_A.AddChild(field3640_A, forceReadableName: false, InternalMode.Disabled);
		float num = 0.031000001f;
		field3637_A.AddChild(Method3265_A(new BoxMesh
		{
			Size = new Vector3(0.0045f, 0.0045f, num)
		}, new Color("#1B1917"), new Vector3(-0.016f, 0.004f, -0.015f - num * 0.5f)), forceReadableName: false, InternalMode.Disabled);
		Vector3 vector4 = base.Ctx.Method628_a(new Vector3(aabb.Position.X + aabb.Size.X * 0.2f, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * 0.72f));
		field3641_a = new OmniLight3D
		{
			Name = "DialLamp",
			LightColor = new Color("#FFC56A"),
			LightEnergy = 0f,
			OmniRange = 0.14f,
			OmniAttenuation = 1.2f,
			ShadowEnabled = false,
			Position = vector4 + Vector3.Up * 0.03f
		};
		AddChild(field3641_a, forceReadableName: false, InternalMode.Disabled);
	}

	private static MeshInstance3D Method3265_A(Mesh P_0, Color P_1, Vector3 P_2, bool P_3 = false)
	{
		return new MeshInstance3D
		{
			Mesh = P_0,
			Position = P_2,
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = P_1,
				Roughness = (P_3 ? 0.4f : 0.75f),
				Metallic = (P_3 ? 0.7f : 0f)
			}
		};
	}

	private void Method3266_A(bool P_0)
	{
		if (field3638_a != null)
		{
			field3638_a.Rotation = new Vector3(0f, 0f, Mathf.DegToRad(P_0 ? (-11f) : 11f));
		}
	}

	private void Method3267_A(float P_0)
	{
		if (field3642_A != null)
		{
			field3642_A.AlbedoColor = field3655_A.Lerp(field3656_a, P_0);
			field3642_A.EmissionEnabled = P_0 > 0.01f;
			field3642_A.Emission = field3656_a;
			field3642_A.EmissionEnergyMultiplier = 3.2f * P_0;
			if (field3640_A != null)
			{
				field3640_A.LightEnergy = 0.22f * P_0;
			}
			if (field3641_a != null)
			{
				field3641_a.LightEnergy = 0.28f * P_0;
			}
		}
	}

	private void Method3268_C()
	{
		field3646_A = true;
		field3650_A = 0f;
		field3649_b = field3652_A != "sekring";
		Method3266_A(true);
		base.Ctx.Hands.Right.Method804_B();
		if (Type976_p.IsMobile)
		{
			Input.VibrateHandheld(15);
		}
		base.Ctx.Method663_A("ui_click", -2f, 0.7f);
		if (field3643_B != null)
		{
			field3643_B.QueueFree();
			field3643_B = null;
		}
		field3644_A?.Method3681_A();
		base.Ctx.Hud.Method919_C(null);
		base.Ctx.Hud.Method918_b(field3649_b ? Type870_c.Method6855_b("Daya: menyala") : Type870_c.Method6855_b("Daya: mati"));
		switch (field3652_A)
		{
		case "sekring":
			base.Ctx.Method663_A("timer_tick", -6f, 0.6f);
			break;
		case "transistor":
			base.Ctx.Method663_A("power_on", -14f);
			break;
		case "resistor":
			base.Ctx.Method663_A("power_on", -16f);
			break;
		case "elko":
		case "kapasitor":
			base.Ctx.Method663_A("power_on", -8f);
			base.Ctx.Method664_A("tube_hum_loop", 4f);
			break;
		default:
			base.Ctx.Method663_A("power_on", -6f);
			break;
		}
	}

	private void Method3269_c()
	{
		field3648_B = true;
		base.Ctx.Fault.Method1881_D(base.Step);
		Type1308_t type1308_t = base.Ctx.Ticket?.Resto;
		bool flag = field3652_A == null;
		Type214_p type214_p = new Type214_p(20, 24)
		{
			Name = "PowerCard",
			MouseFilter = Control.MouseFilterEnum.Stop
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		type214_p.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string text = (flag ? Type870_c.Method6855_b("NYALA!") : Type870_c.Method6855_b("MASIH RUSAK"));
		vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 28, (flag ? Type1419_p.field13945_F : Type1419_p.field13950_h).Lightened(0.2f), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Symptom, 40, flag ? Type1419_p.field13945_F.Lightened(0.25f) : Type1419_p.field13956_k, true);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.CustomMinimumSize = new Vector2(720f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (!flag && type1308_t != null)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.RestoNamesFaults)
			{
				Type1159_s type1159_s = Type1161_t.Method11170_a(field3652_A);
				if (type1159_s != null)
				{
					int num = Type1218_G.Method12004_A(type1308_t, base.StepIndex) + 1;
					vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Kerusakan {0}: {1}", num, Type870_c.Method6855_b(type1159_s.Fault)), 26, Type1419_p.field13950_h.Lightened(0.2f), true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
				}
			}
		}
		field3645_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Yellow, 26, Method3270_D);
		field3645_A.Name = "PowerNext";
		field3645_A.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
		field3645_A.CustomMinimumSize = new Vector2(220f, 0f);
		vBoxContainer.AddChild(field3645_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method896_A(HudSlot.Top, type214_p);
		base.Ctx.Method663_A(flag ? "quiz_correct" : "quiz_wrong", flag ? (-8) : (-12));
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Baca apa yang terjadi, lalu tekan {0}. Sakelarnya dimatikan lagi sebelum kamu lanjut bekerja.", BenchHud.Method874_A(Type870_c.Method6855_b("Lanjut"), Type1419_p.field13943_E)));
	}

	private void Method3270_D()
	{
		if (!base.Finished && field3648_B)
		{
			Method3266_A(false);
			Method3267_A(0f);
			field3649_b = false;
			base.Ctx.Method666_c("tube_hum_loop");
			base.Ctx.Method663_A("ui_click", -6f, 0.6f);
			base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Daya: mati"));
			Method5656_A(1f);
		}
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		bool mouseDown = base.Ctx.MouseDown;
		bool flag = mouseDown && !field3647_a;
		field3647_a = mouseDown;
		if (!field3646_A)
		{
			if (flag && base.Ctx.Method639_b(SwitchPos) < 70f * (Type976_p.IsMobile ? 1.7f : 1f))
			{
				Method3268_C();
			}
			return;
		}
		field3650_A += num;
		if (field3649_b && !base.Finished)
		{
			float num2 = Mathf.Clamp((field3650_A - 0.15f) / 0.35f, 0f, 1f);
			bool flag2;
			switch (field3652_A)
			{
			case "kotor":
			case "ic":
			case "ic_video":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			if (flag2 && field3650_A > 0.5f)
			{
				field3651_a -= num;
				if (field3651_a <= 0f)
				{
					string text = field3652_A;
					flag2 = ((text == "ic" || text == "ic_video") ? true : false);
					field3651_a = (flag2 ? 0.42f : (0.3f + 0.25f * (float)base.Ctx.Rng.NextDouble()));
					if (field3653_A++ < 7)
					{
						text = field3652_A;
						if ((text == "ic" || text == "ic_video") ? true : false)
						{
							base.Ctx.Method663_A("multimeter_beep", -16f, 0.5f + 0.5f * (float)base.Ctx.Rng.NextDouble());
						}
						else
						{
							base.Ctx.Method663_A("spark_zap", -18f, 0.8f + 0.5f * (float)base.Ctx.Rng.NextDouble());
						}
					}
				}
				num2 *= 0.82f + 0.18f * Mathf.Sin(field3650_A * 31f);
			}
			Method3267_A(num2);
		}
		if (!field3648_B && field3650_A >= 0.9f)
		{
			Method3269_c();
		}
	}

	public override void Virtual_A(InputEvent P_0)
	{
		bool flag = field3648_B;
		if (flag)
		{
			bool flag2 = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (keycode == Key.Space || (ulong)(keycode - 4194309) <= 1uL)) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			Method3270_D();
		}
	}

	public override void Virtual_a()
	{
		base.Ctx.Method666_c("tube_hum_loop");
		base.Ctx.Hands.Right.field897_A = 0.016f;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type446_A.field3662_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type446_A.field3663_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type446_A.field3664_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "mesh", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Mesh"), exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "metal", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type446_A.field3665_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type446_A.field3666_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "k", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type446_A.field3667_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type446_A.field3668_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type446_A.field3669_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type446_A.field3670_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type446_A.field3671_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type446_A.field3672_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type446_A.field3662_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3663_a && P_1.Count == 0)
		{
			Method3264_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3664_B && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method3265_A(VariantUtils.ConvertTo<Mesh>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3])));
			return true;
		}
		if (method == Type446_A.field3665_b && P_1.Count == 1)
		{
			Method3266_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3666_C && P_1.Count == 1)
		{
			Method3267_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3667_c && P_1.Count == 0)
		{
			Method3268_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3668_D && P_1.Count == 0)
		{
			Method3269_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3669_d && P_1.Count == 0)
		{
			Method3270_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3670_E && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3671_e && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type446_A.field3672_F && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3276_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type446_A.field3664_B && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method3265_A(VariantUtils.ConvertTo<Mesh>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<Vector3>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type446_A.field3662_A)
		{
			return true;
		}
		if (method == Type446_A.field3663_a)
		{
			return true;
		}
		if (method == Type446_A.field3664_B)
		{
			return true;
		}
		if (method == Type446_A.field3665_b)
		{
			return true;
		}
		if (method == Type446_A.field3666_C)
		{
			return true;
		}
		if (method == Type446_A.field3667_c)
		{
			return true;
		}
		if (method == Type446_A.field3668_D)
		{
			return true;
		}
		if (method == Type446_A.field3669_d)
		{
			return true;
		}
		if (method == Type446_A.field3670_E)
		{
			return true;
		}
		if (method == Type446_A.field3671_e)
		{
			return true;
		}
		if (method == Type446_A.field3672_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type447_a.field3677_C)
		{
			Symptom = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type447_a.field3679_D)
		{
			Sideways = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type447_a.field3680_d)
		{
			field3637_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type447_a.field3681_E)
		{
			field3638_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type447_a.field3682_e)
		{
			field3639_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type447_a.field3683_F)
		{
			field3640_A = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == Type447_a.field3684_f)
		{
			field3641_a = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == Type447_a.field3685_G)
		{
			field3642_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type447_a.field3686_g)
		{
			field3643_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type447_a.field3687_H)
		{
			field3644_A = VariantUtils.ConvertTo<Type493_f>(in value);
			return true;
		}
		if (name == Type447_a.field3688_h)
		{
			field3645_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type447_a.field3689_I)
		{
			field3646_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type447_a.field3690_i)
		{
			field3647_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type447_a.field3691_J)
		{
			field3648_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type447_a.field3692_j)
		{
			field3649_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type447_a.field3693_K)
		{
			field3650_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type447_a.field3694_k)
		{
			field3651_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type447_a.field3695_L)
		{
			field3652_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type447_a.field3696_l)
		{
			field3653_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type447_a.field3673_A)
		{
			from = PoweredOn;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type447_a.field3674_a)
		{
			from = Lit;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type447_a.field3675_B)
		{
			from = Shown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type447_a.field3676_b)
		{
			value = VariantUtils.CreateFrom<Vector3>(SwitchPos);
			return true;
		}
		if (name == Type447_a.field3677_C)
		{
			value = VariantUtils.CreateFrom<string>(Symptom);
			return true;
		}
		if (name == Type447_a.field3678_c)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(NextButton);
			return true;
		}
		if (name == Type447_a.field3679_D)
		{
			from = Sideways;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type447_a.field3680_d)
		{
			value = VariantUtils.CreateFrom(in field3637_A);
			return true;
		}
		if (name == Type447_a.field3681_E)
		{
			value = VariantUtils.CreateFrom(in field3638_a);
			return true;
		}
		if (name == Type447_a.field3682_e)
		{
			value = VariantUtils.CreateFrom(in field3639_A);
			return true;
		}
		if (name == Type447_a.field3683_F)
		{
			value = VariantUtils.CreateFrom(in field3640_A);
			return true;
		}
		if (name == Type447_a.field3684_f)
		{
			value = VariantUtils.CreateFrom(in field3641_a);
			return true;
		}
		if (name == Type447_a.field3685_G)
		{
			value = VariantUtils.CreateFrom(in field3642_A);
			return true;
		}
		if (name == Type447_a.field3686_g)
		{
			value = VariantUtils.CreateFrom(in field3643_B);
			return true;
		}
		if (name == Type447_a.field3687_H)
		{
			value = VariantUtils.CreateFrom(in field3644_A);
			return true;
		}
		if (name == Type447_a.field3688_h)
		{
			value = VariantUtils.CreateFrom(in field3645_A);
			return true;
		}
		if (name == Type447_a.field3689_I)
		{
			value = VariantUtils.CreateFrom(in field3646_A);
			return true;
		}
		if (name == Type447_a.field3690_i)
		{
			value = VariantUtils.CreateFrom(in field3647_a);
			return true;
		}
		if (name == Type447_a.field3691_J)
		{
			value = VariantUtils.CreateFrom(in field3648_B);
			return true;
		}
		if (name == Type447_a.field3692_j)
		{
			value = VariantUtils.CreateFrom(in field3649_b);
			return true;
		}
		if (name == Type447_a.field3693_K)
		{
			value = VariantUtils.CreateFrom(in field3650_A);
			return true;
		}
		if (name == Type447_a.field3694_k)
		{
			value = VariantUtils.CreateFrom(in field3651_a);
			return true;
		}
		if (name == Type447_a.field3695_L)
		{
			value = VariantUtils.CreateFrom(in field3652_A);
			return true;
		}
		if (name == Type447_a.field3696_l)
		{
			value = VariantUtils.CreateFrom(in field3653_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type447_a.field3680_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3681_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3682_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3683_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3684_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3685_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3686_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3687_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3688_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3689_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3690_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3691_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3692_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type447_a.field3693_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type447_a.field3694_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type447_a.field3695_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type447_a.field3696_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3673_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3674_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3675_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type447_a.field3676_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type447_a.field3677_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type447_a.field3678_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type447_a.field3679_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type447_a.field3677_C, Variant.From<string>(Symptom));
		P_0.AddProperty(Type447_a.field3679_D, Variant.From<bool>(Sideways));
		P_0.AddProperty(Type447_a.field3680_d, Variant.From(in field3637_A));
		P_0.AddProperty(Type447_a.field3681_E, Variant.From(in field3638_a));
		P_0.AddProperty(Type447_a.field3682_e, Variant.From(in field3639_A));
		P_0.AddProperty(Type447_a.field3683_F, Variant.From(in field3640_A));
		P_0.AddProperty(Type447_a.field3684_f, Variant.From(in field3641_a));
		P_0.AddProperty(Type447_a.field3685_G, Variant.From(in field3642_A));
		P_0.AddProperty(Type447_a.field3686_g, Variant.From(in field3643_B));
		P_0.AddProperty(Type447_a.field3687_H, Variant.From(in field3644_A));
		P_0.AddProperty(Type447_a.field3688_h, Variant.From(in field3645_A));
		P_0.AddProperty(Type447_a.field3689_I, Variant.From(in field3646_A));
		P_0.AddProperty(Type447_a.field3690_i, Variant.From(in field3647_a));
		P_0.AddProperty(Type447_a.field3691_J, Variant.From(in field3648_B));
		P_0.AddProperty(Type447_a.field3692_j, Variant.From(in field3649_b));
		P_0.AddProperty(Type447_a.field3693_K, Variant.From(in field3650_A));
		P_0.AddProperty(Type447_a.field3694_k, Variant.From(in field3651_a));
		P_0.AddProperty(Type447_a.field3695_L, Variant.From(in field3652_A));
		P_0.AddProperty(Type447_a.field3696_l, Variant.From(in field3653_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type447_a.field3677_C, out var value))
		{
			Symptom = value.As<string>();
		}
		if (P_0.TryGetProperty(Type447_a.field3679_D, out var value2))
		{
			Sideways = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type447_a.field3680_d, out var value3))
		{
			field3637_A = value3.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3681_E, out var value4))
		{
			field3638_a = value4.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3682_e, out var value5))
		{
			field3639_A = value5.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3683_F, out var value6))
		{
			field3640_A = value6.As<OmniLight3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3684_f, out var value7))
		{
			field3641_a = value7.As<OmniLight3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3685_G, out var value8))
		{
			field3642_A = value8.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3686_g, out var value9))
		{
			field3643_B = value9.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type447_a.field3687_H, out var value10))
		{
			field3644_A = value10.As<Type493_f>();
		}
		if (P_0.TryGetProperty(Type447_a.field3688_h, out var value11))
		{
			field3645_A = value11.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type447_a.field3689_I, out var value12))
		{
			field3646_A = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type447_a.field3690_i, out var value13))
		{
			field3647_a = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type447_a.field3691_J, out var value14))
		{
			field3648_B = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type447_a.field3692_j, out var value15))
		{
			field3649_b = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type447_a.field3693_K, out var value16))
		{
			field3650_A = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type447_a.field3694_k, out var value17))
		{
			field3651_a = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type447_a.field3695_L, out var value18))
		{
			field3652_A = value18.As<string>();
		}
		if (P_0.TryGetProperty(Type447_a.field3696_l, out var value19))
		{
			field3653_A = value19.As<int>();
		}
	}

	[CompilerGenerated]
	private Vector3 Method3285_d()
	{
		return SwitchPos;
	}
}
