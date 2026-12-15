using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_G;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using Recovered_g;
using ServisJaya;

namespace Recovered_F;

public sealed class Type277_S : Type294_X
{
	public enum Step
	{
		Intro,
		TakeDriver,
		OpenCover,
		Look,
		TakeMeter,
		Measure,
		Conclude,
		TakeTool,
		Fix,
		Test,
		Close,
		Finish,
		Act,
		Done
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type280_B
	{
		public Vector2 field2217_A;
	}

	public const string field2174_A = "free_tour_done";

	public static bool field2175_A;

	public const float field2176_A = 0.08f;

	private readonly BenchScene field2177_A;

	private readonly Type262_V field2178_A;

	private readonly Type1103_I field2179_A;

	private Type289_w field2180_A;

	private Type295_x field2181_A;

	private bool field2182_a;

	private bool field2183_B;

	private bool field2184_b;

	private string field2185_a;

	private float field2186_a;

	private Func<Rect2?> field2187_A;

	private Func<Rect2?> field2188_a;

	private Func<Vector2?> field2189_A;

	private string field2190_B;

	[CompilerGenerated]
	private Step field2191_A;

	[CompilerGenerated]
	private Type1102_h field2192_A;

	[CompilerGenerated]
	private Rect2? field2193_A;

	[CompilerGenerated]
	private Rect2? field2194_a;

	[CompilerGenerated]
	private string field2195_b;

	[CompilerGenerated]
	private Vector2? field2196_A;

	private ulong field2197_A;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field2175_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	public static bool Pending
	{
		get
		{
			if (Enabled && Type841_x.State != null)
			{
				return !Type841_x.State.Method6804_B("free_tour_done");
			}
			return false;
		}
	}

	public Step At
	{
		[CompilerGenerated]
		get
		{
			return field2191_A;
		}
		[CompilerGenerated]
		private set
		{
			field2191_A = value;
		}
	}

	public Type1102_h Point
	{
		[CompilerGenerated]
		get
		{
			return field2192_A;
		}
		[CompilerGenerated]
		private set
		{
			field2192_A = value;
		}
	}

	public Rect2? Target
	{
		[CompilerGenerated]
		get
		{
			return field2193_A;
		}
		[CompilerGenerated]
		private set
		{
			field2193_A = value;
		}
	}

	public Rect2? DragFrom
	{
		[CompilerGenerated]
		get
		{
			return field2194_a;
		}
		[CompilerGenerated]
		private set
		{
			field2194_a = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field2195_b;
		}
		[CompilerGenerated]
		private set
		{
			field2195_b = value;
		}
	}

	public Vector2? Side
	{
		[CompilerGenerated]
		get
		{
			return field2196_A;
		}
		[CompilerGenerated]
		private set
		{
			field2196_A = value;
		}
	}

	public float CardBottom
	{
		get
		{
			if (CardGone || !field2180_A.IsVisibleInTree())
			{
				return 0f;
			}
			Transform2D globalTransformWithCanvas = field2180_A.GetGlobalTransformWithCanvas();
			return globalTransformWithCanvas.Origin.Y + field2180_A.Size.Y * globalTransformWithCanvas.Y.Length();
		}
	}

	private Type863_A Prop263_T => field2177_A.Ticket;

	private Type1105_J Prop264_F => field2177_A.Ticket.Free;

	private BenchHud Hud => field2177_A.Hud;

	private Type1101_H Cause => Type1106_j.Method10748_a(Prop263_T);

	private int Repairs => Prop264_F.Replaced.Count + Prop264_F.PadsDone.Count + (Prop264_F.Cleaned ? 1 : 0);

	public string FixTool
	{
		get
		{
			string text = Cause?.Target;
			if (!(text == "Pad"))
			{
				if (text == "Dust")
				{
					return "kuas";
				}
				return "pinset";
			}
			return "solder";
		}
	}

	private string AnswerName
	{
		get
		{
			Type1101_H cause = Cause;
			if (cause == null)
			{
				return "";
			}
			return cause.Target switch
			{
				"Pad" => Type870_c.Method6855_b("solderan yang kusam"), 
				"Dust" => Type870_c.Method6855_b("papan yang kotor"), 
				"IC" => Type1106_j.Method10742_A(cause.Target, cause.Index), 
				_ => Type870_c.Method6855_b(Type1106_j.Method10743_B(cause.Target)).ToLowerInvariant() + " " + Type1106_j.Method10742_A(cause.Target, cause.Index), 
			};
		}
	}

	private string AnswerLabel
	{
		get
		{
			Type1101_H cause = Cause;
			bool flag = cause != null;
			if (flag)
			{
				string target = cause.Target;
				bool flag2 = ((target == "Pad" || target == "Dust") ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				return "";
			}
			return Type1106_j.Method10742_A(cause.Target, cause.Index);
		}
	}

	private bool CardGone
	{
		get
		{
			if (field2180_A != null && GodotObject.IsInstanceValid(field2180_A))
			{
				return field2180_A.IsQueuedForDeletion();
			}
			return true;
		}
	}

	public bool Live
	{
		get
		{
			if (At != Step.Done)
			{
				return Engine.GetProcessFrames() - field2197_A <= 2;
			}
			return false;
		}
	}

	public static bool Method2055_A(Type863_A P_0)
	{
		if (Pending)
		{
			return !Type1106_j.Method10750_B(P_0);
		}
		return false;
	}

	internal Type277_S(BenchScene P_0, Type262_V P_1, Type1103_I P_2)
	{
		field2177_A = P_0;
		field2178_A = P_1;
		field2179_A = P_2;
		field2182_a = Prop264_F.CoverOff || Type1106_j.Method10752_C(Prop263_T);
		field2183_B = Prop264_F.Readings.Any((float num) => num > -0.5f || num < -1.5f);
		field2181_A = new Type295_x(this);
		P_0.Hud.AddChild(field2181_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private Node3D Method2078_A(string P_0, int P_1)
	{
		IReadOnlyList<Node3D> readOnlyList = field2177_A.Dresser.Method1855_B(P_0);
		if (P_1 < 0 || P_1 >= readOnlyList.Count)
		{
			return null;
		}
		Node3D node3D;
		if (!readOnlyList[P_1].Visible)
		{
			node3D = field2177_A.Dresser.Method1854_a(string.Concat(readOnlyList[P_1].Name, "_Bad"));
			if (node3D == null)
			{
				return readOnlyList[P_1];
			}
		}
		else
		{
			node3D = readOnlyList[P_1];
		}
		return node3D;
	}

	private Vector3 Method2079_A()
	{
		Type1101_H cause = Cause;
		if (cause == null)
		{
			return field2177_A.GlobalPosition;
		}
		if (cause.Target == "Pad")
		{
			int num = cause.Pads.FirstOrDefault((int P_0) => !Prop264_F.PadsDone.Contains(P_0), (cause.Pads.Length != 0) ? cause.Pads[0] : 0);
			return field2177_A.Ctx.Method643_A(Method2078_A("Pad", num));
		}
		if (cause.Target == "Dust")
		{
			IReadOnlyList<Node3D> readOnlyList = field2177_A.Dresser.Method1855_B("Screw");
			if (readOnlyList.Count == 0)
			{
				return field2177_A.GlobalPosition;
			}
			Vector3 zero = Vector3.Zero;
			foreach (Node3D item in readOnlyList)
			{
				zero += Method2080_A(item);
			}
			return zero / readOnlyList.Count;
		}
		return field2177_A.Ctx.Method643_A(Method2078_A(cause.Target, cause.Index));
	}

	private Vector3 Method2080_A(Node3D P_0)
	{
		Transform3D transform3D = field2177_A.Dresser.Method1876_a(P_0);
		if (!(P_0.GetParent() is Node3D node3D))
		{
			return transform3D.Origin;
		}
		return node3D.GlobalTransform * transform3D.Origin;
	}

	private static bool Method2081_A(Type1102_h P_0, float P_1)
	{
		if (!(P_1 < -1.5f))
		{
			return Mathf.Abs(P_1 / P_0.Nominal - 1f) > 0.08f;
		}
		return true;
	}

	private bool Method2082_a()
	{
		Type1102_h[] points = field2179_A.Points;
		foreach (Type1102_h type1102_h in points)
		{
			float num = ((type1102_h.Index < Prop264_F.Readings.Count) ? Prop264_F.Readings[type1102_h.Index] : (-1f));
			Point = type1102_h;
			if (num > -1.5f && num < -0.5f)
			{
				return false;
			}
			if (Method2081_A(type1102_h, num))
			{
				return true;
			}
		}
		Point = null;
		return true;
	}

	private Step Method2083_B()
	{
		if (!field2182_a && (Prop264_F.CoverOff || Type1106_j.Method10752_C(Prop263_T)))
		{
			field2182_a = true;
		}
		if (!field2183_B && Prop264_F.CoverOff && (field2177_A.CurrentTool == "multimeter" || Prop264_F.Readings.Any((float P_0) => P_0 > -0.5f || P_0 < -1.5f)))
		{
			field2183_B = true;
		}
		if (!field2182_a)
		{
			return Step.Intro;
		}
		bool flag = Type1106_j.Method10751_b(Prop263_T);
		if (flag && Prop264_F.LastTest == 2)
		{
			if (!Prop264_F.CoverOff)
			{
				return Step.Finish;
			}
			return Step.Close;
		}
		if (flag || (Repairs > 0 && Prop264_F.LastTest == 0))
		{
			return Step.Test;
		}
		if (!Prop264_F.CoverOff)
		{
			if (!(field2177_A.CurrentTool == "obeng"))
			{
				return Step.TakeDriver;
			}
			return Step.OpenCover;
		}
		if (Repairs == 0)
		{
			if (!field2183_B)
			{
				return Step.Look;
			}
			if (!field2184_b)
			{
				if (Method2082_a())
				{
					return Step.Conclude;
				}
				if (!(field2177_A.CurrentTool == "multimeter"))
				{
					return Step.TakeMeter;
				}
				return Step.Measure;
			}
		}
		if (!(field2177_A.CurrentTool == FixTool))
		{
			return Step.TakeTool;
		}
		return Step.Fix;
	}

	internal void Method2084_b()
	{
		field2185_a = null;
	}

	internal void Method2085_C()
	{
		Method2086_c();
	}

	private void Method2086_c()
	{
		if (field2180_A != null && GodotObject.IsInstanceValid(field2180_A))
		{
			field2180_A.QueueFree();
		}
		field2180_A = null;
		field2185_a = null;
		field2187_A = (field2188_a = null);
		field2189_A = null;
		field2190_B = null;
		Rect2? target = (DragFrom = null);
		Target = target;
		Side = null;
		Label = null;
		if (field2177_A.Hud != null && GodotObject.IsInstanceValid(field2177_A.Hud) && field2177_A.State == BenchScene.Phase.Free)
		{
			Hud.Tools.Method1006_b(null);
		}
	}

	internal void Method2087_D()
	{
		if (At != Step.Done)
		{
			Method2086_c();
			At = Step.Done;
			if (field2181_A != null && GodotObject.IsInstanceValid(field2181_A))
			{
				field2181_A.QueueFree();
			}
			field2181_A = null;
			Type841_x.State?.Method6805_A("free_tour_done");
		}
	}

	private void Method2090_d()
	{
		Target = field2187_A?.Invoke();
		DragFrom = field2188_a?.Invoke();
		Side = field2189_A?.Invoke();
		field2197_A = Engine.GetProcessFrames();
	}

	internal void Method2091_A(float P_0)
	{
		if (At == Step.Done)
		{
			return;
		}
		Step step = Method2083_B();
		bool flag = ((step == Step.OpenCover || step == Step.Fix) ? true : false);
		bool flag2 = flag && field2178_A.Armed;
		flag = (uint)(step - 7) <= 1u;
		bool flag3 = flag && Repairs > 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 5);
		defaultInterpolatedStringHandler.AppendFormatted(step);
		defaultInterpolatedStringHandler.AppendLiteral(":");
		flag = (uint)(step - 5) <= 1u;
		defaultInterpolatedStringHandler.AppendFormatted((!flag) ? "" : Point?.Name);
		defaultInterpolatedStringHandler.AppendLiteral(":");
		defaultInterpolatedStringHandler.AppendFormatted(flag2);
		defaultInterpolatedStringHandler.AppendLiteral(":");
		defaultInterpolatedStringHandler.AppendFormatted(flag3);
		defaultInterpolatedStringHandler.AppendLiteral(":");
		defaultInterpolatedStringHandler.AppendFormatted(step == Step.Close && field2177_A.CurrentTool == "obeng");
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (text != field2185_a || CardGone)
		{
			At = step;
			Method2103_A(step, flag2, flag3);
			field2185_a = text;
		}
		Method2090_d();
		field2186_a -= P_0;
		flag = field2186_a <= 0f;
		if (flag)
		{
			bool flag4 = ((step == Step.Test || step == Step.Finish) ? true : false);
			flag = flag4;
		}
		if (flag)
		{
			field2186_a = 1.5f;
			Button button = Method2099_B((step == Step.Test) ? "FreeTest" : "FreeFinish");
			if (button != null)
			{
				Type1419_p.Method14089_A(button, 1.08f, 0.3f);
			}
		}
	}

	internal void Method2092_A(float P_0, MiniGame P_1)
	{
		if (At == Step.Done || P_1 == null || !P_1.Running)
		{
			if (At != Step.Done)
			{
				field2187_A = (field2188_a = null);
				field2189_A = null;
				Method2090_d();
			}
			return;
		}
		string name = P_1.GetType().Name;
		string text = ((P_1 is ScrewsGame screwsGame) ? (Method2094_A(screwsGame) + ":" + (screwsGame.ActiveIndex >= 0)) : ((!(P_1 is InstallGame installGame)) ? "" : (installGame.StageName + ":" + ((Type841_x.State?.Method6802_A(installGame.Step.Part) ?? 0) > 0 || Hud.Drawer.Dragging != null))));
		string text2 = "act:" + name + ":" + text;
		if (text2 != field2185_a || CardGone)
		{
			At = Step.Act;
			Method2104_A(P_1);
			field2185_a = text2;
		}
		Method2090_d();
	}

	private Vector2? Method2093_A(ScrewsGame P_0, int P_1)
	{
		Type280_B type280_B = default(Type280_B);
		type280_B.field2217_A = field2177_A.Method1423_a(P_0.Method4102_A(P_1));
		Vector2 vector = ((type280_B.field2217_A.X < field2177_A.Method1423_a(field2177_A.Ctx.Method630_B("device")).X) ? Vector2.Right : Vector2.Left);
		if (P_0.Closing)
		{
			Rect2? gaugeRect = P_0.GaugeRect;
			if (gaugeRect.HasValue)
			{
				Rect2 valueOrDefault = gaugeRect.GetValueOrDefault();
				if (Method2107_A(vector, ref type280_B).Intersects(valueOrDefault) && !Method2107_A(-vector, ref type280_B).Intersects(valueOrDefault))
				{
					return -vector;
				}
			}
		}
		return vector;
	}

	private static int Method2094_A(ScrewsGame P_0)
	{
		if (P_0.ActiveIndex >= 0)
		{
			return P_0.ActiveIndex;
		}
		for (int i = 0; i < P_0.Count; i++)
		{
			if (!P_0.Method4103_a(i))
			{
				return i;
			}
		}
		return -1;
	}

	private static string Method2095_A(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	private static Rect2? Method2096_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	private Rect2? Method2097_A(Vector3 P_0, float P_1 = 30f)
	{
		return new Rect2(field2177_A.Method1423_a(P_0) - new Vector2(P_1, P_1), new Vector2(P_1 * 2f, P_1 * 2f));
	}

	private Func<Rect2?> Method2098_a(string P_0)
	{
		return delegate
		{
			Rect2? rect = Method2096_A(Hud.Tools.Method1002_A(Hud.Tools.Method1003_a(P_0)));
			if (!rect.HasValue)
			{
				return (Rect2?)null;
			}
			float num = Mathf.Min(rect.Value.Size.X, rect.Value.Size.Y);
			return new Rect2(rect.Value.Position.X + (rect.Value.Size.X - num) * 0.5f, rect.Value.Position.Y, num, num);
		};
	}

	private Button Method2099_B(string P_0)
	{
		foreach (Button item in Hud.Method10164_A<Button>())
		{
			if (item.Name == (StringName)P_0 && item.IsVisibleInTree())
			{
				return item;
			}
		}
		return null;
	}

	private void Method2100_A(Func<Rect2?> P_0, string P_1, Func<Rect2?> P_2 = null, Func<Vector2?> P_3 = null)
	{
		field2187_A = P_0;
		field2188_a = P_2;
		field2189_A = P_3;
		Label = ((P_1 == null) ? null : Type1076_Y.Method10137_a(P_1));
	}

	private void Method2101_A(Step P_0, string P_1, string P_2, string P_3 = null, Action P_4 = null)
	{
		string text = $"{P_0}|{P_1}|{P_2}|{P_3}";
		if (text == field2190_B && !CardGone)
		{
			return;
		}
		field2190_B = text;
		if (field2180_A != null && GodotObject.IsInstanceValid(field2180_A))
		{
			field2180_A.QueueFree();
		}
		int num = Math.Min((int)P_0, 11) + 1;
		field2180_A = new Type289_w(Type870_c.Method6859_A("PANDUAN {0}/{1}", num, 12), P_1, Type1076_Y.Method10137_a(P_2), P_3);
		if (P_4 != null)
		{
			field2180_A.A(delegate
			{
				P_4();
				Type841_x.Audio?.Method561_A("ui_click", -6f);
			});
		}
		field2180_A.B(Method2087_D);
		Hud.Method896_A(HudSlot.Top, field2180_A);
	}

	private string Method2102_b(string P_0)
	{
		return Type870_c.Method6855_b(Type1082_a.Method10207_C(P_0)?.Name ?? P_0);
	}

	private void Method2103_A(Step P_0, bool P_1, bool P_2)
	{
		field2187_A = (field2188_a = null);
		field2189_A = null;
		Label = null;
		Hud.Tools.Method1006_b(null);
		IReadOnlyList<Node3D> readOnlyList = field2177_A.Dresser.Method1855_B("CoverScrew");
		switch (P_0)
		{
		case Step.Intro:
			Method2101_A(P_0, Type870_c.Method6855_b("Bongkar Bebas"), Type870_c.Method6855_b("Servis ini tanpa daftar langkah: kamu sendiri yang membuka radionya, mencari kerusakannya, dan memperbaikinya. Kali ini saja, ikuti lingkaran dan panahnya."), Type870_c.Method6855_b("Mulai"), delegate
			{
				field2182_a = true;
			});
			Method2100_A(() => Method2096_A(field2180_A?.NextButton), Type870_c.Method6855_b("Klik Mulai"));
			break;
		case Step.TakeDriver:
			Method2101_A(P_0, Type870_c.Method6855_b("Buka dulu radionya"), Type870_c.Method6859_A("Radionya masih tertutup. Ambil {0}.", Method2095_A(Type870_c.Method6855_b("Obeng"))));
			Hud.Tools.Method1006_b("obeng");
			Method2100_A(Method2098_a("obeng"), Type870_c.Method6855_b("Klik"));
			break;
		case Step.OpenCover:
		{
			Method2101_A(P_0, Type870_c.Method6855_b("Lepas cover belakang"), Type870_c.Method6859_A("Cover dipegang empat sekrup di sudutnya. Klik salah satu {0}.", Method2095_A(Type870_c.Method6855_b("sekrup cover"))));
			Node3D field2221_A = readOnlyList.FirstOrDefault((Node3D node3D) => node3D.Visible);
			if (field2221_A != null)
			{
				Method2100_A(() => Method2097_A(field2177_A.Ctx.Method643_A(field2221_A)), P_1 ? Type870_c.Method6855_b("Klik sekali lagi") : Type870_c.Method6855_b("Klik sekrup ini"));
			}
			break;
		}
		case Step.Look:
			Method2101_A(P_0, Type870_c.Method6855_b("Lihat dulu papannya"), Type870_c.Method6859_A("Kerusakan sering kelihatan: elko {0}, sekring {1}, solderan {2}, resistor {3}, papan {4}. Kalau tidak ada yang tampak, tegangannya yang bicara.", Method2095_A(Type870_c.Method6861_a("papan", "kembung")), Method2095_A(Type870_c.Method6861_a("papan", "putus")), Method2095_A(Type870_c.Method6861_a("papan", "kusam")), Method2095_A(Type870_c.Method6861_a("papan", "gosong")), Method2095_A(Type870_c.Method6861_a("papan", "berdebu"))), Type870_c.Method6855_b("Lanjut"), delegate
			{
				field2183_B = true;
			});
			Method2100_A(() => Method2096_A(field2180_A?.NextButton), Type870_c.Method6855_b("Klik Lanjut"));
			break;
		case Step.TakeMeter:
			Method2101_A(P_0, Type870_c.Method6855_b("Ukur tegangannya"), Type870_c.Method6859_A("Ambil {0}. Kartu {1} di kiri memuat tegangan normal tiap titik uji.", Method2095_A(Type870_c.Method6855_b("Multimeter")), Method2095_A(Type870_c.Method6855_b("Skema"))));
			Hud.Tools.Method1006_b("multimeter");
			Method2100_A(Method2098_a("multimeter"), Type870_c.Method6855_b("Klik"));
			break;
		case Step.Measure:
		{
			Type1102_h point2 = Point;
			int num = Array.IndexOf(field2179_A.Points, point2);
			string text5;
			if (num <= 0)
			{
				Type1102_h type1102_h = field2179_A.Points[Math.Min(Math.Max(0, field2179_A.SupplyRows - 1), field2179_A.Points.Length - 1)];
				text5 = Type870_c.Method6859_A("Arus masuk dari baterai di {0}, lalu lewat regulator ke {1}. Dari {2} itulah titik-titik lainnya mendapat catu. Ukur dari atas: klik {0} di papan.", Method2095_A(point2.Name), Method2095_A(type1102_h.Name), type1102_h.Name);
			}
			else
			{
				Type1102_h type1102_h2 = field2179_A.Points[num - 1];
				text5 = Type870_c.Method6859_A("{0} terukur {1} dari {2}: normal. Baris berikutnya: klik {3}.", type1102_h2.Name, Method2105_A(type1102_h2), ProbeGame.Method3324_a(type1102_h2.Nominal), Method2095_A(point2.Name));
			}
			Method2101_A(P_0, Type870_c.Method6855_b("Ikuti arusnya"), text5);
			IReadOnlyList<Node3D> readOnlyList2 = field2177_A.Dresser.Method1855_B("TP");
			if (point2.Index < readOnlyList2.Count)
			{
				Node3D field2223_A = readOnlyList2[point2.Index];
				Method2100_A(() => Method2097_A(field2177_A.Ctx.Method643_A(field2223_A), 24f), Type870_c.Method6859_A("Klik {0}", point2.Name));
			}
			break;
		}
		case Step.Conclude:
		{
			Type1101_H cause = Cause;
			string text;
			string text2;
			if (Point == null)
			{
				text = Type870_c.Method6855_b("Semua tegangan normal");
				text2 = Type870_c.Method6855_b("Jadi penyebabnya bukan di catu daya, tetapi sesuatu yang kelihatan di papan.");
			}
			else
			{
				Type1102_h point = Point;
				Match match = Regex.Match(point.Label, "\\(([^)]+)\\)");
				string text3 = (match.Success ? match.Groups[1].Value : point.Label);
				string text4 = (match.Success ? text3 : Type870_c.Method6855_b(point.Label));
				bool flag = Array.IndexOf(field2179_A.Points, point) < field2179_A.SupplyRows;
				text = Type870_c.Method6859_A("{0} menyimpang", point.Name);
				text2 = Type870_c.Method6859_A("{0} seharusnya {1}, terukur {2}: inilah titik pertama yang menyimpang. Barisnya di Skema menyebut {3}.", point.Name, ProbeGame.Method3324_a(point.Nominal), Method2105_A(point), Method2095_A(text4)) + (flag ? Type870_c.Method6855_b(" Titik-titik sesudahnya ikut mati karena tidak dapat catu, bukan karena rusak.") : "");
				bool flag2 = cause != null;
				if (flag2)
				{
					string target = cause.Target;
					bool flag3 = ((target == "Q" || target == "IC") ? true : false);
					flag2 = flag3;
				}
				if (flag2 && Regex.IsMatch(text3, "\\bC\\d"))
				{
					text2 += Type870_c.Method6855_b(" Elko yang rusak pasti kelihatan kembung, dan di sini elkonya utuh.");
				}
			}
			text2 += Type870_c.Method6859_A(" Yang rusak: {0} (dilingkari).", Method2095_A(AnswerName));
			Method2101_A(P_0, text, text2, Type870_c.Method6855_b("Lanjut"), delegate
			{
				field2184_b = true;
			});
			Method2100_A(() => Method2097_A(Method2079_A(), 34f), (AnswerLabel.Length > 0) ? AnswerLabel : Type870_c.Method6855_b("Di sini"));
			break;
		}
		case Step.TakeTool:
			Method2101_A(P_0, P_2 ? Type870_c.Method6855_b("Masih rusak") : Type870_c.Method6855_b("Perbaiki"), (P_2 ? Type870_c.Method6859_A("Bukan itu penyebabnya, dan part yang terpakai tidak kembali. Yang rusak {0}. ", Method2095_A(AnswerName)) : "") + Type870_c.Method6859_A("Ambil {0}.", Method2095_A(Method2102_b(FixTool))));
			Hud.Tools.Method1006_b(FixTool);
			Method2100_A(Method2098_a(FixTool), Type870_c.Method6855_b("Klik"));
			break;
		case Step.Fix:
		{
			Type1101_H cause2 = Cause;
			string text6;
			string text7;
			string text8;
			if (cause2?.Target == "Pad")
			{
				text6 = Type870_c.Method6855_b("Solder ulang");
				text7 = Type870_c.Method6859_A("Klik {0} (dilingkari).", Method2095_A(Type870_c.Method6855_b("solderan yang kusam")));
				text8 = Type870_c.Method6855_b("Klik solderan ini");
			}
			else if (cause2?.Target == "Dust")
			{
				text6 = Type870_c.Method6855_b("Bersihkan papan");
				text7 = Type870_c.Method6859_A("Klik {0} untuk mulai menyapu.", Method2095_A(Type870_c.Method6855_b("papannya")));
				text8 = Type870_c.Method6855_b("Klik papan");
			}
			else
			{
				text6 = Type870_c.Method6859_A("Ganti {0}", AnswerLabel);
				text7 = (P_1 ? Type870_c.Method6859_A("Mencabut part tidak bisa dibatalkan, jadi klik pertama hanya bertanya. Klik {0} {1}.", Method2095_A(AnswerLabel), Method2095_A(Type870_c.Method6855_b("sekali lagi"))) : Type870_c.Method6859_A("Klik {0} (dilingkari) dengan pinset.", Method2095_A(AnswerLabel)));
				text8 = (P_1 ? Type870_c.Method6855_b("Klik sekali lagi") : Type870_c.Method6859_A("Klik {0}", AnswerLabel));
			}
			if (P_2)
			{
				text7 = Type870_c.Method6855_b("Masih rusak: bukan itu penyebabnya. ") + text7;
			}
			Method2101_A(P_0, text6, text7);
			Method2100_A(() => Method2097_A(Method2079_A()), text8);
			break;
		}
		case Step.Test:
			Method2101_A(P_0, Prop264_F.CoverOff ? Type870_c.Method6855_b("Tes dulu sebelum ditutup") : Type870_c.Method6855_b("Tes dulu"), Type870_c.Method6859_A("Tekan {0}: radionya dinyalakan apa adanya.", Method2095_A(Type870_c.Method6855_b("Tes Nyala"))));
			Method2100_A(() => Method2096_A(Method2099_B("FreeTest")), Type870_c.Method6855_b("Klik Tes Nyala"));
			break;
		case Step.Close:
			if (field2177_A.CurrentTool != "obeng")
			{
				Method2101_A(P_0, Type870_c.Method6855_b("Sudah nyala: tutup lagi"), Type870_c.Method6859_A("Ambil {0}.", Method2095_A(Type870_c.Method6855_b("Obeng"))));
				Hud.Tools.Method1006_b("obeng");
				Method2100_A(Method2098_a("obeng"), Type870_c.Method6855_b("Klik"));
				break;
			}
			Method2101_A(P_0, Type870_c.Method6855_b("Sudah nyala: tutup lagi"), Type870_c.Method6859_A("Klik {0} di sudut radio, lalu klik sekali lagi untuk memasang covernya.", Method2095_A(Type870_c.Method6855_b("dudukan sekrup"))));
			if (readOnlyList.Count > 0)
			{
				Node3D field2225_A = readOnlyList[0];
				Method2100_A(() => Method2097_A(Method2080_A(field2225_A) + Vector3.Down * 0.014f), Type870_c.Method6855_b("Klik dua kali"));
			}
			break;
		default:
			Method2101_A(P_0, Type870_c.Method6861_a("bebas", "Serahkan"), Type870_c.Method6859_A("Tekan {0} untuk membuat laporannya. Mulai servis berikutnya tidak ada lingkaran dan panah lagi: kamu sudah tahu alurnya.", Method2095_A(Type870_c.Method6855_b("Selesai"))));
			Method2100_A(() => Method2096_A(Method2099_B("FreeFinish")), Type870_c.Method6855_b("Klik Selesai"));
			break;
		}
	}

	private void Method2104_A(MiniGame P_0)
	{
		field2187_A = (field2188_a = null);
		field2189_A = null;
		Label = null;
		Type1087_B field2228_A = P_0.Step;
		Step step = ((field2228_A.Kind != StepKind.Screws) ? Step.Fix : (field2228_A.Closing ? Step.Close : Step.OpenCover));
		ScrewsGame field2229_A = P_0 as ScrewsGame;
		if (field2229_A == null)
		{
			InstallGame field2230_A = P_0 as InstallGame;
			if (field2230_A == null)
			{
				if (!(P_0 is SolderGame))
				{
					if (P_0 is CleanGame)
					{
						Method2101_A(step, Type870_c.Method6855_b("Bersihkan papan"), Type870_c.Method6859_A("{0} dan sapukan kuas ke seluruh papan. Noda hijau digosok bolak-balik.", Method2095_A(Type870_c.Method6855_b("Tahan"))));
					}
					else
					{
						Method2101_A(step, Type870_c.Method6855_b(field2228_A.Title), Type870_c.Method6855_b("Ikuti petunjuk di nota."));
					}
				}
				else
				{
					Method2101_A(step, Type870_c.Method6855_b("Solder ulang"), Type870_c.Method6859_A("{0} ujung solder di titik yang berkedip sampai batang panasnya di zona {1}, lalu lepas.", Method2095_A(Type870_c.Method6855_b("Tahan")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
				}
				return;
			}
			string text = Type1082_a.Method10206_b(field2228_A.Part)?.Name;
			string text2 = ((text != null) ? Type870_c.Method6855_b(text) : Type870_c.Method6855_b("part baru"));
			bool flag = (Type841_x.State?.Method6802_A(field2228_A.Part) ?? 0) > 0 || Hud.Drawer.Dragging != null;
			switch (field2230_A.StageName)
			{
			case "Remove":
				Method2101_A(step, Type870_c.Method6855_b("Cabut part yang lama"), Type870_c.Method6859_A("Klik part yang {0}.", BenchHud.Method874_A(Type870_c.Method6855_b("berkedip merah"), Type1419_p.field13947_G)));
				Method2100_A(() => Method2097_A(field2230_A.OldWorld), Type870_c.Method6855_b("Klik"));
				break;
			case "Place":
				if (flag)
				{
					Method2101_A(step, Type870_c.Method6855_b("Pasang part baru"), Type870_c.Method6859_A("{0} {1} dari Laci Part ke posisi yang berkedip di papan.", Method2095_A(Type870_c.Method6855_b("Seret")), Method2095_A(text2)));
					Method2100_A(() => Method2097_A(field2230_A.SlotWorld, 34f), Type870_c.Method6855_b("Seret ke sini"), () => Method2096_A(Hud.Drawer.Method1051_c(field2228_A.Part)));
				}
				else
				{
					Method2101_A(step, Type870_c.Method6855_b("Part-nya belum ada"), Type870_c.Method6859_A("Laci belum punya {0}. Tekan tombol kurir di kartu part itu (lebih mahal), atau {1} lalu Tunda dan pesan di Lapak POS.", Method2095_A(text2), Method2095_A(Type870_c.Method6855_b("Batal"))));
					Method2100_A(() => Method2096_A(Hud.Drawer.Method1051_c(field2228_A.Part)), Type870_c.Method6855_b("Pesan di sini"));
				}
				break;
			case "Press":
				Method2101_A(step, Type870_c.Method6855_b("Kunci part-nya"), Type870_c.Method6859_A("{0} di atas part sampai bunyi KLIK. Jangan digoyang.", Method2095_A(Type870_c.Method6855_b("Tahan"))));
				Method2100_A(() => Method2097_A(field2230_A.SlotWorld, 34f), Type870_c.Method6855_b("Tahan di sini"));
				break;
			default:
				Method2101_A(step, Type870_c.Method6855_b("Pasang part baru"), Type870_c.Method6855_b("Sebentar..."));
				break;
			}
			return;
		}
		int field2232_A = Method2094_A(field2229_A);
		Method2101_A(step, field2229_A.Closing ? Type870_c.Method6855_b("Pasang keempat sekrup") : Type870_c.Method6855_b("Lepas keempat sekrup"), field2229_A.Closing ? Type870_c.Method6859_A("{0} di lubang yang dilingkari sampai batangnya masuk zona {1}, lalu lepas.", Method2095_A(Type870_c.Method6855_b("Tahan")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)) : Type870_c.Method6859_A("{0} di sekrup yang dilingkari. Jarumnya berputar: lepas saat jarum di zona {1}.", Method2095_A(Type870_c.Method6855_b("Tahan")), BenchHud.Method874_A(Type870_c.Method6855_b("HIJAU"), Type1419_p.field13945_F)));
		if (field2232_A < 0)
		{
			return;
		}
		Method2100_A(delegate
		{
			if (field2229_A.Closing)
			{
				return Method2097_A(field2229_A.Method4102_A(field2232_A), 24f);
			}
			Rect2? result = Method2097_A(field2229_A.Method4102_A(field2232_A));
			Rect2? gaugeRect = field2229_A.GaugeRect;
			if (gaugeRect.HasValue)
			{
				Rect2 valueOrDefault = gaugeRect.GetValueOrDefault();
				if (field2229_A.ActiveIndex == field2232_A || valueOrDefault.GetCenter().DistanceTo(result.Value.GetCenter()) < valueOrDefault.Size.X * 0.5f)
				{
					return valueOrDefault;
				}
			}
			return result;
		}, (field2229_A.ActiveIndex >= 0) ? Type870_c.Method6855_b("Lepas di HIJAU") : Type870_c.Method6855_b("Tahan di sini"), null, () => Method2093_A(field2229_A, field2232_A));
	}

	private string Method2105_A(Type1102_h P_0)
	{
		float num = ((P_0.Index < Prop264_F.Readings.Count) ? Prop264_F.Readings[P_0.Index] : (-1f));
		if (!(num < -1.5f))
		{
			return Type262_V.Method1983_B(Mathf.Max(0f, num)) + " V";
		}
		return Type870_c.Method6855_b("naik-turun");
	}

	[CompilerGenerated]
	private bool Method2106_A(int P_0)
	{
		return !Prop264_F.PadsDone.Contains(P_0);
	}

	[CompilerGenerated]
	private static Rect2 Method2107_A(Vector2 P_0, ref Type280_B P_1)
	{
		float num = P_1.field2217_A.X + P_0.X * 30f;
		float num2 = P_1.field2217_A.X + P_0.X * 340f;
		return new Rect2(Mathf.Min(num, num2), P_1.field2217_A.Y - 32f, Mathf.Abs(num2 - num), 64f);
	}

	[CompilerGenerated]
	private void Method2108_E()
	{
		field2182_a = true;
	}

	[CompilerGenerated]
	private Rect2? Method2109_e()
	{
		return Method2096_A(field2180_A?.NextButton);
	}

	[CompilerGenerated]
	private void Method2110_F()
	{
		field2183_B = true;
	}

	[CompilerGenerated]
	private Rect2? Method2111_f()
	{
		return Method2096_A(field2180_A?.NextButton);
	}

	[CompilerGenerated]
	private void Method2112_G()
	{
		field2184_b = true;
	}

	[CompilerGenerated]
	private Rect2? Method2113_g()
	{
		return Method2097_A(Method2079_A(), 34f);
	}

	[CompilerGenerated]
	private Rect2? Method2114_H()
	{
		return Method2097_A(Method2079_A());
	}

	[CompilerGenerated]
	private Rect2? Method2115_h()
	{
		return Method2096_A(Method2099_B("FreeTest"));
	}

	[CompilerGenerated]
	private Rect2? Method2116_I()
	{
		return Method2096_A(Method2099_B("FreeFinish"));
	}
}
