using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Godot;
using Recovered_A;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using ServisJaya;

namespace Recovered_B;

public sealed class Type1049_W
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1050_A
	{
		public Vector2 field11030_A;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1053_b
	{
		public int field11033_A;
	}

	[CompilerGenerated]
	private readonly GameRoot field11028_A;

	[CompilerGenerated]
	private bool field11029_A;

	public GameRoot Root
	{
		[CompilerGenerated]
		get
		{
			return field11028_A;
		}
	}

	public SceneTree Tree => Root.GetTree();

	public Viewport Viewport => Root.GetViewport();

	public bool RealMouse
	{
		[CompilerGenerated]
		get
		{
			return field11029_A;
		}
		[CompilerGenerated]
		set
		{
			field11029_A = value;
		}
	}

	private int MouseDevice
	{
		get
		{
			if (!Type976_p.IsMobile || RealMouse)
			{
				return 0;
			}
			return -1;
		}
	}

	public Type1049_W(GameRoot P_0)
	{
		field11028_A = P_0;
	}

	public void Method9991_A(string P_0)
	{
		GD.Print("[Scenario] " + P_0);
	}

	public async Task Method9992_A(int P_0 = 1)
	{
		for (int i = 0; i < P_0; i++)
		{
			await Root.ToSignal(Tree, SceneTree.SignalName.ProcessFrame);
		}
	}

	public async Task Method9993_A(double P_0)
	{
		await Root.ToSignal(Tree.CreateTimer(P_0, processAlways: true, processInPhysics: false, ignoreTimeScale: true), SceneTreeTimer.SignalName.Timeout);
	}

	public async Task Method9994_A(Func<bool> P_0, double P_1 = 20.0, string P_2 = "condition")
	{
		ulong ticksMsec = Time.GetTicksMsec();
		while (!P_0())
		{
			if ((double)(Time.GetTicksMsec() - ticksMsec) / 1000.0 > P_1)
			{
				throw new TimeoutException("Timed out waiting for " + P_2);
			}
			await Method9992_A();
		}
	}

	public Task Method9995_a(double P_0 = 20.0)
	{
		return Method9994_A(() => !Root.Transitioning, P_0, "transition");
	}

	public async Task Method9996_a(string P_0)
	{
		if (DisplayServer.GetName() == "headless")
		{
			Method9991_A("(headless) skip screenshot " + P_0);
			return;
		}
		await Method9992_A(2);
		if (Type1045_v.NoShots)
		{
			Method9991_A("(--noshots) skip screenshot " + P_0);
			if (Type1045_v.ShotPause > 0.0)
			{
				await Method9993_A(Type1045_v.ShotPause);
			}
			return;
		}
		await Root.ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
		Image image = Viewport.GetTexture().GetImage();
		string outDir = Type1045_v.OutDir;
		string obj = ((outDir.StartsWith("user://") || outDir.StartsWith("res://")) ? ProjectSettings.GlobalizePath(outDir) : outDir);
		DirAccess.MakeDirRecursiveAbsolute(obj);
		string text = obj.TrimEnd('/') + "/" + P_0 + ".png";
		Error error = image.SavePng(text);
		Method9991_A((error == Error.Ok) ? $"screenshot {text} ({image.GetWidth()}x{image.GetHeight()})" : $"screenshot FAILED {text}: {error}");
	}

	public async Task Method9997_a(int P_0 = 12345)
	{
		await Method9995_a();
		Root.Method6469_A(Type867_b.Method6800_A(P_0), true);
		await Method9992_A(2);
		await Method9995_a();
		await Method9994_A(() => Root.Current == GameRoot.Screen.Shop, 20.0, "shop screen");
		await Method9992_A(3);
	}

	public async Task Method9998_A(Type867_b P_0)
	{
		await Method9995_a();
		Root.Method6469_A(P_0, true);
		await Method9992_A(2);
		await Method9995_a();
		await Method9994_A(() => Root.Current == GameRoot.Screen.Shop, 20.0, "shop screen");
		await Method9992_A(3);
	}

	public Type863_A Method9999_A(string P_0, string P_1, bool P_2 = false)
	{
		Type1218_G sim = Type841_x.Sim;
		Type1279_k type1279_k = sim.Method12200_A(P_0, P_1);
		sim.Method12212_N(type1279_k);
		sim.Method12220_o(type1279_k);
		type1279_k.field12713_b = 0f;
		return sim.Method12224_A(type1279_k, PriceTier.Murah).field12751_A;
	}

	public async Task Method10000_A(Type863_A P_0)
	{
		await Method9995_a();
		Root.Method6478_A(P_0);
		await Method9992_A(2);
		await Method9995_a();
		await Method9994_A(() => Root.Current == GameRoot.Screen.Bench, 20.0, "bench screen");
		await Method9992_A(3);
	}

	public void Method10004_A(Vector2 P_0)
	{
		Input.ParseInputEvent(new InputEventMouseMotion
		{
			Position = P_0,
			GlobalPosition = P_0,
			Device = MouseDevice
		});
	}

	public void Method10005_A(Vector2 P_0, MouseButton P_1 = MouseButton.Left)
	{
		Input.ParseInputEvent(new InputEventMouseButton
		{
			Position = P_0,
			GlobalPosition = P_0,
			ButtonIndex = P_1,
			Pressed = true,
			Device = MouseDevice,
			ButtonMask = (MouseButtonMask)((P_1 == MouseButton.Left) ? 1 : 2)
		});
	}

	public void Method10006_a(Vector2 P_0, MouseButton P_1 = MouseButton.Left)
	{
		Input.ParseInputEvent(new InputEventMouseButton
		{
			Position = P_0,
			GlobalPosition = P_0,
			ButtonIndex = P_1,
			Pressed = false,
			Device = MouseDevice
		});
	}

	public async Task Method10007_B(Vector2 P_0, MouseButton P_1 = MouseButton.Left)
	{
		Method10004_A(P_0);
		await Method9992_A(2);
		Method10005_A(P_0, P_1);
		await Method9992_A(2);
		Method10006_a(P_0, P_1);
		await Method9992_A(2);
	}

	public Vector2 Method10008_a(Vector2 P_0)
	{
		return Viewport.GetFinalTransform() * P_0;
	}

	public static Vector2 Method10009_A(Control P_0, Vector2? P_1 = null)
	{
		return P_0.GetViewport().GetFinalTransform() * (P_0.GetGlobalTransformWithCanvas() * (P_1 ?? (P_0.Size * 0.5f)));
	}

	public void Method10010_A(Vector2 P_0, int P_1 = 0)
	{
		Vector2I value = DisplayServer.WindowGetSize();
		if (P_0.X < 0f || P_0.Y < 0f || P_0.X > (float)value.X || P_0.Y > (float)value.Y)
		{
			throw new Exception($"touch outside the screen at {P_0} (window {value}): the control to tap is not fully visible");
		}
		Input.ParseInputEvent(new InputEventScreenTouch
		{
			Index = P_1,
			Position = P_0,
			Pressed = true
		});
	}

	public void Method10011_a(Vector2 P_0, int P_1 = 0)
	{
		Input.ParseInputEvent(new InputEventScreenTouch
		{
			Index = P_1,
			Position = P_0,
			Pressed = false
		});
	}

	public void Method10012_A(Vector2 P_0, Vector2 P_1, int P_2 = 0)
	{
		Input.ParseInputEvent(new InputEventScreenDrag
		{
			Index = P_2,
			Position = P_1,
			Relative = P_1 - P_0,
			ScreenRelative = P_1 - P_0
		});
	}

	public async Task Method10013_A(Vector2 P_0, int P_1 = 3, int P_2 = 0)
	{
		Method10010_A(P_0, P_2);
		await Method9992_A(P_1);
		Method10011_a(P_0, P_2);
		await Method9992_A(2);
	}

	public async Task Method10014_A(Vector2 P_0, Vector2 P_1, int P_2 = 12, int P_3 = 0, bool P_4 = true)
	{
		Method10010_A(P_0, P_3);
		await Method9992_A(2);
		Vector2 vector = P_0;
		for (int i = 1; i <= P_2; i++)
		{
			Vector2 vector2 = P_0.Lerp(P_1, (float)i / (float)P_2);
			Method10012_A(vector, vector2, P_3);
			vector = vector2;
			await Method9992_A();
		}
		if (P_4)
		{
			Method10011_a(P_1, P_3);
			await Method9992_A(2);
		}
	}

	public async Task Method10015_A(Vector2 P_0, float P_1, float P_2, int P_3 = 14)
	{
		Type1050_A type1050_A = default(Type1050_A);
		type1050_A.field11030_A = P_0;
		Method10010_A(Method10025_A(P_1, ref type1050_A));
		await Method9992_A();
		Method10010_A(Method10026_a(P_1, ref type1050_A), 1);
		await Method9992_A(2);
		float num = P_1;
		for (int i = 1; i <= P_3; i++)
		{
			float num2 = Mathf.Lerp(P_1, P_2, (float)i / (float)P_3);
			Method10012_A(Method10025_A(num, ref type1050_A), Method10025_A(num2, ref type1050_A));
			Method10012_A(Method10026_a(num, ref type1050_A), Method10026_a(num2, ref type1050_A), 1);
			num = num2;
			await Method9992_A();
		}
		Method10011_a(Method10026_a(P_2, ref type1050_A), 1);
		await Method9992_A();
		Method10011_a(Method10025_A(P_2, ref type1050_A));
		await Method9992_A(2);
	}

	public async Task<bool> Method10016_B(string P_0)
	{
		List<string> list = Type870_c.Method6858_D(P_0);
		foreach (BaseButton item in Root.Method10164_A<BaseButton>())
		{
			if (item.IsVisibleInTree() && !item.Disabled)
			{
				string field11031_A = ((item is Button button) ? button.Text : "");
				if (field11031_A != null && (field11031_A.Contains(P_0, StringComparison.OrdinalIgnoreCase) || list.Exists((string value) => field11031_A.Contains(value, StringComparison.OrdinalIgnoreCase))))
				{
					await Method10013_A(Method10009_A(item));
					await Method9992_A(3);
					return true;
				}
			}
		}
		Method9991_A("button '" + P_0 + "' not found");
		return false;
	}

	public async Task Method10017_A(Key P_0, int P_1 = 2)
	{
		bool flag = Type976_p.IsMobile && Type841_x.Bench != null;
		if (flag)
		{
			flag = await Type177_m.Method1514_A(this, P_0);
		}
		if (!flag)
		{
			Input.ParseInputEvent(new InputEventKey
			{
				Keycode = P_0,
				PhysicalKeycode = P_0,
				Pressed = true
			});
			await Method9992_A(P_1);
			Input.ParseInputEvent(new InputEventKey
			{
				Keycode = P_0,
				PhysicalKeycode = P_0,
				Pressed = false
			});
			await Method9992_A();
		}
	}

	public async Task<bool> Method10018_b(string P_0)
	{
		List<string> list = Type870_c.Method6858_D(P_0);
		foreach (BaseButton item in Root.Method10164_A<BaseButton>())
		{
			if (item.IsVisibleInTree() && !item.Disabled)
			{
				string field11032_A = ((item is Button button) ? button.Text : "");
				if (field11032_A != null && (field11032_A.Contains(P_0, StringComparison.OrdinalIgnoreCase) || list.Exists((string value) => field11032_A.Contains(value, StringComparison.OrdinalIgnoreCase))))
				{
					item.EmitSignal(BaseButton.SignalName.Pressed);
					await Method9992_A(3);
					return true;
				}
			}
		}
		Method9991_A("button '" + P_0 + "' not found");
		return false;
	}

	public static Vector2 Method10019_A(Control P_0)
	{
		return P_0.GetGlobalRect().GetCenter();
	}

	public void Method10020_B(int P_0 = 6)
	{
		Type1053_b type1053_b = default(Type1053_b);
		type1053_b.field11033_A = P_0;
		Method10027_A(Root, 0, ref type1053_b);
	}

	[CompilerGenerated]
	private bool Method10021_A()
	{
		return !Root.Transitioning;
	}

	[CompilerGenerated]
	private bool Method10022_a()
	{
		return Root.Current == GameRoot.Screen.Shop;
	}

	[CompilerGenerated]
	private bool Method10023_B()
	{
		return Root.Current == GameRoot.Screen.Shop;
	}

	[CompilerGenerated]
	private bool Method10024_b()
	{
		return Root.Current == GameRoot.Screen.Bench;
	}

	[CompilerGenerated]
	private static Vector2 Method10025_A(float P_0, ref Type1050_A P_1)
	{
		return P_1.field11030_A - new Vector2(P_0 * 0.5f, 0f);
	}

	[CompilerGenerated]
	private static Vector2 Method10026_a(float P_0, ref Type1050_A P_1)
	{
		return P_1.field11030_A + new Vector2(P_0 * 0.5f, 0f);
	}

	[CompilerGenerated]
	private static void Method10027_A(Node P_0, int P_1, ref Type1053_b P_2)
	{
		if (P_1 > P_2.field11033_A)
		{
			return;
		}
		if (P_0 is Control control && control.IsVisibleInTree())
		{
			string value = ((P_0 is Button button) ? button.Text : ((P_0 is Label label) ? label.Text : ""));
			GD.Print(new string(' ', P_1 * 2) + $"{P_0.GetType().Name} '{P_0.Name}' {value}");
		}
		foreach (Node child in P_0.GetChildren())
		{
			Method10027_A(child, P_1 + 1, ref P_2);
		}
	}
}
