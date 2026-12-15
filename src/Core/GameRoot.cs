using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_L;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_r;
using ServisJaya;

namespace Recovered_a;

[ScriptPath("res://src/Core/GameRoot.cs")]
public partial class GameRoot : Node
{
	public enum Screen
	{
		None,
		Menu,
		Shop,
		Bench
	}

	public class Type847_a : MethodName
	{
		public static readonly StringName field7629_A = "_Ready";

		public static readonly StringName field7630_a = "StartUp";

		public static readonly StringName field7631_B = "MakeLayer";

		public static readonly StringName field7632_b = "_Process";

		public static readonly StringName field7633_C = "_UnhandledKeyInput";

		public static readonly StringName field7634_c = "_Notification";

		public static readonly StringName field7635_D = "SetScreen";

		public static readonly StringName field7636_d = "ShowMainMenu";

		public static readonly StringName field7637_E = "TeardownGame";

		public static readonly StringName field7638_e = "NewGame";

		public static readonly StringName field7639_F = "ContinueGame";

		public static readonly StringName field7640_f = "RetryDay";

		public static readonly StringName field7641_G = "IsBenchMusic";

		public static readonly StringName field7642_g = "IsShopMusic";

		public static readonly StringName field7643_H = "PlayShopAudio";

		public static readonly StringName field7644_h = "OpenProject";

		public static readonly StringName field7645_I = "CloseBench";

		public static readonly StringName field7646_i = "EndDay";

		public static readonly StringName field7647_J = "StartNextDay";

		public static readonly StringName field7648_j = "SyncShopStage";

		public static readonly StringName field7649_K = "RebuildShop";

		public static readonly StringName field7650_k = "GoUpstairs";

		public static readonly StringName field7651_L = "GoUpstairsForNight";

		public static readonly StringName field7652_l = "OpenProjectAtDesk";

		public static readonly StringName field7653_M = "ShowFloor";

		public static readonly StringName field7654_m = "QuitToMenu";

		public static readonly StringName field7655_N = "AutosaveTick";

		public static readonly StringName field7656_n = "AutosaveReset";

		public static readonly StringName field7657_O = "SaveProgress";

		public static readonly StringName field7658_o = "QuitGame";
	}

	public class Type848_B : PropertyName
	{
		public static readonly StringName field7659_A = "Current";

		public static readonly StringName field7660_a = "WorldRoot";

		public static readonly StringName field7661_B = "HudLayer";

		public static readonly StringName field7662_b = "ModalLayer";

		public static readonly StringName field7663_C = "TopLayer";

		public static readonly StringName field7664_c = "Transitioning";

		public static readonly StringName field7665_D = "Starting";

		public static readonly StringName field7666_d = "Upstairs";

		public static readonly StringName field7667_E = "FloorScene";

		public static readonly StringName field7668_e = "_fade";

		public static readonly StringName field7669_F = "_menu";

		public static readonly StringName field7670_f = "_hud";

		public static readonly StringName field7671_G = "_dayEnding";

		public static readonly StringName field7672_g = "_safePoll";

		public static readonly StringName field7673_H = "_lastBack";

		public static readonly StringName field7674_h = "_loadedOlder";

		public static readonly StringName field7675_I = "_nightOverDay";

		public static readonly StringName field7676_i = "_autosave";

		public static readonly StringName field7677_J = "_watch";

		public static readonly StringName field7678_j = "_seen";
	}

	public class Type849_b : SignalName
	{
	}

	[CompilerGenerated]
	private Screen field7598_A;

	[CompilerGenerated]
	private Node3D field7599_A;

	[CompilerGenerated]
	private Control field7600_A;

	[CompilerGenerated]
	private Control field7601_a;

	[CompilerGenerated]
	private Control field7602_B;

	[CompilerGenerated]
	private bool field7603_A;

	[CompilerGenerated]
	private Action<Screen> field7604_A;

	private ColorRect field7605_A;

	private MainMenu field7606_A;

	private ShopHud field7607_A;

	private bool field7608_a;

	private double field7609_A;

	private ulong field7610_A;

	public static bool field7611_B;

	private bool field7612_b;

	[CompilerGenerated]
	private bool field7613_C;

	public const string field7614_A = "music_rain";

	public const string field7615_a = "music_loft";

	[CompilerGenerated]
	private bool field7616_c;

	public const double field7617_a = 30.0;

	public static bool field7618_D;

	public const double field7619_B = 2.0;

	private int field7620_A = -1;

	private double field7621_b = 30.0;

	private double field7622_C;

	private long field7623_A;

	public Screen Current
	{
		[CompilerGenerated]
		get
		{
			return field7598_A;
		}
		[CompilerGenerated]
		private set
		{
			field7598_A = value;
		}
	}

	public Node3D WorldRoot
	{
		[CompilerGenerated]
		get
		{
			return field7599_A;
		}
		[CompilerGenerated]
		private set
		{
			field7599_A = value;
		}
	}

	public Control HudLayer
	{
		[CompilerGenerated]
		get
		{
			return field7600_A;
		}
		[CompilerGenerated]
		private set
		{
			field7600_A = value;
		}
	}

	public Control ModalLayer
	{
		[CompilerGenerated]
		get
		{
			return field7601_a;
		}
		[CompilerGenerated]
		private set
		{
			field7601_a = value;
		}
	}

	public Control TopLayer
	{
		[CompilerGenerated]
		get
		{
			return field7602_B;
		}
		[CompilerGenerated]
		private set
		{
			field7602_B = value;
		}
	}

	public bool Transitioning
	{
		[CompilerGenerated]
		get
		{
			return field7603_A;
		}
		[CompilerGenerated]
		private set
		{
			field7603_A = value;
		}
	}

	public static bool StartsInKios
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field7611_B;
			}
			return true;
		}
	}

	public bool Starting
	{
		[CompilerGenerated]
		get
		{
			return field7613_C;
		}
		[CompilerGenerated]
		private set
		{
			field7613_C = value;
		}
	}

	public static string BenchMusic
	{
		get
		{
			if (!(DayMusic == "music_rain"))
			{
				return "music_bench";
			}
			return "music_rain";
		}
	}

	private static string DayMusic
	{
		get
		{
			if (!Type2202_b.Method18625_A(Type841_x.Sim).field17837_A || Type841_x.Audio?.Method556_A("music", "music_rain", true) == null)
			{
				if ((Type841_x.State?.Day ?? 1) % 2 != 1)
				{
					return "music_shop_b";
				}
				return "music_shop_a";
			}
			return "music_rain";
		}
	}

	public static bool FarewellDay
	{
		get
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.KasirPaidToday)
			{
				return Type841_x.Audio?.Method556_A("music", "music_budi_pamit", true) != null;
			}
			return false;
		}
	}

	private static bool LoftPlays
	{
		get
		{
			GameRoot root = Type841_x.Root;
			if (root != null && root.Upstairs)
			{
				return Type841_x.Audio?.Method556_A("music", "music_loft", true) != null;
			}
			return false;
		}
	}

	public static string ShopMusic
	{
		get
		{
			if (!LoftPlays)
			{
				if (!FarewellDay)
				{
					return DayMusic;
				}
				return "music_budi_pamit";
			}
			return "music_loft";
		}
	}

	public bool Upstairs
	{
		[CompilerGenerated]
		get
		{
			return field7616_c;
		}
		[CompilerGenerated]
		private set
		{
			field7616_c = value;
		}
	}

	public ShopScene FloorScene
	{
		get
		{
			if (!Upstairs || Type841_x.Loft == null || !GodotObject.IsInstanceValid(Type841_x.Loft))
			{
				return Type841_x.Shop;
			}
			return Type841_x.Loft;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<Screen> P_0)
	{
		Action<Screen> action = field7604_A;
		Action<Screen> action2;
		do
		{
			action2 = action;
			Action<Screen> value = (Action<Screen>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7604_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<Screen> P_0)
	{
		Action<Screen> action = field7604_A;
		Action<Screen> action2;
		do
		{
			action2 = action;
			Action<Screen> value = (Action<Screen>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7604_A, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		Type841_x.Root = this;
		base.ProcessMode = ProcessModeEnum.Always;
		Type841_x.Settings = Type1039_U.Method9901_A();
		Type870_c.Method6849_A(Type841_x.Settings);
		Type841_x.Audio = new AudioManager
		{
			Name = "Audio"
		};
		AddChild(Type841_x.Audio, forceReadableName: false, InternalMode.Disabled);
		AddChild(new Atmosphere
		{
			Name = "Atmosphere"
		}, forceReadableName: false, InternalMode.Disabled);
		GetTree().Root.Theme = Type1419_p.Theme;
		WorldRoot = new Node3D
		{
			Name = "World"
		};
		AddChild(WorldRoot, forceReadableName: false, InternalMode.Disabled);
		HudLayer = Method6454_A("Hud", 10);
		ModalLayer = Method6454_A("Modals", 20);
		TopLayer = Method6454_A("Top", 30);
		TopLayer.AddChild(new Type1435_r
		{
			Name = "Toaster"
		}, forceReadableName: false, InternalMode.Disabled);
		Control control = Method6454_A("Fade", 100);
		field7605_A = new ColorRect
		{
			Color = new Color(0.06f, 0.065f, 0.09f),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field7605_A);
		control.AddChild(field7605_A, forceReadableName: false, InternalMode.Disabled);
		Type841_x.Settings.Method9904_b();
		Type976_p.Method7686_A(GetTree().Root);
		if (Type1045_v.Active)
		{
			Type979_Q.field8703_A = false;
		}
		Type979_Q.Method7716_A();
		Type843_y.Method6434_A(this);
		if (Type1045_v.Active)
		{
			Type1045_v.Method9977_A(this);
		}
		else
		{
			Method6453_A();
		}
	}

	private async void Method6453_A()
	{
		try
		{
			await Loader.Method6897_A(this);
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Root] loading screen failed: " + ex.Message);
			Type873_d.Method6885_b();
		}
		if (Current == Screen.None && !Transitioning)
		{
			Method6460_a();
		}
	}

	private Control Method6454_A(string P_0, int P_1)
	{
		CanvasLayer canvasLayer = new CanvasLayer
		{
			Name = P_0 + "Canvas",
			Layer = P_1
		};
		AddChild(canvasLayer, forceReadableName: false, InternalMode.Disabled);
		Control control = new Control
		{
			Name = P_0,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(control);
		canvasLayer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		return control;
	}

	public override void _Process(double P_0)
	{
		if (Type976_p.IsMobile && (field7609_A -= P_0) <= 0.0)
		{
			field7609_A = 1.0;
			Type976_p.Method7686_A(GetTree().Root);
		}
		Type792_W.Method6039_c();
		Type767_S.Method5891_b();
		Type1072_X.Method10108_B();
		Type771_T.Method5916_b();
		Type924_h.Method7173_B();
		Type979_Q.Method7719_A(P_0);
		bool flag = Type841_x.Sim == null;
		if (!flag)
		{
			Screen current = Current;
			bool flag2 = (uint)(current - 2) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		if (UpdateBlackoutThreat((float)P_0)) return;
		Type841_x.Sim.Method12164_A(P_0);
		if ((!Type1045_v.Active || field7618_D) && Type841_x.Sim.DayActive && !Transitioning)
		{
			Method6497_A(P_0);
		}
		if (Current == Screen.Bench && Type841_x.Sim.ProjectOpen && Type841_x.Sim.NightActive && Type841_x.State.Minute >= 1320f && field7620_A != Type841_x.State.Day)
		{
			field7620_A = Type841_x.State.Day;
			Type814_X.Method6302_A(Type870_c.Method6855_b("Sudah jam 22:00. Selesaikan langkah ini, lalu tekan Tunda: harinya ditutup begitu kamu keluar dari meja."));
		}
		if (!field7608_a && !Transitioning && Current == Screen.Shop && !Type1422_Q.AnyOpen && Type841_x.Sim.ShouldEndDay && (!Type1409_o.Enabled || !Type841_x.Sim.ConflictOn || Type841_x.Sim.PendingLeave == null))
		{
			if (Type841_x.Sim.ShouldOfferOvertime)
			{
				new OvertimeDialog().Method14110_B();
			}
			else if (Type841_x.Sim.ShouldOfferNight)
			{
				new Type2020_O().Method14110_B();
			}
			else
			{
				Method6482_E();
			}
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		Type976_p.Method7644_A(P_0);
		if (!Transitioning && !Type1045_v.Active)
		{
			bool flag = P_0 is InputEventKey { Pressed: not false } inputEventKey && inputEventKey.Keycode == Key.Escape;
			if (flag)
			{
				Screen current = Current;
				bool flag2 = (uint)(current - 2) <= 1u;
				flag = flag2;
			}
			if (flag && !Type1422_Q.AnyOpen)
			{
				GetViewport().SetInputAsHandled();
				new Type1553_c().Method14110_B();
			}
			if (!Type976_p.PhoneBuild && P_0 is InputEventKey { Pressed: not false } inputEventKey2 && inputEventKey2.Keycode == Key.F11)
			{
				Type841_x.Settings.Fullscreen = !Type841_x.Settings.Fullscreen;
				Type841_x.Settings.Method9904_b();
				Type841_x.Settings.Method9903_B();
			}
		}
	}

	public override void _Notification(int P_0)
	{
		if ((long)P_0 == 2015)
		{
			Type979_Q.Method7720_A(true);
		}
		else if ((long)P_0 == 2014)
		{
			Type979_Q.Method7720_A(false);
			Type924_h.Method7174_b();
			Type1072_X.Method10109_b();
		}
		else if ((long)P_0 == 1006)
		{
			Type979_Q.Method7722_b();
		}
		else if ((long)P_0 == 2009)
		{
			Type979_Q.Method7721_B();
		}
		if ((long)P_0 == 1006 || (long)P_0 == 2015)
		{
			if (Method6500_J())
			{
				GD.Print("[Root] saved on " + (((long)P_0 == 1006) ? "close" : "pause"));
				Type792_W.Method6065_C(Type1041_u.Slot);
			}
			Type792_W.Method6040_A(2500);
		}
		else
		{
			if ((long)P_0 != 1007)
			{
				return;
			}
			ulong ticksMsec = Time.GetTicksMsec();
			if (ticksMsec - field7610_A < 150)
			{
				return;
			}
			field7610_A = ticksMsec;
			GD.Print($"[Root] back (screen {Current}, dialogs {Type1422_Q.OpenCount})");
			if (Type976_p.IsMobile && Current == Screen.Menu && !Type1422_Q.AnyOpen)
			{
				if (!Transitioning)
				{
					new Type1534_a(Type870_c.Method6855_b("KELUAR DARI GAME?"), Type870_c.Method6855_b("Kamu bisa melanjutkan permainan kapan saja dari menu utama."), Type870_c.Method6855_b("Keluar"), Method6501_j, Type870_c.Method6855_b("Batal"), false, Type1472_V.Kind.Door).Method14110_B();
				}
				return;
			}
			Input.ParseInputEvent(new InputEventKey
			{
				Keycode = Key.Escape,
				PhysicalKeycode = Key.Escape,
				Pressed = true
			});
			Input.ParseInputEvent(new InputEventKey
			{
				Keycode = Key.Escape,
				PhysicalKeycode = Key.Escape,
				Pressed = false
			});
		}
	}

	public async Task Method6458_A(float P_0, float P_1 = 0.35f)
	{
		if (P_1 <= 0f || Type1045_v.Fast)
		{
			field7605_A.Color = new Color(field7605_A.Color, P_0);
			return;
		}
		Tween tween = CreateTween();
		tween.TweenProperty(field7605_A, "color:a", P_0, P_1).SetTrans(Tween.TransitionType.Sine);
		await ToSignal(tween, Tween.SignalName.Finished);
	}

	private void Method6459_A(Screen P_0)
	{
		Current = P_0;
		Type814_X.Method6304_A(field7604_A, delegate(Action<Screen> action)
		{
			action(P_0);
		});
	}

	public async void Method6460_a()
	{
		if (!Transitioning)
		{
			Transitioning = true;
			await Method6458_A(1f, (Current == Screen.None) ? 0f : 0.4f);
			Method6461_B();
			field7606_A = new MainMenu
			{
				Name = "MainMenu"
			};
			HudLayer.AddChild(field7606_A, forceReadableName: false, InternalMode.Disabled);
			Type841_x.Audio.Method570_b(null);
			Type841_x.Audio.Method569_B("music_menu");
			Method6459_A(Screen.Menu);
			await Method6458_A(0f, 0.6f);
			Transitioning = false;
		}
	}

	private void Method6461_B()
	{
		Type1422_Q.Method14119_D();
		ModalLayer.Method10165_a();
		field7620_A = -1;
		Type841_x.Audio?.Method567_A();
		if (field7606_A != null && GodotObject.IsInstanceValid(field7606_A))
		{
			field7606_A.QueueFree();
		}
		if (field7607_A != null && GodotObject.IsInstanceValid(field7607_A))
		{
			field7607_A.QueueFree();
		}
		if (Type841_x.Bench != null && GodotObject.IsInstanceValid(Type841_x.Bench))
		{
			Type841_x.Bench.QueueFree();
		}
		if (Type841_x.Tear != null && GodotObject.IsInstanceValid(Type841_x.Tear))
		{
			Type841_x.Tear.QueueFree();
		}
		if (Type841_x.Shop != null && GodotObject.IsInstanceValid(Type841_x.Shop))
		{
			Type841_x.Shop.QueueFree();
		}
		if (Type841_x.Loft != null && GodotObject.IsInstanceValid(Type841_x.Loft))
		{
			Type841_x.Loft.QueueFree();
		}
		field7606_A = null;
		field7607_A = null;
		Type841_x.Bench = null;
		Type841_x.Tear = null;
		Type841_x.Shop = null;
		Type841_x.Loft = null;
		Upstairs = false;
		Type841_x.Sim = null;
		Type841_x.State = null;
		field7608_a = false;
	}

	public void Method6463_b()
	{
		Method6464_A(Difficulty.Sedang);
	}

	public void Method6464_A(Difficulty P_0)
	{
		int num = (int)(Time.GetUnixTimeFromSystem() % 2147483647.0);
		Type867_b type867_b = (StartsInKios ? Type867_b.Method6801_A(num, P_0) : Type867_b.Method6800_A(num));
		Type775_U.Method5951_a(type867_b);
		Method6469_A(type867_b, true);
	}

	public void Method6465_C()
	{
		Type867_b type867_b = Type1041_u.Method9934_b();
		if (type867_b == null)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Tidak ada data simpanan."), ToastKind.Bad);
			return;
		}
		Type1041_u.Source loadedFrom = Type1041_u.LoadedFrom;
		bool flag = (uint)(loadedFrom - 3) <= 1u;
		field7612_b = flag;
		Method6469_A(type867_b, false);
	}

	public void Method6466_c()
	{
		Type867_b type867_b = Type1041_u.Method9935_C();
		if (type867_b == null)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Tidak ada data simpanan."), ToastKind.Bad);
		}
		else
		{
			Method6469_A(type867_b, false);
		}
	}

	public async void Method6469_A(Type867_b P_0, bool P_1)
	{
		if (!Transitioning)
		{
			Transitioning = true;
			Starting = true;
			await Method6458_A(1f, 0.4f);
			Type979_Q.Method7718_a("memuat toko");
			Method6461_B();
			Type1331_D type1331_D = (P_1 ? null : P_0.Resume);
			P_0.Resume = null;
			Type841_x.State = P_0;
			Starting = false;
			Type841_x.Sim = new Type1218_G(P_0);
			if (type1331_D != null && type1331_D.DayClosed)
			{
				Type841_x.Sim.Method12360_Bf();
			}
			ShopScene node = (Type841_x.Shop = new ShopScene
			{
				Name = "Shop"
			});
			WorldRoot.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			field7607_A = new ShopHud
			{
				Name = "ShopHud"
			};
			HudLayer.AddChild(field7607_A, forceReadableName: false, InternalMode.Disabled);
			if (type1331_D != null && !type1331_D.DayClosed)
			{
				Type841_x.Sim.Method12304_A(type1331_D);
			}
			else
			{
				Type841_x.Sim.Method12167_f(type1331_D != null);
				Type1041_u.Method9930_B(P_0);
				Type792_W.Method6065_C(Type1041_u.Slot);
			}
			if (P_1)
			{
				Type1041_u.Method9936_c();
			}
			Method6498_i();
			Method6477_D();
			Method6459_A(Screen.Shop);
			await Method6458_A(0f, 0.7f);
			Transitioning = false;
			if (field7612_b)
			{
				field7612_b = false;
				Type814_X.Method6302_A(Type870_c.Method6855_b("Simpanan terakhir rusak. Dilanjutkan dari simpanan sebelumnya."), ToastKind.Bad);
			}
		}
	}

	public static bool Method6471_A(string P_0)
	{
		if (P_0 == "music_rain" || P_0 == "music_bench")
		{
			return true;
		}
		return false;
	}

	public static bool Method6476_a(string P_0)
	{
		switch (P_0)
		{
		case "music_rain":
		case "music_shop_a":
		case "music_shop_b":
		case "music_budi_pamit":
		case "music_loft":
			return true;
		default:
			return false;
		}
	}

	private void Method6477_D()
	{
		Type841_x.Audio.Method570_b("amb_shop");
		Type841_x.Audio.Method569_B(ShopMusic);
	}

	public async void Method6478_A(Type863_A P_0)
	{
        if(P_0 != null && P_0.PaymentRequired && P_0.AdvancePaid == 0)
        {
            if(Type841_x.Shop?.AtCounter == false) {Type814_X.Method6302_A("Walk to the cash register to collect payment.",ToastKind.Bad);return;}
            Type814_X.Method6302_A("Tap the cash register to collect payment.",ToastKind.Info);return;
        }
        if(Type841_x.Shop?.AtWorkbench == false)
        {
            Type841_x.Shop.CarriedTicket=P_0;
            Type814_X.Method6302_A("Carry the device to the workbench.",ToastKind.Good);return;
        }
		if (Transitioning || Current != Screen.Shop || Type841_x.Sim == null)
		{
			return;
		}
		if (!Type841_x.Sim.Method12236_a(P_0, out var text))
		{
			Type814_X.Method6302_A(text ?? Type870_c.Method6855_b("Tidak bisa memulai servis."), ToastKind.Bad);
		}
		else if (Type841_x.Sim.Method12237_Q(P_0))
		{
			Transitioning = true;
            Type841_x.Audio.Method561_A("ui_confirm");
            if (Type841_x.Shop != null)
            {
                var shop = Type841_x.Shop;
                var tilt = CreateTween();
                tilt.TweenMethod(Callable.From<float>(v => shop.SeatedTilt = v), 0f, 0.8f, 0.5f).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                await ToSignal(tilt, Tween.SignalName.Finished);
            }
            await Method6458_A(1f);
			Type841_x.Sim.InBench = true;
			Method6494_a(false);
			Type841_x.Shop?.Actors?.Method162_a(null);
			if (Type841_x.Shop != null) Type841_x.Shop.SeatedTilt = 0f;
            Type841_x.Shop?.Method18763_A(false);
			if (field7607_A != null)
			{
				field7607_A.Visible = false;
			}
			BenchScene benchScene = (Type841_x.Bench = new BenchScene
			{
				Name = "Bench"
			});
			WorldRoot.AddChild(benchScene, forceReadableName: false, InternalMode.Disabled);
			benchScene.Method1393_A(P_0);
			Type841_x.Audio.Method570_b("amb_bench");
			Type841_x.Audio.Method569_B(BenchMusic);
			Method6459_A(Screen.Bench);
			await Method6458_A(0f, 0.45f);
			Transitioning = false;
		}
	}

	public async void Method6479_a(Type863_A P_0)
	{
		if (!Transitioning && Current == Screen.Bench && Type841_x.Sim != null && P_0 != null && P_0.State == TicketState.InRepair)
		{
			Transitioning = true;
			await Method6458_A(1f);
			Type841_x.Audio.Method567_A();
			if (Type841_x.Bench != null && GodotObject.IsInstanceValid(Type841_x.Bench))
			{
				Type841_x.Bench.QueueFree();
			}
			BenchScene benchScene = (Type841_x.Bench = new BenchScene
			{
				Name = "Bench"
			});
			WorldRoot.AddChild(benchScene, forceReadableName: true, InternalMode.Disabled);
			benchScene.Method1393_A(P_0);
			await Method6458_A(0f, 0.45f);
			Transitioning = false;
		}
	}

	public async void Method6480_d()
	{
		if (Transitioning || Current != Screen.Shop || Type841_x.Sim == null || field7608_a)
		{
			return;
		}
		if (!Type841_x.Sim.Method11999_a(out var text))
		{
			if (!string.IsNullOrEmpty(text))
			{
				Type814_X.Method6302_A(text, ToastKind.Bad);
			}
			return;
		}
		bool projectTorn = Type841_x.Sim.ProjectTorn;
		Type863_A type863_A = (projectTorn ? null : Type841_x.Sim.Method11997_af());
		Transitioning = true;
		Type841_x.Audio.Method561_A("ui_confirm");
		await Method6458_A(1f);
		Type841_x.Sim.InBench = true;
		Type841_x.Sim.Method12000_e(true);
		Method6494_a(true);
		Type841_x.Loft?.Actors?.Method163_B("desk_spot");
		FloorScene?.Method18763_A(false);
		if (field7607_A != null)
		{
			field7607_A.Visible = false;
		}
		if (projectTorn)
		{
			TearScene tearScene = (Type841_x.Tear = new TearScene
			{
				Name = "Tear"
			});
			WorldRoot.AddChild(tearScene, forceReadableName: false, InternalMode.Disabled);
			tearScene.Method13665_A();
		}
		else
		{
			BenchScene benchScene = (Type841_x.Bench = new BenchScene
			{
				Name = "Bench"
			});
			WorldRoot.AddChild(benchScene, forceReadableName: false, InternalMode.Disabled);
			benchScene.Method1393_A(type863_A);
		}
		Type841_x.Audio.Method570_b("amb_bench");
		Type841_x.Audio.Method569_B(BenchMusic);
		Method6459_A(Screen.Bench);
		await Method6458_A(0f, 0.45f);
		Transitioning = false;
	}

	public async void Method6481_A(bool P_0 = false)
	{
		if (!Transitioning && Current == Screen.Bench)
		{
			Transitioning = true;
			await Method6458_A(1f);
			Type841_x.Audio.Method567_A();
			Type979_Q.Method7718_a("meja ditutup");
			if (Type841_x.Bench != null && GodotObject.IsInstanceValid(Type841_x.Bench))
			{
				Type841_x.Bench.QueueFree();
			}
			Type841_x.Bench = null;
			if (Type841_x.Tear != null && GodotObject.IsInstanceValid(Type841_x.Tear))
			{
				Type841_x.Tear.QueueFree();
			}
			Type841_x.Tear = null;
			bool num = Type841_x.Sim?.ProjectOpen ?? false;
			if (Type841_x.Sim != null)
			{
				Type841_x.Sim.InBench = false;
				Type841_x.Sim.Method12000_e(false);
			}
			if (num && P_0)
			{
				Method6494_a(false);
			}
			if (num)
			{
				FloorScene?.Method18763_A(true);
			}
			else
			{
				Type841_x.Shop?.Method18763_A(true);
			}
			if (field7607_A != null)
			{
				field7607_A.Visible = true;
			}
			Method6477_D();
			Method6459_A(Screen.Shop);
			await Method6458_A(0f, 0.45f);
			Transitioning = false;
		}
	}

	public void Method6482_E()
	{
		if (!field7608_a && Type841_x.Sim != null && Type841_x.Sim.DayActive && Current == Screen.Shop)
		{
			field7608_a = true;
			Type841_x.Audio.Method561_A("day_end");
			Type841_x.Audio.Method569_B("music_summary");
			Type841_x.Sim.Method12168_aT();
			if (Type841_x.Sim.IsGameOver)
			{
				Type1041_u.Method9937_D();
				Type792_W.Method6065_C(Type1041_u.Slot);
			}
			else
			{
				Type983_R.Method7743_A(Type841_x.State);
				Type953_N.Method7535_A(Type841_x.State);
				Type771_T.Method5914_A(Type841_x.State, Method6484_F());
			}
		}
	}

	public async void Method6483_e()
	{
		if (!Transitioning && Type841_x.Sim != null)
		{
			Transitioning = true;
			Type866_B type866_B = Method6484_F();
			await Method6458_A(1f, 0.5f);
			Method6494_a(false);
			bool flag = Type841_x.Sim.Method12360_Bf();
			Method6485_f();
			Type841_x.Sim.Method12167_f(true);
			Type1041_u.Method9930_B(Type841_x.State);
			Type792_W.Method6065_C(Type1041_u.Slot);
			Method6498_i();
			field7608_a = false;
			Method6477_D();
			Type841_x.Audio.Method561_A("day_start");
			await Method6458_A(0f, 0.7f);
			Transitioning = false;
			if (flag)
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b("Ruang bengkel siap! Meja kerja dan rak antrian pindah ke sebelah."), ToastKind.Good);
			}
			Type771_T.Method5915_A(type866_B);
		}
	}

	private static Type866_B Method6484_F()
	{
		List<Type866_B> list = Type841_x.State?.History;
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list[list.Count - 1];
	}

	public bool Method6485_f()
	{
		if (Type841_x.Sim == null || Type841_x.Shop == null || !GodotObject.IsInstanceValid(Type841_x.Shop) || Type841_x.Shop.Layout == null)
		{
			return false;
		}
		if (Type841_x.Shop.Layout.IsKios == Type841_x.Sim.InKios || Type841_x.Shop.Layout.field17924_A)
		{
			return false;
		}
		Method6486_G();
		return true;
	}

	private void Method6486_G()
	{
		ShopScene shop = Type841_x.Shop;
		if (shop != null && GodotObject.IsInstanceValid(shop))
		{
			WorldRoot.RemoveChild(shop);
			shop.QueueFree();
		}
		ShopScene node = (Type841_x.Shop = new ShopScene
		{
			Name = "Shop"
		});
		WorldRoot.AddChild(node, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method6489_g()
	{
		Method6493_A(true, null);
	}

	public void Method6490_A(Action P_0 = null)
	{
		Method6493_A(false, P_0);
	}

	public bool Method6491_H()
	{
		if (Type841_x.Sim == null || Transitioning || Current != Screen.Shop || field7608_a || !Type841_x.Sim.LoftReady)
		{
			return false;
		}
		if (!Type841_x.Sim.Method11994_aF())
		{
			return false;
		}
		Type979_Q.Method7718_a("malam di lantai atas");
		Method6489_g();
		return true;
	}

	public void Method6492_h()
	{
		if (Upstairs && Type841_x.Loft != null && GodotObject.IsInstanceValid(Type841_x.Loft))
		{
			Type841_x.Loft.Method18769_A("desk_spot", Method6480_d);
		}
		else
		{
			Method6480_d();
		}
	}

	private async void Method6493_A(bool P_0, Action P_1)
	{
		if (Upstairs == P_0)
		{
			P_1?.Invoke();
		}
		else if (!Transitioning && Current == Screen.Shop && Type841_x.Sim != null && Type841_x.Shop != null && !field7608_a && (!P_0 || Type841_x.Sim.LoftReady))
		{
			Transitioning = true;
			Type841_x.Audio?.Method561_A(P_0 ? "stairs_up" : "stairs_down", -4f, 1f, 0.02f);
			await Method6458_A(1f, 0.3f);
			Method6494_a(P_0);
			await Method6458_A(0f, 0.4f);
			Transitioning = false;
			P_1?.Invoke();
		}
	}

	private void Method6494_a(bool P_0)
	{
		if (Type841_x.Sim == null || Type841_x.Shop == null || !GodotObject.IsInstanceValid(Type841_x.Shop))
		{
			Upstairs = false;
			return;
		}
		if (P_0 && !Type841_x.Sim.LoftReady)
		{
			P_0 = false;
		}
		if (P_0 && (Type841_x.Loft == null || !GodotObject.IsInstanceValid(Type841_x.Loft)))
		{
			ShopScene shopScene = (Type841_x.Loft = new ShopScene
			{
				Name = "Loft",
				IsLoft = true
			});
			shopScene.Method18763_A(false);
			WorldRoot.AddChild(shopScene, forceReadableName: false, InternalMode.Disabled);
		}
		if (Upstairs == P_0)
		{
			return;
		}
		Upstairs = P_0;
		if (P_0)
		{
			Type841_x.Shop.Method18763_A(false);
			Type841_x.Shop.Actors?.Method162_a("stairs_spot");
			Type841_x.Loft.Method18763_A(true);
			Type841_x.Loft.Method18767_b(0f);
			Type841_x.Loft.Actors?.Method163_B("stairs_spot");
			Type841_x.Sim.Method11927_Z();
		}
		else
		{
			if (Type841_x.Loft != null && GodotObject.IsInstanceValid(Type841_x.Loft))
			{
				Type841_x.Loft.Method18763_A(false);
			}
			Type841_x.Shop.Actors?.Method162_a("stairs_spot");
			Type841_x.Shop.Method18763_A(true);
		}
		if (Type841_x.Audio != null && Method6476_a(Type841_x.Audio.MusicName))
		{
			Type841_x.Audio.Method569_B(ShopMusic, 1.2f);
		}
	}

	public void Method6496_I()
	{
		if (Method6500_J())
		{
			Type792_W.Method6065_C(Type1041_u.Slot);
		}
		Method6460_a();
	}

	private void Method6497_A(double P_0)
	{
		field7621_b -= P_0;
		if ((field7622_C -= P_0) <= 0.0)
		{
			field7622_C = 0.5;
			long num = Method6499_A(Type841_x.State);
			if (num != field7623_A)
			{
				field7623_A = num;
				field7621_b = Math.Min(field7621_b, 2.0);
			}
		}
		if (field7621_b <= 0.0)
		{
			Method6500_J();
		}
	}

	private void Method6498_i()
	{
		field7621_b = 30.0;
		field7622_C = 0.5;
		field7623_A = ((Type841_x.State != null) ? Method6499_A(Type841_x.State) : 0);
	}

	private static long Method6499_A(Type867_b P_0)
	{
		long money = P_0.Money;
		money = money * 31 + P_0.Xp;
		money = money * 31 + P_0.Level;
		money = money * 31 + (long)MathF.Round(P_0.Reputation * 10f);
		money = money * 31 + P_0.NextTicketNo;
		money = money * 31 + P_0.Upgrades.Count;
		money = money * 31 + P_0.Tickets.Count;
		money = money * 31 + P_0.Pickups.Count;
		Type866_B today = P_0.Today;
		if (today != null)
		{
			money = money * 31 + today.Accepted * 7 + today.Served * 13 + today.Lost * 17 + today.Failed * 19;
		}
		Type1296_Q letter = P_0.Letter;
		if (letter != null)
		{
			money = money * 31 + letter.Count * 7 + letter.Tries * 13 + letter.Owned.Count * 17 + ((!string.IsNullOrEmpty(letter.Number)) ? 19 : 0);
		}
		Type1352_M vlog = P_0.Vlog;
		if (vlog != null)
		{
			money = money * 31 + vlog.Met * 7 + vlog.Scammed * 13 + (vlog.Code?.Length ?? 0) * 17 + (vlog.FakeCode?.Length ?? 0) * 19 + vlog.ScamDay * 23;
		}
		foreach (Type863_A ticket in P_0.Tickets)
		{
			money = money * 31 + ticket.No * 131 + (int)ticket.State * 16 + ticket.StepIndex;
		}
		long num = 0L;
		foreach (KeyValuePair<string, int> item in P_0.Inventory)
		{
			num += (long)item.Key.GetHashCode() * (long)(item.Value + 1);
		}
		foreach (KeyValuePair<string, int> toolLevel in P_0.ToolLevels)
		{
			num += (long)toolLevel.Key.GetHashCode() * (long)(toolLevel.Value + 3);
		}
		foreach (KeyValuePair<string, bool> flag in P_0.Flags)
		{
			num += (long)flag.Key.GetHashCode() * (long)(flag.Value ? 5 : 7);
		}
		Type1304_s loft = P_0.Loft;
		if (loft != null)
		{
			if (loft.Pick != null)
			{
				foreach (KeyValuePair<string, string> item2 in loft.Pick)
				{
					num += (long)item2.Key.GetHashCode() * (long)((item2.Value?.GetHashCode() ?? 0) + 11);
				}
			}
			if (loft.Shelf != null)
			{
				foreach (Type1309_U item3 in loft.Shelf)
				{
					num += (long)item3.No * (long)(item3.On ? 23 : 29);
				}
			}
			Type1301_r klub = loft.Klub;
			if (klub != null)
			{
				num += (long)klub.VisitDay * 37L + (long)klub.Answer * 41L + (klub.Over ? 43 : 0) + (long)(klub.Orders?.Count ?? 0) * 47L;
			}
		}
		return money * 31 + num;
	}

	public bool Method6500_J()
	{
		bool flag = Type841_x.State == null || Type841_x.Sim == null || Type841_x.Sim.IsGameOver;
		if (!flag)
		{
			Screen current = Current;
			bool flag2 = (uint)(current - 2) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		Method6498_i();
		Type841_x.State.Resume = Type841_x.Sim.Method12303_Bb();
		bool result = Type1041_u.Method9928_a(Type841_x.State);
		Type841_x.State.Resume = null;
		return result;
	}

	public void Method6501_j()
	{
		Type979_Q.Method7722_b();
		GetTree().Quit();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(31)
		{
			new MethodInfo(Type847_a.field7629_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7630_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7631_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "layer", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7632_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7633_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type847_a.field7634_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7635_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7636_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7637_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7638_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7638_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "difficulty", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7639_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7640_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7641_G, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7642_g, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7643_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7644_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7645_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "downstairs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7646_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7647_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7648_j, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7649_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7650_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7651_L, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7652_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7653_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "up", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7654_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7655_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type847_a.field7656_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7657_O, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type847_a.field7658_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type847_a.field7629_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7630_a && P_1.Count == 0)
		{
			Method6453_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7631_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method6454_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type847_a.field7632_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7633_C && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7634_c && P_1.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7635_D && P_1.Count == 1)
		{
			Method6459_A(VariantUtils.ConvertTo<Screen>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7636_d && P_1.Count == 0)
		{
			Method6460_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7637_E && P_1.Count == 0)
		{
			Method6461_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7638_e && P_1.Count == 0)
		{
			Method6463_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7638_e && P_1.Count == 1)
		{
			Method6464_A(VariantUtils.ConvertTo<Difficulty>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7639_F && P_1.Count == 0)
		{
			Method6465_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7640_f && P_1.Count == 0)
		{
			Method6466_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7641_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6471_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type847_a.field7642_g && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6476_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type847_a.field7643_H && P_1.Count == 0)
		{
			Method6477_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7644_h && P_1.Count == 0)
		{
			Method6480_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7645_I && P_1.Count == 1)
		{
			Method6481_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7646_i && P_1.Count == 0)
		{
			Method6482_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7647_J && P_1.Count == 0)
		{
			Method6483_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7648_j && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6485_f());
			return true;
		}
		if (method == Type847_a.field7649_K && P_1.Count == 0)
		{
			Method6486_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7650_k && P_1.Count == 0)
		{
			Method6489_g();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7651_L && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6491_H());
			return true;
		}
		if (method == Type847_a.field7652_l && P_1.Count == 0)
		{
			Method6492_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7653_M && P_1.Count == 1)
		{
			Method6494_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7654_m && P_1.Count == 0)
		{
			Method6496_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7655_N && P_1.Count == 1)
		{
			Method6497_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7656_n && P_1.Count == 0)
		{
			Method6498_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type847_a.field7657_O && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6500_J());
			return true;
		}
		if (method == Type847_a.field7658_o && P_1.Count == 0)
		{
			Method6501_j();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method6504_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type847_a.field7641_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6471_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type847_a.field7642_g && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method6476_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type847_a.field7629_A)
		{
			return true;
		}
		if (method == Type847_a.field7630_a)
		{
			return true;
		}
		if (method == Type847_a.field7631_B)
		{
			return true;
		}
		if (method == Type847_a.field7632_b)
		{
			return true;
		}
		if (method == Type847_a.field7633_C)
		{
			return true;
		}
		if (method == Type847_a.field7634_c)
		{
			return true;
		}
		if (method == Type847_a.field7635_D)
		{
			return true;
		}
		if (method == Type847_a.field7636_d)
		{
			return true;
		}
		if (method == Type847_a.field7637_E)
		{
			return true;
		}
		if (method == Type847_a.field7638_e)
		{
			return true;
		}
		if (method == Type847_a.field7639_F)
		{
			return true;
		}
		if (method == Type847_a.field7640_f)
		{
			return true;
		}
		if (method == Type847_a.field7641_G)
		{
			return true;
		}
		if (method == Type847_a.field7642_g)
		{
			return true;
		}
		if (method == Type847_a.field7643_H)
		{
			return true;
		}
		if (method == Type847_a.field7644_h)
		{
			return true;
		}
		if (method == Type847_a.field7645_I)
		{
			return true;
		}
		if (method == Type847_a.field7646_i)
		{
			return true;
		}
		if (method == Type847_a.field7647_J)
		{
			return true;
		}
		if (method == Type847_a.field7648_j)
		{
			return true;
		}
		if (method == Type847_a.field7649_K)
		{
			return true;
		}
		if (method == Type847_a.field7650_k)
		{
			return true;
		}
		if (method == Type847_a.field7651_L)
		{
			return true;
		}
		if (method == Type847_a.field7652_l)
		{
			return true;
		}
		if (method == Type847_a.field7653_M)
		{
			return true;
		}
		if (method == Type847_a.field7654_m)
		{
			return true;
		}
		if (method == Type847_a.field7655_N)
		{
			return true;
		}
		if (method == Type847_a.field7656_n)
		{
			return true;
		}
		if (method == Type847_a.field7657_O)
		{
			return true;
		}
		if (method == Type847_a.field7658_o)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type848_B.field7659_A)
		{
			Current = VariantUtils.ConvertTo<Screen>(in value);
			return true;
		}
		if (name == Type848_B.field7660_a)
		{
			WorldRoot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type848_B.field7661_B)
		{
			HudLayer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type848_B.field7662_b)
		{
			ModalLayer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type848_B.field7663_C)
		{
			TopLayer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type848_B.field7664_c)
		{
			Transitioning = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type848_B.field7665_D)
		{
			Starting = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type848_B.field7666_d)
		{
			Upstairs = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type848_B.field7668_e)
		{
			field7605_A = VariantUtils.ConvertTo<ColorRect>(in value);
			return true;
		}
		if (name == Type848_B.field7669_F)
		{
			field7606_A = VariantUtils.ConvertTo<MainMenu>(in value);
			return true;
		}
		if (name == Type848_B.field7670_f)
		{
			field7607_A = VariantUtils.ConvertTo<ShopHud>(in value);
			return true;
		}
		if (name == Type848_B.field7671_G)
		{
			field7608_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type848_B.field7672_g)
		{
			field7609_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type848_B.field7673_H)
		{
			field7610_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type848_B.field7674_h)
		{
			field7612_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type848_B.field7675_I)
		{
			field7620_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type848_B.field7676_i)
		{
			field7621_b = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type848_B.field7677_J)
		{
			field7622_C = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type848_B.field7678_j)
		{
			field7623_A = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type848_B.field7659_A)
		{
			value = VariantUtils.CreateFrom<Screen>(Current);
			return true;
		}
		if (name == Type848_B.field7660_a)
		{
			value = VariantUtils.CreateFrom<Node3D>(WorldRoot);
			return true;
		}
		Control from;
		if (name == Type848_B.field7661_B)
		{
			from = HudLayer;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type848_B.field7662_b)
		{
			from = ModalLayer;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type848_B.field7663_C)
		{
			from = TopLayer;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type848_B.field7664_c)
		{
			from2 = Transitioning;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type848_B.field7665_D)
		{
			from2 = Starting;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type848_B.field7666_d)
		{
			from2 = Upstairs;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type848_B.field7667_E)
		{
			value = VariantUtils.CreateFrom<ShopScene>(FloorScene);
			return true;
		}
		if (name == Type848_B.field7668_e)
		{
			value = VariantUtils.CreateFrom(in field7605_A);
			return true;
		}
		if (name == Type848_B.field7669_F)
		{
			value = VariantUtils.CreateFrom(in field7606_A);
			return true;
		}
		if (name == Type848_B.field7670_f)
		{
			value = VariantUtils.CreateFrom(in field7607_A);
			return true;
		}
		if (name == Type848_B.field7671_G)
		{
			value = VariantUtils.CreateFrom(in field7608_a);
			return true;
		}
		if (name == Type848_B.field7672_g)
		{
			value = VariantUtils.CreateFrom(in field7609_A);
			return true;
		}
		if (name == Type848_B.field7673_H)
		{
			value = VariantUtils.CreateFrom(in field7610_A);
			return true;
		}
		if (name == Type848_B.field7674_h)
		{
			value = VariantUtils.CreateFrom(in field7612_b);
			return true;
		}
		if (name == Type848_B.field7675_I)
		{
			value = VariantUtils.CreateFrom(in field7620_A);
			return true;
		}
		if (name == Type848_B.field7676_i)
		{
			value = VariantUtils.CreateFrom(in field7621_b);
			return true;
		}
		if (name == Type848_B.field7677_J)
		{
			value = VariantUtils.CreateFrom(in field7622_C);
			return true;
		}
		if (name == Type848_B.field7678_j)
		{
			value = VariantUtils.CreateFrom(in field7623_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type848_B.field7659_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7660_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7661_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7662_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7663_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type848_B.field7664_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7668_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7669_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7670_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type848_B.field7671_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type848_B.field7672_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type848_B.field7673_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type848_B.field7674_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type848_B.field7665_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type848_B.field7666_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type848_B.field7667_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type848_B.field7675_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type848_B.field7676_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type848_B.field7677_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type848_B.field7678_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type848_B.field7659_A, Variant.From<Screen>(Current));
		P_0.AddProperty(Type848_B.field7660_a, Variant.From<Node3D>(WorldRoot));
		P_0.AddProperty(Type848_B.field7661_B, Variant.From<Control>(HudLayer));
		P_0.AddProperty(Type848_B.field7662_b, Variant.From<Control>(ModalLayer));
		P_0.AddProperty(Type848_B.field7663_C, Variant.From<Control>(TopLayer));
		P_0.AddProperty(Type848_B.field7664_c, Variant.From<bool>(Transitioning));
		P_0.AddProperty(Type848_B.field7665_D, Variant.From<bool>(Starting));
		P_0.AddProperty(Type848_B.field7666_d, Variant.From<bool>(Upstairs));
		P_0.AddProperty(Type848_B.field7668_e, Variant.From(in field7605_A));
		P_0.AddProperty(Type848_B.field7669_F, Variant.From(in field7606_A));
		P_0.AddProperty(Type848_B.field7670_f, Variant.From(in field7607_A));
		P_0.AddProperty(Type848_B.field7671_G, Variant.From(in field7608_a));
		P_0.AddProperty(Type848_B.field7672_g, Variant.From(in field7609_A));
		P_0.AddProperty(Type848_B.field7673_H, Variant.From(in field7610_A));
		P_0.AddProperty(Type848_B.field7674_h, Variant.From(in field7612_b));
		P_0.AddProperty(Type848_B.field7675_I, Variant.From(in field7620_A));
		P_0.AddProperty(Type848_B.field7676_i, Variant.From(in field7621_b));
		P_0.AddProperty(Type848_B.field7677_J, Variant.From(in field7622_C));
		P_0.AddProperty(Type848_B.field7678_j, Variant.From(in field7623_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type848_B.field7659_A, out var value))
		{
			Current = value.As<Screen>();
		}
		if (P_0.TryGetProperty(Type848_B.field7660_a, out var value2))
		{
			WorldRoot = value2.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type848_B.field7661_B, out var value3))
		{
			HudLayer = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type848_B.field7662_b, out var value4))
		{
			ModalLayer = value4.As<Control>();
		}
		if (P_0.TryGetProperty(Type848_B.field7663_C, out var value5))
		{
			TopLayer = value5.As<Control>();
		}
		if (P_0.TryGetProperty(Type848_B.field7664_c, out var value6))
		{
			Transitioning = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type848_B.field7665_D, out var value7))
		{
			Starting = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type848_B.field7666_d, out var value8))
		{
			Upstairs = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type848_B.field7668_e, out var value9))
		{
			field7605_A = value9.As<ColorRect>();
		}
		if (P_0.TryGetProperty(Type848_B.field7669_F, out var value10))
		{
			field7606_A = value10.As<MainMenu>();
		}
		if (P_0.TryGetProperty(Type848_B.field7670_f, out var value11))
		{
			field7607_A = value11.As<ShopHud>();
		}
		if (P_0.TryGetProperty(Type848_B.field7671_G, out var value12))
		{
			field7608_a = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type848_B.field7672_g, out var value13))
		{
			field7609_A = value13.As<double>();
		}
		if (P_0.TryGetProperty(Type848_B.field7673_H, out var value14))
		{
			field7610_A = value14.As<ulong>();
		}
		if (P_0.TryGetProperty(Type848_B.field7674_h, out var value15))
		{
			field7612_b = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type848_B.field7675_I, out var value16))
		{
			field7620_A = value16.As<int>();
		}
		if (P_0.TryGetProperty(Type848_B.field7676_i, out var value17))
		{
			field7621_b = value17.As<double>();
		}
		if (P_0.TryGetProperty(Type848_B.field7677_J, out var value18))
		{
			field7622_C = value18.As<double>();
		}
		if (P_0.TryGetProperty(Type848_B.field7678_j, out var value19))
		{
			field7623_A = value19.As<long>();
		}
	}
}
