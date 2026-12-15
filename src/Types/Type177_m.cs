using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using Recovered_B;
using Recovered_F;
using Recovered_G;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using Recovered_k;
using ServisJaya;

namespace Recovered_A;

public static class Type177_m
{

	private static bool field1742_A;

	private static Vector2 field1743_A;

	public static double field1744_A;

	private static string[] field1745_A;

	public static BenchScene Scene => Type841_x.Bench;

	public static string[] Extra
	{
		get
		{
			if (field1745_A != null)
			{
				return field1745_A;
			}
			List<string> list = new List<string>(Type1045_v.Extra);
			string environment = OS.GetEnvironment("SJ_ARGS");
			if (!string.IsNullOrWhiteSpace(environment))
			{
				list.AddRange(environment.Split(' ', StringSplitOptions.RemoveEmptyEntries));
			}
			field1745_A = list.ToArray();
			return field1745_A;
		}
	}

	public static async Task<BenchScene> Method1504_A(Type1049_W P_0, string P_1, string P_2, int P_3 = 0, float P_4 = 0.9f, int P_5 = 12345, Action<Type867_b> P_6 = null, bool P_7 = true)
	{
		Type867_b type867_b = Type867_b.Method6800_A(P_5);
		P_6?.Invoke(type867_b);
		string text = Method1528_A("difficulty");
		if (text != null && Enum.TryParse<Difficulty>(text, ignoreCase: true, out var result))
		{
			type867_b.Rintisan = true;
			type867_b.Difficulty = (int)result;
		}
		await P_0.Method9998_A(type867_b);
		if (P_7)
		{
			Type841_x.Sim.Method12169_G(false);
		}
		Type863_A type863_A = P_0.Method9999_A(P_1, P_2);
		if (type863_A == null)
		{
			throw new Exception("BenchTest.Open: could not create a ticket for " + P_1 + "/" + P_2);
		}
		return await Method1505_A(P_0, type863_A, P_3, P_4);
	}

	public static async Task<BenchScene> Method1505_A(Type1049_W P_0, Type863_A P_1, int P_2 = -1, float P_3 = 0.9f)
	{
		int num = Math.Min(P_2, P_1.Steps.Length);
		for (int i = P_1.StepIndex; i < num; i++)
		{
			if (!string.IsNullOrEmpty(P_1.Steps[i].Part))
			{
				Type841_x.Sim.Method12244_A(P_1.Steps[i].Part);
			}
			Type841_x.Sim.Method12238_B(P_1, i, P_3);
		}
		await P_0.Method9993_A(0.45);
		Method1506_A();
		await P_0.Method10000_A(P_1);
		BenchScene obj = Type841_x.Bench ?? throw new Exception("BenchTest: the bench did not open");
		obj.ScriptedPointer = obj.MouseScreen;
		P_0.Method9991_A($"bench open: {Type1077_y.Method10145_A(P_1.No)} {P_1.Device.Id}/{P_1.FaultId} step {P_1.StepIndex} ({((P_1.StepIndex < P_1.Steps.Length) ? P_1.Steps[P_1.StepIndex].Kind.ToString() : "done")})");
		return obj;
	}

	public static void Method1506_A()
	{
		Type1435_r type1435_r = Type841_x.Root?.TopLayer?.Method10162_A<Type1435_r>("Toaster");
		if (type1435_r == null)
		{
			return;
		}
		foreach (PanelContainer item in type1435_r.Method10164_A<PanelContainer>())
		{
			item.QueueFree();
		}
	}

	public static async Task Method1507_A(Type1049_W P_0, float P_1 = 0.95f)
	{
		await Method1510_A(P_0);
		if (!Type841_x.Bench.Method1441_C(P_1))
		{
			throw new Exception("BenchTest.CompleteStep: no minigame is running");
		}
		await Method1511_A(P_0, BenchScene.Phase.Result);
	}

	public static Vector2 Method1508_A(Vector3 P_0)
	{
		return Type841_x.Bench.Method1423_a(Type841_x.Bench.ToGlobal(P_0));
	}

	public static void Method1509_a()
	{
		BenchScene bench = Type841_x.Bench;
		if (bench != null && bench.RequiredTool != null && bench.CurrentTool != bench.RequiredTool)
		{
			bench.Method1425_A(bench.RequiredTool);
		}
	}

	public static async Task Method1510_A(Type1049_W P_0, double P_1 = 15.0)
	{
		await P_0.Method9994_A(delegate
		{
			BenchScene bench = Type841_x.Bench;
			if (bench == null)
			{
				return false;
			}
			BenchScene.Phase state = bench.State;
			if ((uint)(state - 2) <= 1u)
			{
				Method1509_a();
			}
			return bench.State == BenchScene.Phase.Playing && bench.Game != null && bench.Game.Running;
		}, P_1, "minigame running");
		await P_0.Method9992_A(2);
	}

	public static Task Method1511_A(Type1049_W P_0, BenchScene.Phase P_1, double P_2 = 15.0)
	{
		return P_0.Method9994_A(() => Type841_x.Bench != null && Type841_x.Bench.State == P_1, P_2, "bench phase " + P_1);
	}

	private static Vector2 Method1512_A(Type1049_W P_0, Vector2 P_1)
	{
		return P_0.Viewport.GetFinalTransform() * P_1;
	}

	public static async Task Method1513_A(Type1049_W P_0, Vector2 P_1, int P_2 = 2)
	{
		if (Type841_x.Bench != null)
		{
			Type841_x.Bench.ScriptedPointer = P_1;
		}
		Vector2 vector = Method1512_A(P_0, P_1);
		if (Type976_p.IsMobile)
		{
			if (field1742_A)
			{
				P_0.Method10012_A(field1743_A, vector);
			}
			field1743_A = vector;
		}
		else
		{
			P_0.Method10004_A(vector);
		}
		await P_0.Method9992_A(P_2);
	}

	public static async Task<bool> Method1514_A(Type1049_W P_0, Key P_1)
	{
		BenchScene bench = Type841_x.Bench;
		if (!Type976_p.IsMobile || bench?.Hud == null)
		{
			return false;
		}
		MiniGame game = bench.Game;
		if (P_1 >= Key.Key1 && P_1 <= Key.Key9)
		{
			Type1450_T type1450_T = bench.Hud.Tools.Method1002_A((int)(P_1 - 49) + 1);
			if (type1450_T == null || !type1450_T.IsVisibleInTree())
			{
				return false;
			}
			await P_0.Method10013_A(Type1049_W.Method10009_A(type1450_T, new Vector2(type1450_T.Size.X * 0.5f, type1450_T.field14080_A * 0.5f + 4f)), 3, field1742_A ? 1 : 0);
			return true;
		}
		if (P_1 == Key.Tab)
		{
			bench.Hud.Drawer.Method1056_B();
			await P_0.Method9992_A(2);
			return true;
		}
		if (game is QuizGame quizGame)
		{
			Key key = P_1;
			if (((ulong)(key - 4194309) <= 1uL) ? true : false)
			{
				return true;
			}
			if (P_1 >= Key.A && P_1 <= Key.D)
			{
				Type1446_h type1446_h = quizGame.Panel?.Method1681_a((int)(P_1 - 65));
				if (type1446_h != null && type1446_h.IsVisibleInTree())
				{
					await P_0.Method10013_A(Type1049_W.Method10009_A(type1446_h));
					await P_0.Method9992_A(2);
					return true;
				}
			}
			return false;
		}
		bool flag = game is PullTabGame;
		if (flag)
		{
			bool flag2;
			switch (P_1)
			{
			case Key.A:
			case Key.D:
			case Key.S:
			case Key.W:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			string text = P_1.ToString();
			foreach (Type226_a item in bench.Hud.Method10164_A<Type226_a>())
			{
				foreach (Type1454_t key2 in item.Keys)
				{
					if (key2.field14117_A == text && key2.IsVisibleInTree())
					{
						await P_0.Method10013_A(Type1049_W.Method10009_A(key2), 2, 1);
						return true;
					}
				}
			}
			return false;
		}
		flag = P_1 == Key.Space;
		if (flag)
		{
			bool flag2 = ((game is ProbeGame || game is ScopeGame) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			foreach (BaseButton item2 in bench.Hud.Method10164_A<BaseButton>())
			{
				if (item2.Name == (StringName)"MarkButton" && item2.IsVisibleInTree())
				{
					await P_0.Method10013_A(Type1049_W.Method10009_A(item2));
					await P_0.Method9992_A(2);
					return true;
				}
			}
			return false;
		}
		if (P_1 == Key.Space && game is PryGame)
		{
			Vector2 vector = Method1512_A(P_0, bench.ScriptedPointer ?? bench.MouseScreen);
			P_0.Method10010_A(vector);
			await P_0.Method9992_A();
			P_0.Method10011_a(vector);
			await P_0.Method9992_A();
			return true;
		}
		return false;
	}

	public static async Task Method1515_a(Type1049_W P_0, Vector2 P_1, int P_2 = 12)
	{
		Vector2 vector = Type841_x.Bench?.ScriptedPointer ?? P_1;
		for (int i = 1; i <= P_2; i++)
		{
			await Method1513_A(P_0, vector.Lerp(P_1, Type1078_Z.Method10155_B((float)i / (float)P_2)), 1);
		}
	}

	public static async Task Method1516_B(Type1049_W P_0, Vector2 P_1, int P_2 = 2)
	{
		await Method1513_A(P_0, P_1);
		if (Type976_p.IsMobile)
		{
			P_0.Method10010_A(Method1512_A(P_0, P_1));
			field1742_A = true;
			field1743_A = Method1512_A(P_0, P_1);
		}
		else
		{
			P_0.Method10005_A(Method1512_A(P_0, P_1), MouseButton.Left);
		}
		await P_0.Method9992_A(P_2);
	}

	public static async Task Method1517_b(Type1049_W P_0, Vector2 P_1, int P_2 = 2)
	{
		if (Type976_p.IsMobile)
		{
			P_0.Method10011_a(Method1512_A(P_0, P_1));
			field1742_A = false;
		}
		else
		{
			P_0.Method10006_a(Method1512_A(P_0, P_1), MouseButton.Left);
		}
		await P_0.Method9992_A(P_2);
	}

	public static async Task Method1518_a(Type1049_W P_0, Vector2 P_1)
	{
		await Method1516_B(P_0, P_1, 3);
		await Method1517_b(P_0, P_1, 3);
	}

	public static async Task Method1519_A(Type1049_W P_0, Vector2 P_1, double P_2)
	{
		await Method1516_B(P_0, P_1);
		await P_0.Method9993_A(P_2);
		await Method1517_b(P_0, P_1);
	}

	public static async Task Method1520_B(Type1049_W P_0, Vector2 P_1)
	{
		if (Type976_p.IsMobile)
		{
			await Method1518_a(P_0, P_1);
			await P_0.Method9993_A(0.25);
			if (!(await Method1514_A(P_0, Key.Space)))
			{
				throw new Exception("BenchTest.RightClick: no 'Tandai Rusak' button on screen");
			}
		}
		else
		{
			await Method1513_A(P_0, P_1);
			P_0.Method10005_A(Method1512_A(P_0, P_1), MouseButton.Right);
			await P_0.Method9992_A(3);
			P_0.Method10006_a(Method1512_A(P_0, P_1), MouseButton.Right);
			await P_0.Method9992_A(3);
		}
	}

	public static async Task Method1521_A(Type1049_W P_0, Vector2 P_1, Vector2 P_2, int P_3 = 14, bool P_4 = true)
	{
		await Method1516_B(P_0, P_1, 3);
		await Method1515_a(P_0, P_2, P_3);
		if (P_4)
		{
			await Method1517_b(P_0, P_2, 3);
		}
	}

	public static double Method1522_B()
	{
		return field1744_A;
	}

	public static async Task Method1523_A(Type1049_W P_0, Vector2[] P_1, float P_2, double P_3 = 0.3, bool P_4 = true, bool P_5 = false)
	{
		if (P_1 == null || P_1.Length < 2)
		{
			throw new Exception("BenchTest.Flick: a path of two points at least");
		}
		await Method1516_B(P_0, P_1[0]);
		int i;
		if (P_5)
		{
			await P_0.Method9993_A(P_3);
			ulong ticksUsec = Time.GetTicksUsec();
			for (i = 0; i < 600; i++)
			{
				float num = Mathf.Clamp((float)((double)(Time.GetTicksUsec() - ticksUsec) / 1000000.0 / Math.Max(0.001, P_2)), 0f, 1f);
				await Method1513_A(P_0, P_1[0].Lerp(P_1[^1], num), 1);
				if (num >= 1f)
				{
					break;
				}
			}
			await P_0.Method9992_A();
			if (P_4)
			{
				await Method1517_b(P_0, P_1[^1]);
			}
			return;
		}
		i = 0;
		for (int num2 = Math.Max(2, (int)Math.Ceiling(P_3 * 60.0)); i < num2; i++)
		{
			field1744_A += 1.0 / 60.0;
			await P_0.Method9992_A();
		}
		double num3 = P_2 / (float)(P_1.Length - 1);
		for (int num2 = 1; num2 < P_1.Length; num2++)
		{
			field1744_A += num3;
			await Method1513_A(P_0, P_1[num2], 1);
		}
		field1744_A += 1.0 / 60.0;
		await P_0.Method9992_A();
		if (P_4)
		{
			await Method1517_b(P_0, P_1[^1]);
		}
	}

	public static Vector2 Method1524_A(string P_0)
	{
		BenchScene bench = Type841_x.Bench;
		Node3D node3D = bench?.Ctx.Method641_b(P_0);
		if (node3D == null)
		{
			throw new Exception("BenchTest.ScreenOf: no part named " + P_0);
		}
		return bench.Method1423_a((node3D is MeshInstance3D) ? bench.Ctx.Method643_A(node3D) : node3D.GlobalPosition);
	}

	public static Vector2 Method1525_a(Vector3 P_0)
	{
		return Type841_x.Bench.Method1423_a(P_0);
	}

	public static Vector2 Method1526_a(string P_0)
	{
		return (Type841_x.Bench?.Hud.Drawer.Method1051_c(P_0) ?? throw new Exception("BenchTest.CardOf: no card for " + P_0)).GetGlobalRect().GetCenter();
	}

	public static string Method1528_A(string P_0, string P_1 = null)
	{
		string[] extra = Extra;
		for (int i = 0; i < extra.Length - 1; i++)
		{
			if (extra[i] == "--" + P_0)
			{
				return extra[i + 1];
			}
		}
		return P_1;
	}

	public static bool Method1529_B(string P_0)
	{
		return Array.IndexOf(Extra, "--" + P_0) >= 0;
	}

	public static int Method1530_A(string P_0, int P_1)
	{
		if (!int.TryParse(Method1528_A(P_0), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return P_1;
		}
		return result;
	}

	public static float Method1531_A(string P_0, float P_1)
	{
		if (!float.TryParse(Method1528_A(P_0), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return P_1;
		}
		return result;
	}
}
