using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_L;
using Recovered_Q;
using Recovered_a;
using Recovered_d;
using Recovered_k;
using ServisJaya;

namespace Recovered_c;

[ScriptPath("res://src/UI/Menus/MainMenu.cs")]
public class MainMenu : Control
{
	public class Type1527_A : MethodName
	{
		public static readonly StringName field14467_A = "_Ready";

		public static readonly StringName field14468_a = "BuildMaker";

		public static readonly StringName field14469_B = "BuildCloud";

		public static readonly StringName field14470_b = "BuildRank";

		public static readonly StringName field14471_C = "CornerRoom";

		public static readonly StringName field14472_c = "CloudText";

		public static readonly StringName field14473_D = "ShowCloud";

		public static readonly StringName field14474_d = "BuildRate";

		public static readonly StringName field14475_E = "BuildSupport";

		public static readonly StringName field14476_e = "ShowSupport";

		public static readonly StringName field14477_F = "BuildBugReport";

		public static readonly StringName field14478_f = "CloudTick";

		public static readonly StringName field14479_G = "_ExitTree";

		public static readonly StringName field14480_g = "CreateBackdrop";

		public static readonly StringName field14481_H = "_Process";

		public static readonly StringName field14482_h = "AskLanguage";

		public static readonly StringName field14483_I = "OfferTrail";

		public static readonly StringName field14484_i = "OfferUpdate";

		public static readonly StringName field14485_J = "DriftCamera";

		public static readonly StringName field14486_j = "BuildFooter";

		public static readonly StringName field14487_K = "BuildTip";

		public static readonly StringName field14488_k = "Layout";

		public static readonly StringName field14489_L = "PlayEntrance";

		public static readonly StringName field14490_l = "ApplyEntrance";

		public static readonly StringName field14491_M = "Select";

		public static readonly StringName field14492_m = "Move";

		public static readonly StringName field14493_N = "Activate";

		public static readonly StringName field14494_n = "_UnhandledKeyInput";

		public static readonly StringName field14495_O = "ContinueGame";

		public static readonly StringName field14496_o = "ContinueSlot";

		public static readonly StringName field14497_P = "StartNew";

		public static readonly StringName field14498_p = "FirstTimer";

		public static readonly StringName field14499_Q = "BeginNew";
	}

	public class Type1528_a : PropertyName
	{
		public static readonly StringName field14500_A = "LeftMargin";

		public static readonly StringName field14501_a = "CanInteract";

		public static readonly StringName field14502_B = "_shop";

		public static readonly StringName field14503_b = "_time";

		public static readonly StringName field14504_C = "_intro";

		public static readonly StringName field14505_c = "_introDone";

		public static readonly StringName field14506_D = "_logo";

		public static readonly StringName field14507_d = "_sel";

		public static readonly StringName field14508_E = "_starting";

		public static readonly StringName field14509_e = "_hasSave";

		public static readonly StringName field14510_F = "_canContinue";

		public static readonly StringName field14511_f = "_pickSlot";

		public static readonly StringName field14512_G = "_usedSlots";

		public static readonly StringName field14513_g = "_saveText";

		public static readonly StringName field14514_H = "_footer";

		public static readonly StringName field14515_h = "_version";

		public static readonly StringName field14516_I = "_tip";

		public static readonly StringName field14517_i = "_maker";

		public static readonly StringName field14518_J = "_makerDown";

		public static readonly StringName field14519_j = "_cloud";

		public static readonly StringName field14520_K = "_cloudText";

		public static readonly StringName field14521_k = "_rank";

		public static readonly StringName field14522_L = "_cornerRoom";

		public static readonly StringName field14523_l = "_rate";

		public static readonly StringName field14524_M = "_support";

		public static readonly StringName field14525_m = "_supportShown";

		public static readonly StringName field14526_N = "_bug";

		public static readonly StringName field14527_n = "_daysDone";
	}

	public class Type1529_B : SignalName
	{
	}


	private const float field14426_A = 10f;

	private const float field14427_a = 40f;

	private const float field14428_B = 0.12f;

	private const float field14429_b = 0.65f;

	private const float field14430_C = 60f;

	private const float field14431_c = 0.42f;

	private const float field14432_D = 0.075f;

	private const float field14433_d = 0.5f;

	private const float field14434_E = 110f;

	private const float field14435_e = 1.05f;

	private const float field14436_F = 0.5f;

	private const float field14437_f = 1f;

	private ShopScene field14438_A;

	private double field14439_A;

	private float field14440_G;

	private bool field14441_A;

	private Type1572_Y field14442_A;

	private readonly List<Type1584_k> field14443_A = new List<Type1584_k>();

	private readonly List<Action> field14444_A = new List<Action>();

	private int field14445_A = -1;

	private bool field14446_a;

	private bool field14447_B;

	private bool field14448_b;

	private bool field14449_C;

	private int field14450_a;

	private string field14451_A;

	private Control field14452_A;

	private Label field14453_A;

	private Type1441_S field14454_A;

	private PanelContainer field14455_A;

	private bool field14456_c;

	private Type1468_N field14457_A;

	private string field14458_a;

	private Type1468_N field14459_a;

	private Vector2 field14460_A;

	private Type1468_N field14461_B;

	private Type1468_N field14462_b;

	private SupportTier field14463_A = (SupportTier)(-1);

	private Type1468_N field14464_C;

	public static ShopScene field14465_a;

	private int field14466_B;

	private static bool CloudSaved
	{
		get
		{
			if (!Type792_W.OnServer)
			{
				return Type792_W.SignedIn;
			}
			if (Type898_F.SignedIn)
			{
				return Type898_F.Linked;
			}
			return false;
		}
	}

	private float LeftMargin => Mathf.Round(Mathf.Max(Mathf.Max(96f, base.Size.X * 0.0625f), Type976_p.PaddedInsets ? (Type976_p.SafeLeft + 28f) : (Type976_p.SafeSide + 56f)));

	private bool CanInteract
	{
		get
		{
			if (!field14446_a && !Type1422_Q.AnyOpen && Type841_x.Root != null)
			{
				return !Type841_x.Root.Transitioning;
			}
			return false;
		}
	}

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		Method14634_f();
		AddChild(new Type1576_y
		{
			Name = "Shade"
		}, forceReadableName: false, InternalMode.Disabled);
		AddChild(new Type1580_Z
		{
			Name = "Dust"
		}, forceReadableName: false, InternalMode.Disabled);
		field14442_A = new Type1572_Y
		{
			Name = "Logo"
		};
		AddChild(field14442_A, forceReadableName: false, InternalMode.Disabled);
		try
		{
			Type1041_u.Method9913_A();
			for (int i = 1; i <= Type1041_u.Slots; i++)
			{
				if (Type1041_u.Method9924_c(i))
				{
					field14450_a++;
				}
			}
			field14451_A = Type1041_u.Method9946_A(out field14466_B);
		}
		catch (Exception ex)
		{
			GD.PushWarning("[MainMenu] cannot read the save: " + ex.Message);
		}
		field14447_B = !string.IsNullOrEmpty(field14451_A);
		field14449_C = field14450_a >= 2;
		field14448_b = field14447_B || field14449_C;
		string text = (field14447_B ? ((field14449_C || Type1041_u.Slot != 1) ? $"Slot {Type1041_u.Slot} · {field14451_A}" : field14451_A) : (field14449_C ? Type870_c.Method6855_b("Pilih slot simpanan") : Type870_c.Method6855_b("Belum ada data simpanan")));
		Method14640_A(Type870_c.Method6860_d("Lanjutkan"), Type1472_V.Kind.Play, -0.9f, Method14654_k, text, !field14448_b);
		Method14640_A(Type870_c.Method6860_d("Mulai Baru"), Type1472_V.Kind.Star, 0.7f, Method14656_L);
		Method14640_A(Type870_c.Method6860_d("Cara Bermain"), Type1472_V.Kind.Info, -0.5f, delegate
		{
			new HowToPlayPanel().Method14110_B();
		});
		Method14640_A(Type870_c.Method6860_d("Pengaturan"), Type1472_V.Kind.Gear, 0.8f, delegate
		{
			new SettingsPanel().Method14110_B();
		});
		Method14640_A(Type870_c.Method6860_d("Kredit"), Type1472_V.Kind.Heart, -0.6f, delegate
		{
			new Type1560_D().Method14110_B();
		});
		if (!Type976_p.IsMobile)
		{
			Method14640_A(Type870_c.Method6860_d("Keluar"), Type1472_V.Kind.Door, 0.5f, delegate
			{
				Type841_x.Root.Method6501_j();
			});
		}
		Method14641_h();
		Method14642_I();
		Method14621_A();
		Method14622_a();
		Method14628_D();
		Method14629_d();
		Method14631_e();
		base.Resized += Method14645_J;
		Type976_p.A(Method14645_J);
		Method14645_J();
		Method14646_j();
		Type773_t.Method5943_A();
		Type792_W.Method6037_b();
	}

	private void Method14621_A()
	{
		field14455_A = new PanelContainer
		{
			Name = "Maker",
			MouseFilter = MouseFilterEnum.Stop,
			MouseDefaultCursorShape = CursorShape.PointingHand
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13953_J, 0.78f), 16);
		styleBoxFlat.ContentMarginLeft = 14f;
		styleBoxFlat.ContentMarginRight = 20f;
		styleBoxFlat.ContentMarginTop = 9f;
		styleBoxFlat.ContentMarginBottom = 9f;
		field14455_A.AddThemeStyleboxOverride("panel", styleBoxFlat);
		TextureRect textureRect = Type1419_p.Method14076_A("res://assets/app/kolabtech_logo.webp", 46f);
		textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		textureRect.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("DIBUAT OLEH"), 15, new Color(Type1419_p.field13956_k, 0.62f), true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(-3, label, Type1419_p.Method14071_A("Kolabtech Digital Solusi", 23, Type1419_p.field13956_k, true, HorizontalAlignment.Left));
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12, textureRect, vBoxContainer);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field14455_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14455_A.GuiInput += delegate(InputEvent P_0)
		{
			if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				if (inputEventMouseButton.Pressed)
				{
					field14456_c = true;
				}
				else if (field14456_c)
				{
					field14456_c = false;
					field14455_A.AcceptEvent();
					if (CanInteract)
					{
						Type841_x.Audio?.Method561_A("ui_click", -4f);
						new Type1560_D().Method14110_B();
					}
				}
			}
		};
		field14455_A.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14455_A.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14455_A, forceReadableName: false, InternalMode.Disabled);
        field14455_A.Hide();
	}

	private void Method14622_a()
	{
		if (!Type792_W.Active)
		{
			return;
		}
		field14458_a = Method14626_C();
		field14457_A = new Type1468_N(Type1472_V.Kind.Cloud, "", delegate
		{
			if (CanInteract)
			{
				new Type1496_S().Method14110_B();
			}
		});
		field14457_A.Name = "Cloud";
		Method14627_c();
		field14457_A.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14457_A.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14457_A, forceReadableName: false, InternalMode.Disabled);
		Method14623_B();
	}

	private bool Method14623_B()
	{
		if (field14459_a != null || (Type792_W.Games == null && !Type924_h.Method7175_a("rank")))
		{
			return false;
		}
		field14459_a = new Type1468_N(Type1472_V.Kind.Trophy, Type870_c.Method6855_b("Peringkat"), delegate
		{
			if (CanInteract)
			{
				new RankDialog().Method14110_B();
			}
		});
		field14459_a.Name = "Rank";
		field14459_a.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14459_a.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14459_a, forceReadableName: false, InternalMode.Disabled);
		if (field14457_A != null)
		{
			MoveChild(field14459_a, field14457_A.GetIndex() + 1);
		}
		return true;
	}

	private Vector2 Method14624_b()
	{
		Vector2 zero = Vector2.Zero;
		Type1468_N[] array = new Type1468_N[5] { field14457_A, field14459_a, field14461_B, field14462_b, field14464_C };
		foreach (Type1468_N type1468_N in array)
		{
			if (type1468_N != null)
			{
				zero += type1468_N.Wanted;
			}
		}
		return zero;
	}

	private static string Method14626_C()
	{
		return Type792_W.Method6074_g() + (CloudSaved ? "|saved" : "");
	}

	private void Method14627_c()
	{
		bool cloudSaved = CloudSaved;
		field14457_A.Title = (cloudSaved ? Type870_c.Method6855_b("Tersimpan Google") : Type870_c.Method6855_b("Login dengan Google"));
		string text = Type792_W.Method6075_H();
		field14457_A.Sub = ((!cloudSaved && Type792_W.State == Type792_W.Phase.SignedOut) ? "" : text);
		field14457_A.Badge = Type792_W.State == Type792_W.Phase.Ready && Type792_W.field7344_A.Count > 0;
	}

	private void Method14628_D()
	{
		if (!Type771_T.CanOpenStore)
		{
			return;
		}
		field14461_B = new Type1468_N(Type1472_V.Kind.Star, Type870_c.Method6855_b("Beri Nilai"), delegate
		{
			if (CanInteract)
			{
				Type771_T.Method5934_F();
			}
		});
		field14461_B.Name = "Rate";
		field14461_B.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14461_B.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14461_B, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14629_d()
	{
		if (field14462_b != null || !Type1072_X.Offerable)
		{
			return;
		}
		field14462_b = new Type1468_N(Type1472_V.Kind.Heart, "", delegate
		{
			if (CanInteract)
			{
				new SupportDialog().Method14110_B();
			}
		});
		field14462_b.Name = "Support";
		Method14630_E();
		field14462_b.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14462_b.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14462_b, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14630_E()
	{
		field14463_A = Type1072_X.Tier;
		bool flag = Type1072_X.Tier > SupportTier.None;
		field14462_b.Title = (flag ? Type870_c.Method6855_b("Pendukung") : Type870_c.Method6855_b("Dukung Developer"));
		field14462_b.Sub = (flag ? Type870_c.Method6855_b(Type1072_X.Method10102_A(Type1072_X.Tier)) : "");
		field14462_b.Gold = Type1072_X.Gold;
	}

	private void Method14631_e()
	{
		if (!Type781_V.Available)
		{
			return;
		}
		field14464_C = new Type1468_N(Type1472_V.Kind.Warning, Type870_c.Method6855_b("Laporkan Bug"), delegate
		{
			if (CanInteract)
			{
				Type781_V.Method5971_A();
			}
		});
		field14464_C.Name = "BugReport";
		field14464_C.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight, LayoutPresetMode.Minsize);
		field14464_C.GrowHorizontal = GrowDirection.Begin;
		AddChild(field14464_C, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14632_F()
	{
		string text = Method14626_C();
		if (text != field14458_a)
		{
			field14458_a = text;
			Method14627_c();
			Method14645_J();
		}
		Type983_R.Method7745_a();
		Type953_N.Method7537_C();
		if (Method14623_B())
		{
			Method14645_J();
			Method14647_K();
		}
		if (!field14441_A || !CanInteract)
		{
			return;
		}
		if (Type792_W.field7345_A)
		{
			Type792_W.field7345_A = false;
			field14446_a = true;
			Type841_x.Root.Method6460_a();
			return;
		}
		Type792_W.Type795_B type795_B = Type792_W.field7344_A.Find((Type792_W.Type795_B P_0) => !P_0.field7378_A);
		if (type795_B != null)
		{
			type795_B.field7378_A = true;
			new Type1503_s(type795_B).Method14110_B();
		}
	}

	public override void _ExitTree()
	{
		Type976_p.a(Method14645_J);
		if (field14438_A != null && GodotObject.IsInstanceValid(field14438_A))
		{
			field14438_A.QueueFree();
		}
		field14438_A = null;
	}

	private void Method14634_f()
	{
		try
		{
			Node3D node3D = Type841_x.Root?.WorldRoot;
			if (node3D != null)
			{
				ShopScene shopScene = field14465_a;
				field14465_a = null;
				if (shopScene != null && GodotObject.IsInstanceValid(shopScene) && !shopScene.IsQueuedForDeletion() && shopScene.GetParent() == node3D)
				{
					field14438_A = shopScene;
					return;
				}
				field14438_A = new ShopScene
				{
					Name = "MenuBackdrop",
					InputEnabled = false
				};
				node3D.AddChild(field14438_A, forceReadableName: false, InternalMode.Disabled);
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[MainMenu] backdrop unavailable: " + ex.Message);
			field14438_A = null;
		}
	}

	public override void _Process(double P_0)
	{
		field14439_A += P_0;
		if (!field14441_A)
		{
			field14440_G += (float)P_0;
			Method14647_K();
		}
		Method14639_A((float)field14439_A);
		if (Type870_c.field7943_b)
		{
			Method14636_G();
		}
		else if (Type979_Q.Last != "" && Type976_p.PhoneBuild)
		{
			Method14637_g();
		}
		if (!Type773_t.Asked)
		{
			Method14638_H();
		}
		if (field14457_A == null && Type792_W.Active && !Type1045_v.Active)
		{
			Method14622_a();
			Method14645_J();
			Method14647_K();
			Type792_W.Method6037_b();
		}
		if (field14457_A != null)
		{
			Method14632_F();
		}
		if (field14462_b == null && Type1072_X.Offerable)
		{
			Method14629_d();
			Method14645_J();
			Method14647_K();
		}
		else if (field14462_b != null && field14463_A != Type1072_X.Tier)
		{
			Method14630_E();
		}
		if (Method14624_b() != field14460_A)
		{
			Method14645_J();
		}
		if (!Type1045_v.Active && CanInteract && !Type1422_Q.AnyOpen && Type898_F.Notice.Length > 0)
		{
			Type1478_q.Method14388_F();
		}
		else if (!Type1045_v.Active && field14441_A && CanInteract && !Type1422_Q.AnyOpen && !Type870_c.field7943_b && Type1509_T.Due)
		{
			GD.Print("[Menu] asking whether to sign in");
			new Type1509_T().Method14110_B();
		}
		else if (!Type1045_v.Active && field14441_A && field14439_A > 1.5 && CanInteract && !Type1422_Q.AnyOpen && !Type870_c.field7943_b && SupportDialog.Method15293_A(field14466_B))
		{
			SupportDialog.Method15294_a();
		}
	}

	private void Method14636_G()
	{
		if (field14441_A && CanInteract)
		{
			Type870_c.field7943_b = false;
			GD.Print("[Menu] asking for the language");
			new Type1538_B().Method14110_B();
		}
	}

	private void Method14637_g()
	{
		if (field14441_A && CanInteract && !Type1422_Q.AnyOpen)
		{
			string last = Type979_Q.Last;
			Type979_Q.Method7717_a();
			GD.Print("[Menu] trail notice");
			new Type1543_b(last).Method14110_B();
		}
	}

	private void Method14638_H()
	{
		Type773_t.Method5944_a();
		if (Type773_t.Status == Type773_t.State.Available && field14441_A && CanInteract)
		{
			Type773_t.Asked = true;
			new Type1534_a(Type870_c.Method6855_b("VERSI BARU TERSEDIA"), Type870_c.Method6855_b("Ada pembaruan Sosy's Workbench di Google Play. Perbarui dulu supaya dapat perbaikan dan isi terbaru. Data simpananmu tetap ada setelah diperbarui."), Type870_c.Method6855_b("Perbarui"), Type773_t.Method5945_B, Type870_c.Method6855_b("Nanti"), false, Type1472_V.Kind.ArrowUp).Method14110_B();
		}
	}

	private void Method14639_A(float P_0)
	{
		if (field14438_A != null && GodotObject.IsInstanceValid(field14438_A) && field14438_A.Camera != null && field14438_A.Layout != null && field14438_A.Camera.IsInsideTree())
		{
			Basis basis = field14438_A.Camera.GlobalTransform.Basis;
			float num = ((base.Size.Y > 1f) ? (base.Size.X / base.Size.Y) : 1.7777778f);
			float num2 = 1.06f + 0.035f * Mathf.Sin(P_0 * 0.11f);
			float num3 = field14438_A.Layout.field17928_A * num / num2;
			float num4 = Mathf.Lerp(0.215f, 0.165f, Mathf.Clamp((num - 1.33f) / 0.43999994f, 0f, 1f));
			Vector3 vector = field14438_A.Layout.field17927_A - basis.X * (num3 * num4) + basis.X * (Mathf.Sin(P_0 * 0.13f) * 0.5f) + basis.Y * (Mathf.Sin(P_0 * 0.09f + 1.2f) * 0.18f - 0.25f);
			field14438_A.Method18766_a(vector, num2, 0f);
		}
	}

	private void Method14640_A(string P_0, Type1472_V.Kind P_1, float P_2, Action P_3, string P_4 = null, bool P_5 = false)
	{
		Type1584_k type1584_k = new Type1584_k
		{
			Name = "Note_" + P_0.Replace(" ", ""),
			field14662_A = Type870_c.Method6855_b(P_0),
			field14664_A = P_1,
			field14665_B = P_2,
			field14663_a = P_4,
			field14666_A = P_5
		};
		int field14536_A = field14443_A.Count;
		type1584_k.B(delegate
		{
			Method14649_A(field14536_A, true);
		});
		type1584_k.A(delegate
		{
			Method14651_a(field14536_A);
		});
		field14443_A.Add(type1584_k);
		field14444_A.Add(P_3);
		AddChild(type1584_k, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14641_h()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.Name = "Footer";
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.AddChild(new Type1588_z
		{
			field14691_A = Type1588_z.Arrow.Up,
			field14692_A = true,
			field14694_A = 38f
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1588_z
		{
			field14691_A = Type1588_z.Arrow.Down,
			field14692_A = true,
			field14694_A = 38f
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method14675_a(Type870_c.Method6855_b("Pilih")), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14080_A(16f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1588_z
		{
			field14690_A = "Enter",
			field14692_A = true,
			field14694_A = 38f,
			field14693_A = 20
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method14675_a(Type870_c.Method6855_b("Buka")), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft, LayoutPresetMode.Minsize);
		hBoxContainer.GrowVertical = GrowDirection.Begin;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14452_A = hBoxContainer;
		if (Type976_p.IsMobile)
		{
			foreach (Node child in hBoxContainer.GetChildren())
			{
				if (child is CanvasItem canvasItem)
				{
					canvasItem.Visible = false;
				}
			}
		}
		string text = "";
		string text2 = "Sosy's Workbench";
		try
		{
			text = ProjectSettings.GetSetting("application/config/version", "").AsString();
			text2 = ProjectSettings.GetSetting("application/config/name", text2).AsString();
		}
		catch
		{
		}
		if (Type870_c.English)
		{
			text2 = "Sosy's Workbench";
		}
		field14453_A = Type1419_p.Method14071_A(string.IsNullOrEmpty(text) ? text2 : Type870_c.Method6859_A("{0}  ·  Versi {1}", text2, text), 20, new Color(Type1419_p.field13956_k, 0.5f), true, HorizontalAlignment.Right);
		field14453_A.Name = "Version";
		field14453_A.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomRight, LayoutPresetMode.Minsize);
		field14453_A.GrowHorizontal = GrowDirection.Begin;
		field14453_A.GrowVertical = GrowDirection.Begin;
		AddChild(field14453_A, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14642_I()
	{
		field14454_A = new Type1441_S
		{
			Name = "Tip",
			field14050_A = true,
			field14051_a = true,
			field14053_A = 1.6f,
			field14054_A = 22
		};
		field14454_A.MouseFilter = MouseFilterEnum.Ignore;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Bolt,
			field14190_A = Type1419_p.field13944_e,
			field14191_A = 24f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("TIPS TEKNISI"), 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b((Type1207_C.field12129_q.Length != 0) ? Type1207_C.field12129_q[Type841_x.field7594_A.Next(Type1207_C.field12129_q.Length)] : ""), 23, Type1419_p.field13939_C);
		label2.CustomMinimumSize = new Vector2(370f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		field14454_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14454_A.SetAnchorsPreset(LayoutPreset.BottomRight);
		field14454_A.GrowHorizontal = GrowDirection.Begin;
		field14454_A.GrowVertical = GrowDirection.Begin;
		AddChild(field14454_A, forceReadableName: false, InternalMode.Disabled);
		field14454_A.Hide();
	}

	private (Vector2 logo, Vector2[] notes) Method14644_i()
	{
		float leftMargin = LeftMargin;
		float num = -10f;
		foreach (Type1584_k item in field14443_A)
		{
			num += item.Size.Y + 10f;
		}
		float y = field14442_A.Size.Y;
		float num2 = y + 40f + num;
		float num3 = Mathf.Round(Mathf.Max(48f, (base.Size.Y - num2) * 0.5f - 34f));
		Vector2[] array = new Vector2[field14443_A.Count];
		float num4 = num3 + y + 40f;
		for (int i = 0; i < field14443_A.Count; i++)
		{
			array[i] = new Vector2(leftMargin - 44f + 6f, num4);
			num4 += field14443_A[i].Size.Y + 10f;
		}
		return (logo: new Vector2(leftMargin - 6f, num3), notes: array);
	}

	private void Method14645_J()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		if (x < 10f || y < 10f)
		{
			return;
		}
		float leftMargin = LeftMargin;
		if (field14441_A)
		{
			var (position, array) = Method14644_i();
			field14442_A.Position = position;
			for (int i = 0; i < field14443_A.Count; i++)
			{
				field14443_A[i].Position = array[i];
			}
		}
		if (field14452_A != null)
		{
			field14452_A.OffsetLeft = leftMargin;
			field14452_A.OffsetBottom = -46f;
			field14452_A.OffsetTop = -46f;
		}
		if (field14453_A != null)
		{
			field14453_A.OffsetRight = -64f - Type976_p.Method7683_a(64f);
			field14453_A.OffsetLeft = -64f - Type976_p.Method7683_a(64f);
			field14453_A.OffsetBottom = -50f;
			field14453_A.OffsetTop = -50f;
		}
		float num = 40f;
		if (field14455_A != null)
		{
			field14455_A.OffsetRight = -64f - Type976_p.Method7683_a(64f);
			field14455_A.OffsetLeft = -64f - Type976_p.Method7683_a(64f);
			field14455_A.OffsetTop = num;
			field14455_A.OffsetBottom = num;
			num += Mathf.Max(field14455_A.GetCombinedMinimumSize().Y, 64f) + 14f;
		}
		float num2 = 300f;
		Type1468_N[] array2 = new Type1468_N[5] { field14457_A, field14459_a, field14461_B, field14462_b, field14464_C };
		foreach (Type1468_N type1468_N in array2)
		{
			if (type1468_N != null)
			{
				num2 = Mathf.Max(num2, type1468_N.Wanted.X);
			}
		}
		array2 = new Type1468_N[5] { field14457_A, field14459_a, field14461_B, field14462_b, field14464_C };
		foreach (Type1468_N type1468_N2 in array2)
		{
			if (type1468_N2 != null)
			{
				type1468_N2.CardWidth = num2;
				type1468_N2.OffsetRight = -64f - Type976_p.Method7683_a(64f);
				type1468_N2.OffsetLeft = -64f - Type976_p.Method7683_a(64f);
				type1468_N2.OffsetTop = num;
				type1468_N2.OffsetBottom = num;
				num += type1468_N2.CustomMinimumSize.Y + 12f;
			}
		}
		field14460_A = Method14624_b();
		if (field14454_A != null)
		{
			field14454_A.OffsetRight = -70f - Type976_p.Method7683_a(70f);
			field14454_A.OffsetLeft = -70f - Type976_p.Method7683_a(70f);
			field14454_A.OffsetBottom = -112f;
			field14454_A.OffsetTop = -112f;
		}
		if (!field14441_A)
		{
			Method14647_K();
		}
	}

	private void Method14646_j()
	{
		Type841_x.Audio?.Method561_A("paper_rustle", -10f);
		field14440_G = 0f;
		field14441_A = false;
		Method14647_K();
		Type1419_p.Method14085_A(field14454_A, 1.1f, 0.8f, 0.34f);
	}

	private void Method14647_K()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		if (!(x < 10f) && !(y < 10f))
		{
			float num = field14440_G;
			(Vector2 logo, Vector2[] notes) tuple = Method14644_i();
			Vector2 item = tuple.logo;
			Vector2[] item2 = tuple.notes;
			float num2 = Method14676_A(num, 0.12f, 0.65f);
			field14442_A.Position = item + new Vector2(-60f * (1f - Type1078_Z.Method10154_a(num2)), 0f);
			field14442_A.Modulate = new Color(1f, 1f, 1f, Method14676_A(num, 0.12f, 0.45f));
			for (int i = 0; i < field14443_A.Count; i++)
			{
				float num3 = 0.42f + (float)i * 0.075f;
				float num4 = Method14676_A(num, num3, 0.5f);
				float num5 = ((num4 <= 0f) ? 0f : Type1078_Z.Method10153_A(num4));
				field14443_A[i].Position = item2[i] + new Vector2(-110f * (1f - num5), 0f);
				field14443_A[i].Modulate = new Color(1f, 1f, 1f, Method14676_A(num, num3, 0.28f));
			}
			float a = Method14676_A(num, 1.05f, 0.5f);
			if (field14452_A != null)
			{
				field14452_A.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14453_A != null)
			{
				field14453_A.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14455_A != null)
			{
				field14455_A.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14457_A != null)
			{
				field14457_A.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14459_a != null)
			{
				field14459_a.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14461_B != null)
			{
				field14461_B.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14462_b != null)
			{
				field14462_b.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (field14464_C != null)
			{
				field14464_C.Modulate = new Color(1f, 1f, 1f, a);
			}
			if (num >= 1f && field14445_A < 0)
			{
				Method14649_A((!field14448_b) ? 1 : 0, false);
			}
			if (num >= 1.55f && num >= 0.42f + (float)(field14443_A.Count - 1) * 0.075f + 0.5f)
			{
				field14441_A = true;
			}
		}
	}

	private void Method14649_A(int P_0, bool P_1)
	{
		if (P_0 >= 0 && P_0 < field14443_A.Count && !field14443_A[P_0].field14666_A && P_0 != field14445_A)
		{
			field14445_A = P_0;
			for (int i = 0; i < field14443_A.Count; i++)
			{
				field14443_A[i].Focused = i == field14445_A;
			}
			if (P_1)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -9f);
			}
		}
	}

	private void Method14650_A(int P_0)
	{
		int count = field14443_A.Count;
		int num = ((field14445_A >= 0) ? field14445_A : ((P_0 > 0) ? (-1) : count));
		for (int i = 0; i < count; i++)
		{
			num = ((num + P_0) % count + count) % count;
			if (!field14443_A[num].field14666_A)
			{
				break;
			}
		}
		if (num != field14445_A)
		{
			Method14649_A(num, false);
			Type841_x.Audio?.Method561_A("ui_tab", -6f);
		}
	}

	private void Method14651_a(int P_0)
	{
		if (CanInteract && P_0 >= 0 && P_0 < field14443_A.Count && !field14443_A[P_0].field14666_A)
		{
			Method14649_A(P_0, false);
			Type841_x.Audio?.Method561_A("ui_click", -4f);
			field14444_A[P_0]?.Invoke();
		}
	}

	public bool Method14652_A(string P_0)
	{
		for (int i = 0; i < field14443_A.Count; i++)
		{
			if (string.Equals(field14443_A[i].field14662_A, Type870_c.Method6855_b(P_0), StringComparison.OrdinalIgnoreCase) && !field14443_A[i].field14666_A)
			{
				Method14651_a(i);
				return true;
			}
		}
		return false;
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (!(P_0 is InputEventKey { Pressed: not false } inputEventKey) || !CanInteract)
		{
			return;
		}
		switch (inputEventKey.Keycode)
		{
		default:
			return;
		case Key.W:
		case Key.Up:
			Method14650_A(-1);
			break;
		case Key.S:
		case Key.Down:
			Method14650_A(1);
			break;
		case Key.Space:
		case Key.Enter:
		case Key.KpEnter:
			if (!inputEventKey.Echo)
			{
				if (field14445_A < 0)
				{
					Method14649_A((!field14448_b) ? 1 : 0, false);
				}
				else
				{
					field14443_A[field14445_A].Method14933_A();
				}
				break;
			}
			return;
		}
		GetViewport().SetInputAsHandled();
	}

	private void Method14654_k()
	{
		if (field14448_b)
		{
			if (field14449_C)
			{
				new SlotDialog(SlotDialog.Mode.Continue, Method14655_B).Method14110_B();
			}
			else
			{
				Method14655_B(Type1041_u.Slot);
			}
		}
	}

	private void Method14655_B(int P_0)
	{
		if (!Type841_x.Root.Transitioning)
		{
			Type1041_u.Method9912_A(P_0);
			field14446_a = true;
			Type841_x.Audio?.Method561_A("ui_confirm", -3f);
			Type841_x.Root.Method6465_C();
			if (!Type841_x.Root.Transitioning)
			{
				field14446_a = false;
			}
		}
	}

	private void Method14656_L()
	{
		if (Type1041_u.Slots > 1 && field14450_a > 0)
		{
			new SlotDialog(SlotDialog.Mode.New, Method14658_b).Method14110_B();
			return;
		}
		if (!field14447_B)
		{
			Method14658_b(Type1041_u.Slot);
			return;
		}
		new Type1534_a(Type870_c.Method6855_b("MULAI DARI AWAL?"), Type870_c.Method6859_A("Toko yang tersimpan ({0}) akan ditimpa dan tidak bisa dikembalikan.", field14451_A), Type870_c.Method6855_b("Ya, Mulai Baru"), delegate
		{
			Method14658_b(Type1041_u.Slot);
		}, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Warning).Method14110_B();
	}

	private static bool Method14657_l()
	{
		if (Type841_x.Settings == null || Type841_x.Settings.BeginnerSeen || !Type775_U.Enabled)
		{
			return false;
		}
		try
		{
			for (int i = 1; i <= Type1041_u.Slots; i++)
			{
				if (Type1041_u.Method9924_c(i))
				{
					Type867_b type867_b = Type1041_u.Method9925_D(i);
					if (type867_b != null && type867_b.Day >= 3)
					{
						Type775_U.Method5954_a();
						return false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[MainMenu] cannot read the saves: " + ex.Message);
		}
		return true;
	}

	private void Method14658_b(int P_0)
	{
		if (Type841_x.Root.Transitioning)
		{
			return;
		}
		if (GameRoot.StartsInKios)
		{
			Type1547_C type1547_C = new Type1547_C(delegate(Difficulty difficulty)
			{
				if (!Type841_x.Root.Transitioning)
				{
					field14446_a = true;
					Type1041_u.Method9912_A(P_0);
					Type841_x.Root.Method6464_A(difficulty);
				}
			});
			type1547_C.field14574_a = Method14657_l();
			type1547_C.Method14110_B();
		}
		else
		{
			field14446_a = true;
			Type841_x.Audio?.Method561_A("ui_confirm", -3f);
			Type1041_u.Method9912_A(P_0);
			Type841_x.Root.Method6463_b();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(33)
		{
			new MethodInfo(Type1527_A.field14467_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14468_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14469_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14470_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14471_C, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14472_c, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1527_A.field14473_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14474_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14475_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14476_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14477_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14478_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14479_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14480_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14481_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14482_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14483_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14484_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14485_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14486_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14487_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14488_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14489_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14490_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14491_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14492_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14493_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14494_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14495_O, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14496_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1527_A.field14497_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1527_A.field14498_p, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1527_A.field14499_Q, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1527_A.field14467_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14468_a && P_1.Count == 0)
		{
			Method14621_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14469_B && P_1.Count == 0)
		{
			Method14622_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14470_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14623_B());
			return true;
		}
		if (method == Type1527_A.field14471_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method14624_b());
			return true;
		}
		if (method == Type1527_A.field14472_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14626_C());
			return true;
		}
		if (method == Type1527_A.field14473_D && P_1.Count == 0)
		{
			Method14627_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14474_d && P_1.Count == 0)
		{
			Method14628_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14475_E && P_1.Count == 0)
		{
			Method14629_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14476_e && P_1.Count == 0)
		{
			Method14630_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14477_F && P_1.Count == 0)
		{
			Method14631_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14478_f && P_1.Count == 0)
		{
			Method14632_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14479_G && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14480_g && P_1.Count == 0)
		{
			Method14634_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14481_H && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14482_h && P_1.Count == 0)
		{
			Method14636_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14483_I && P_1.Count == 0)
		{
			Method14637_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14484_i && P_1.Count == 0)
		{
			Method14638_H();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14485_J && P_1.Count == 1)
		{
			Method14639_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14486_j && P_1.Count == 0)
		{
			Method14641_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14487_K && P_1.Count == 0)
		{
			Method14642_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14488_k && P_1.Count == 0)
		{
			Method14645_J();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14489_L && P_1.Count == 0)
		{
			Method14646_j();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14490_l && P_1.Count == 0)
		{
			Method14647_K();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14491_M && P_1.Count == 2)
		{
			Method14649_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14492_m && P_1.Count == 1)
		{
			Method14650_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14493_N && P_1.Count == 1)
		{
			Method14651_a(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14494_n && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14495_O && P_1.Count == 0)
		{
			Method14654_k();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14496_o && P_1.Count == 1)
		{
			Method14655_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14497_P && P_1.Count == 0)
		{
			Method14656_L();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1527_A.field14498_p && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14657_l());
			return true;
		}
		if (method == Type1527_A.field14499_Q && P_1.Count == 1)
		{
			Method14658_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14661_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1527_A.field14472_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14626_C());
			return true;
		}
		if (method == Type1527_A.field14498_p && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14657_l());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1527_A.field14467_A)
		{
			return true;
		}
		if (method == Type1527_A.field14468_a)
		{
			return true;
		}
		if (method == Type1527_A.field14469_B)
		{
			return true;
		}
		if (method == Type1527_A.field14470_b)
		{
			return true;
		}
		if (method == Type1527_A.field14471_C)
		{
			return true;
		}
		if (method == Type1527_A.field14472_c)
		{
			return true;
		}
		if (method == Type1527_A.field14473_D)
		{
			return true;
		}
		if (method == Type1527_A.field14474_d)
		{
			return true;
		}
		if (method == Type1527_A.field14475_E)
		{
			return true;
		}
		if (method == Type1527_A.field14476_e)
		{
			return true;
		}
		if (method == Type1527_A.field14477_F)
		{
			return true;
		}
		if (method == Type1527_A.field14478_f)
		{
			return true;
		}
		if (method == Type1527_A.field14479_G)
		{
			return true;
		}
		if (method == Type1527_A.field14480_g)
		{
			return true;
		}
		if (method == Type1527_A.field14481_H)
		{
			return true;
		}
		if (method == Type1527_A.field14482_h)
		{
			return true;
		}
		if (method == Type1527_A.field14483_I)
		{
			return true;
		}
		if (method == Type1527_A.field14484_i)
		{
			return true;
		}
		if (method == Type1527_A.field14485_J)
		{
			return true;
		}
		if (method == Type1527_A.field14486_j)
		{
			return true;
		}
		if (method == Type1527_A.field14487_K)
		{
			return true;
		}
		if (method == Type1527_A.field14488_k)
		{
			return true;
		}
		if (method == Type1527_A.field14489_L)
		{
			return true;
		}
		if (method == Type1527_A.field14490_l)
		{
			return true;
		}
		if (method == Type1527_A.field14491_M)
		{
			return true;
		}
		if (method == Type1527_A.field14492_m)
		{
			return true;
		}
		if (method == Type1527_A.field14493_N)
		{
			return true;
		}
		if (method == Type1527_A.field14494_n)
		{
			return true;
		}
		if (method == Type1527_A.field14495_O)
		{
			return true;
		}
		if (method == Type1527_A.field14496_o)
		{
			return true;
		}
		if (method == Type1527_A.field14497_P)
		{
			return true;
		}
		if (method == Type1527_A.field14498_p)
		{
			return true;
		}
		if (method == Type1527_A.field14499_Q)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1528_a.field14502_B)
		{
			field14438_A = VariantUtils.ConvertTo<ShopScene>(in value);
			return true;
		}
		if (name == Type1528_a.field14503_b)
		{
			field14439_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1528_a.field14504_C)
		{
			field14440_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1528_a.field14505_c)
		{
			field14441_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14506_D)
		{
			field14442_A = VariantUtils.ConvertTo<Type1572_Y>(in value);
			return true;
		}
		if (name == Type1528_a.field14507_d)
		{
			field14445_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1528_a.field14508_E)
		{
			field14446_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14509_e)
		{
			field14447_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14510_F)
		{
			field14448_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14511_f)
		{
			field14449_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14512_G)
		{
			field14450_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1528_a.field14513_g)
		{
			field14451_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1528_a.field14514_H)
		{
			field14452_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1528_a.field14515_h)
		{
			field14453_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1528_a.field14516_I)
		{
			field14454_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		if (name == Type1528_a.field14517_i)
		{
			field14455_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1528_a.field14518_J)
		{
			field14456_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1528_a.field14519_j)
		{
			field14457_A = VariantUtils.ConvertTo<Type1468_N>(in value);
			return true;
		}
		if (name == Type1528_a.field14520_K)
		{
			field14458_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1528_a.field14521_k)
		{
			field14459_a = VariantUtils.ConvertTo<Type1468_N>(in value);
			return true;
		}
		if (name == Type1528_a.field14522_L)
		{
			field14460_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type1528_a.field14523_l)
		{
			field14461_B = VariantUtils.ConvertTo<Type1468_N>(in value);
			return true;
		}
		if (name == Type1528_a.field14524_M)
		{
			field14462_b = VariantUtils.ConvertTo<Type1468_N>(in value);
			return true;
		}
		if (name == Type1528_a.field14525_m)
		{
			field14463_A = VariantUtils.ConvertTo<SupportTier>(in value);
			return true;
		}
		if (name == Type1528_a.field14526_N)
		{
			field14464_C = VariantUtils.ConvertTo<Type1468_N>(in value);
			return true;
		}
		if (name == Type1528_a.field14527_n)
		{
			field14466_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1528_a.field14500_A)
		{
			value = VariantUtils.CreateFrom<float>(LeftMargin);
			return true;
		}
		if (name == Type1528_a.field14501_a)
		{
			value = VariantUtils.CreateFrom<bool>(CanInteract);
			return true;
		}
		if (name == Type1528_a.field14502_B)
		{
			value = VariantUtils.CreateFrom(in field14438_A);
			return true;
		}
		if (name == Type1528_a.field14503_b)
		{
			value = VariantUtils.CreateFrom(in field14439_A);
			return true;
		}
		if (name == Type1528_a.field14504_C)
		{
			value = VariantUtils.CreateFrom(in field14440_G);
			return true;
		}
		if (name == Type1528_a.field14505_c)
		{
			value = VariantUtils.CreateFrom(in field14441_A);
			return true;
		}
		if (name == Type1528_a.field14506_D)
		{
			value = VariantUtils.CreateFrom(in field14442_A);
			return true;
		}
		if (name == Type1528_a.field14507_d)
		{
			value = VariantUtils.CreateFrom(in field14445_A);
			return true;
		}
		if (name == Type1528_a.field14508_E)
		{
			value = VariantUtils.CreateFrom(in field14446_a);
			return true;
		}
		if (name == Type1528_a.field14509_e)
		{
			value = VariantUtils.CreateFrom(in field14447_B);
			return true;
		}
		if (name == Type1528_a.field14510_F)
		{
			value = VariantUtils.CreateFrom(in field14448_b);
			return true;
		}
		if (name == Type1528_a.field14511_f)
		{
			value = VariantUtils.CreateFrom(in field14449_C);
			return true;
		}
		if (name == Type1528_a.field14512_G)
		{
			value = VariantUtils.CreateFrom(in field14450_a);
			return true;
		}
		if (name == Type1528_a.field14513_g)
		{
			value = VariantUtils.CreateFrom(in field14451_A);
			return true;
		}
		if (name == Type1528_a.field14514_H)
		{
			value = VariantUtils.CreateFrom(in field14452_A);
			return true;
		}
		if (name == Type1528_a.field14515_h)
		{
			value = VariantUtils.CreateFrom(in field14453_A);
			return true;
		}
		if (name == Type1528_a.field14516_I)
		{
			value = VariantUtils.CreateFrom(in field14454_A);
			return true;
		}
		if (name == Type1528_a.field14517_i)
		{
			value = VariantUtils.CreateFrom(in field14455_A);
			return true;
		}
		if (name == Type1528_a.field14518_J)
		{
			value = VariantUtils.CreateFrom(in field14456_c);
			return true;
		}
		if (name == Type1528_a.field14519_j)
		{
			value = VariantUtils.CreateFrom(in field14457_A);
			return true;
		}
		if (name == Type1528_a.field14520_K)
		{
			value = VariantUtils.CreateFrom(in field14458_a);
			return true;
		}
		if (name == Type1528_a.field14521_k)
		{
			value = VariantUtils.CreateFrom(in field14459_a);
			return true;
		}
		if (name == Type1528_a.field14522_L)
		{
			value = VariantUtils.CreateFrom(in field14460_A);
			return true;
		}
		if (name == Type1528_a.field14523_l)
		{
			value = VariantUtils.CreateFrom(in field14461_B);
			return true;
		}
		if (name == Type1528_a.field14524_M)
		{
			value = VariantUtils.CreateFrom(in field14462_b);
			return true;
		}
		if (name == Type1528_a.field14525_m)
		{
			value = VariantUtils.CreateFrom(in field14463_A);
			return true;
		}
		if (name == Type1528_a.field14526_N)
		{
			value = VariantUtils.CreateFrom(in field14464_C);
			return true;
		}
		if (name == Type1528_a.field14527_n)
		{
			value = VariantUtils.CreateFrom(in field14466_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14502_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1528_a.field14503_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1528_a.field14504_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14505_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14506_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1528_a.field14507_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14508_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14509_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14510_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14511_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1528_a.field14512_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1528_a.field14513_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14514_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14515_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14516_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14517_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14518_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14519_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1528_a.field14520_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14521_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1528_a.field14522_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14523_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14524_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1528_a.field14525_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1528_a.field14526_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1528_a.field14527_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1528_a.field14500_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1528_a.field14501_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1528_a.field14502_B, Variant.From(in field14438_A));
		P_0.AddProperty(Type1528_a.field14503_b, Variant.From(in field14439_A));
		P_0.AddProperty(Type1528_a.field14504_C, Variant.From(in field14440_G));
		P_0.AddProperty(Type1528_a.field14505_c, Variant.From(in field14441_A));
		P_0.AddProperty(Type1528_a.field14506_D, Variant.From(in field14442_A));
		P_0.AddProperty(Type1528_a.field14507_d, Variant.From(in field14445_A));
		P_0.AddProperty(Type1528_a.field14508_E, Variant.From(in field14446_a));
		P_0.AddProperty(Type1528_a.field14509_e, Variant.From(in field14447_B));
		P_0.AddProperty(Type1528_a.field14510_F, Variant.From(in field14448_b));
		P_0.AddProperty(Type1528_a.field14511_f, Variant.From(in field14449_C));
		P_0.AddProperty(Type1528_a.field14512_G, Variant.From(in field14450_a));
		P_0.AddProperty(Type1528_a.field14513_g, Variant.From(in field14451_A));
		P_0.AddProperty(Type1528_a.field14514_H, Variant.From(in field14452_A));
		P_0.AddProperty(Type1528_a.field14515_h, Variant.From(in field14453_A));
		P_0.AddProperty(Type1528_a.field14516_I, Variant.From(in field14454_A));
		P_0.AddProperty(Type1528_a.field14517_i, Variant.From(in field14455_A));
		P_0.AddProperty(Type1528_a.field14518_J, Variant.From(in field14456_c));
		P_0.AddProperty(Type1528_a.field14519_j, Variant.From(in field14457_A));
		P_0.AddProperty(Type1528_a.field14520_K, Variant.From(in field14458_a));
		P_0.AddProperty(Type1528_a.field14521_k, Variant.From(in field14459_a));
		P_0.AddProperty(Type1528_a.field14522_L, Variant.From(in field14460_A));
		P_0.AddProperty(Type1528_a.field14523_l, Variant.From(in field14461_B));
		P_0.AddProperty(Type1528_a.field14524_M, Variant.From(in field14462_b));
		P_0.AddProperty(Type1528_a.field14525_m, Variant.From(in field14463_A));
		P_0.AddProperty(Type1528_a.field14526_N, Variant.From(in field14464_C));
		P_0.AddProperty(Type1528_a.field14527_n, Variant.From(in field14466_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1528_a.field14502_B, out var value))
		{
			field14438_A = value.As<ShopScene>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14503_b, out var value2))
		{
			field14439_A = value2.As<double>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14504_C, out var value3))
		{
			field14440_G = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14505_c, out var value4))
		{
			field14441_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14506_D, out var value5))
		{
			field14442_A = value5.As<Type1572_Y>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14507_d, out var value6))
		{
			field14445_A = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14508_E, out var value7))
		{
			field14446_a = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14509_e, out var value8))
		{
			field14447_B = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14510_F, out var value9))
		{
			field14448_b = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14511_f, out var value10))
		{
			field14449_C = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14512_G, out var value11))
		{
			field14450_a = value11.As<int>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14513_g, out var value12))
		{
			field14451_A = value12.As<string>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14514_H, out var value13))
		{
			field14452_A = value13.As<Control>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14515_h, out var value14))
		{
			field14453_A = value14.As<Label>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14516_I, out var value15))
		{
			field14454_A = value15.As<Type1441_S>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14517_i, out var value16))
		{
			field14455_A = value16.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14518_J, out var value17))
		{
			field14456_c = value17.As<bool>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14519_j, out var value18))
		{
			field14457_A = value18.As<Type1468_N>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14520_K, out var value19))
		{
			field14458_a = value19.As<string>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14521_k, out var value20))
		{
			field14459_a = value20.As<Type1468_N>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14522_L, out var value21))
		{
			field14460_A = value21.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14523_l, out var value22))
		{
			field14461_B = value22.As<Type1468_N>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14524_M, out var value23))
		{
			field14462_b = value23.As<Type1468_N>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14525_m, out var value24))
		{
			field14463_A = value24.As<SupportTier>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14526_N, out var value25))
		{
			field14464_C = value25.As<Type1468_N>();
		}
		if (P_0.TryGetProperty(Type1528_a.field14527_n, out var value26))
		{
			field14466_B = value26.As<int>();
		}
	}

	[CompilerGenerated]
	private void Method14669_A(InputEvent P_0)
	{
		if (!(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left)
		{
			return;
		}
		if (inputEventMouseButton.Pressed)
		{
			field14456_c = true;
		}
		else if (field14456_c)
		{
			field14456_c = false;
			field14455_A.AcceptEvent();
			if (CanInteract)
			{
				Type841_x.Audio?.Method561_A("ui_click", -4f);
				new Type1560_D().Method14110_B();
			}
		}
	}

	[CompilerGenerated]
	private void Method14670_M()
	{
		if (CanInteract)
		{
			new Type1496_S().Method14110_B();
		}
	}

	[CompilerGenerated]
	private void Method14671_m()
	{
		if (CanInteract)
		{
			new RankDialog().Method14110_B();
		}
	}

	[CompilerGenerated]
	private void Method14672_N()
	{
		if (CanInteract)
		{
			Type771_T.Method5934_F();
		}
	}

	[CompilerGenerated]
	private void Method14673_n()
	{
		if (CanInteract)
		{
			new SupportDialog().Method14110_B();
		}
	}

	[CompilerGenerated]
	private void Method14674_O()
	{
		if (CanInteract)
		{
			Type781_V.Method5971_A();
		}
	}

	[CompilerGenerated]
	internal static Label Method14675_a(string P_0)
	{
		return Type1419_p.Method14071_A(P_0, 22, new Color(Type1419_p.field13956_k, 0.82f), true, HorizontalAlignment.Left);
	}

	[CompilerGenerated]
	internal static float Method14676_A(float P_0, float P_1, float P_2)
	{
		return Mathf.Clamp((P_0 - P_1) / P_2, 0f, 1f);
	}

	[CompilerGenerated]
	private void Method14677_o()
	{
		Method14658_b(Type1041_u.Slot);
	}
}
