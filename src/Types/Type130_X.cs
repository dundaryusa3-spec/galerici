using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_E;

public sealed class Type130_X : Type294_X
{
	public sealed class Type131_A
	{
		public string field1433_A;

		public string field1434_a;

		public string field1435_B;

		public Action field1436_A;

		public Func<Rect2?> field1437_A;

		public Func<Rect2?> field1438_a;

		public string field1439_b;

		public bool field1440_A;

		public bool field1441_a;
	}

	public const string field1416_A = "primer_";

	private readonly BenchScene field1417_A;

	private readonly MiniGame field1418_A;

	private readonly Type134_k field1419_A;

	private readonly BenchHud field1420_A;

	private readonly string field1421_a;

	private Type289_w field1422_A;

	private Type295_x field1423_A;

	private string field1424_B;

	private bool field1425_A = true;

	private Type131_A field1426_A;

	private ulong field1427_A;

	private bool field1428_a;

	[CompilerGenerated]
	private bool field1429_B;

	[CompilerGenerated]
	private readonly string field1430_b;

	[CompilerGenerated]
	private Rect2? field1431_A;

	[CompilerGenerated]
	private Rect2? field1432_a;

	public bool IntroSeen
	{
		[CompilerGenerated]
		get
		{
			return field1429_B;
		}
		[CompilerGenerated]
		private set
		{
			field1429_B = value;
		}
	}

	public Type131_A Now
	{
		get
		{
			if (!field1428_a)
			{
				return field1426_A;
			}
			return null;
		}
	}

	public Type289_w CardNow
	{
		get
		{
			if (!CardGone)
			{
				return field1422_A;
			}
			return null;
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return field1430_b;
		}
	}

	private bool CardGone
	{
		get
		{
			if (field1422_A != null && GodotObject.IsInstanceValid(field1422_A))
			{
				return field1422_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public bool Live
	{
		get
		{
			if (!field1428_a && field1426_A != null)
			{
				return Engine.GetProcessFrames() - field1427_A <= 2;
			}
			return false;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field1431_A;
		}
		[CompilerGenerated]
		private set
		{
			field1431_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field1432_a;
		}
		[CompilerGenerated]
		private set
		{
			field1432_a = value;
		}
	}

	public string Label
	{
		get
		{
			if (field1426_A?.field1439_b != null)
			{
				return Type1076_Y.Method10137_a(field1426_A.field1439_b);
			}
			return null;
		}
	}

	public Vector2? Side => null;

	public bool Framed => field1426_A?.field1440_A ?? false;

	public bool FrameOnly => field1426_A?.field1441_a ?? false;

	public float CardBottom
	{
		get
		{
			if (CardGone || !field1425_A || !field1422_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field1422_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field1422_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	public static Type130_X Method1149_A(BenchScene P_0, MiniGame P_1)
	{
		if (P_0?.Hud == null || P_1 == null || !Type775_U.Enabled || !Type775_U.Method5950_A(Type841_x.State))
		{
			return null;
		}
		Type134_k type134_k = Type134_k.Method1169_C(P_1);
		string text = type134_k?.Virtual_A(P_1);
		if (text == null || Type841_x.State.Method6804_B("primer_" + text))
		{
			return null;
		}
		return new Type130_X(P_0, P_1, type134_k, text);
	}

	private Type130_X(BenchScene P_0, MiniGame P_1, Type134_k P_2, string P_3)
	{
		field1417_A = P_0;
		field1418_A = P_1;
		field1419_A = P_2;
		field1420_A = P_0.Hud;
		field1430_b = P_3;
		field1421_a = "primer_" + P_3;
		field1423_A = new Type295_x(this)
		{
			Name = "PrimerPointer"
		};
		field1420_A.AddChild(field1423_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	public static string Method1151_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	public static string Method1152_a(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13945_F);
	}

	public static string Method1153_B(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13947_G);
	}

	public static Rect2? Method1154_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || P_0.IsQueuedForDeletion() || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	public static Rect2 Method1155_A(Vector2 P_0, float P_1 = 34f)
	{
		return new Rect2(P_0 - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	public void Method1156_A(float P_0)
	{
		if (field1428_a)
		{
			return;
		}
		Type131_A type131_A = null;
		try
		{
			switch (field1417_A.State)
			{
			case BenchScene.Phase.WaitTool:
				type131_A = Method1157_A();
				break;
			case BenchScene.Phase.Playing:
				if (field1418_A.Running)
				{
					if (field1419_A.Virtual_B(field1418_A))
					{
						IntroSeen = true;
					}
					type131_A = (IntroSeen ? field1419_A.Virtual_A(field1418_A, this) : Method1158_a());
				}
				break;
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Primer] " + field1419_A.GetType().Name + " failed: " + ex.Message);
			type131_A = null;
		}
		field1426_A = type131_A;
		if (type131_A == null)
		{
			Rect2? target = (DragFrom = null);
			Target = target;
			Method1160_B();
		}
		else
		{
			Method1159_A(type131_A);
			Target = type131_A.field1437_A?.Invoke();
			DragFrom = type131_A.field1438_a?.Invoke();
			field1427_A = Engine.GetProcessFrames();
		}
	}

	private Type131_A Method1157_A()
	{
		string field1443_A = field1417_A.RequiredTool;
		(string title, string why) tuple = field1419_A.Virtual_a(field1418_A);
		string item = tuple.title;
		string item2 = tuple.why;
		string text = Type1082_a.Method10207_C(field1443_A)?.Name;
		string text2 = ((text != null) ? Type870_c.Method6855_b(text) : Type870_c.Method6861_a("primer", "alat"));
		IntroSeen = true;
		Type131_A type131_A = new Type131_A();
		type131_A.field1433_A = item;
		type131_A.field1434_a = Type870_c.Method6859_A("{0} {1} {2} di roda alat (yang berkedip).", item2, Method1151_A(Type870_c.Method6855_b("Klik")), Method1151_A(text2));
		type131_A.field1437_A = () => Method1154_A(field1420_A.Tools?.Method1001_A(field1443_A));
		type131_A.field1439_b = Type870_c.Method6855_b("Klik");
		return type131_A;
	}

	private Type131_A Method1158_a()
	{
		var (field1433_A, field1434_a) = field1419_A.Virtual_a(field1418_A);
		return new Type131_A
		{
			field1433_A = field1433_A,
			field1434_a = field1434_a,
			field1435_B = field1419_A.WhyButton,
			field1436_A = delegate
			{
				IntroSeen = true;
			}
		};
	}

	private void Method1159_A(Type131_A P_0)
	{
		HudSlot hudSlot = ((field1417_A.State == BenchScene.Phase.Playing) ? field1419_A.Virtual_b(field1418_A) : HudSlot.Top);
		string text = $"{P_0.field1433_A}|{P_0.field1434_a}|{P_0.field1435_B}|{hudSlot}";
		if (text == field1424_B && !CardGone)
		{
			field1422_A.Visible = true;
			return;
		}
		field1424_B = text;
		if (!CardGone)
		{
			field1422_A.QueueFree();
		}
		field1425_A = hudSlot == HudSlot.Top;
		field1422_A = new Type289_w(Type870_c.Method6855_b("PANDUAN"), P_0.field1433_A, Type1076_Y.Method10137_a(P_0.field1434_a), P_0.field1435_B, field1425_A ? 760f : 304f);
		Action field1444_A = P_0.field1436_A;
		if (field1444_A != null)
		{
			field1422_A.A(delegate
			{
				field1444_A();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field1422_A.B(Method1161_b);
		field1420_A.Method896_A(hudSlot, field1422_A);
	}

	private void Method1160_B()
	{
		if (!CardGone)
		{
			field1422_A.QueueFree();
		}
		field1422_A = null;
		field1424_B = null;
	}

	public void Method1161_b()
	{
		Type841_x.State?.Method6805_A(field1421_a);
		Method1162_C();
	}

	public void Method1162_C()
	{
		if (!field1428_a)
		{
			field1428_a = true;
			Rect2? target = (DragFrom = null);
			Target = target;
			if (!CardGone)
			{
				field1420_A.Method897_A(field1422_A);
			}
			field1422_A = null;
			if (field1423_A != null && GodotObject.IsInstanceValid(field1423_A))
			{
				field1423_A.QueueFree();
			}
			field1423_A = null;
		}
	}

	[CompilerGenerated]
	private void Method1163_c()
	{
		IntroSeen = true;
	}
}
