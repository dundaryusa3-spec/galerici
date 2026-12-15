using System.Collections.Generic;
using Godot;

namespace Recovered_b;

public static class Type1080_A
{
	private static readonly HashSet<string> field11201_A = new HashSet<string>();

	private static readonly Dictionary<string, PackedScene> field11202_A = new Dictionary<string, PackedScene>();

	private static readonly Dictionary<string, Texture2D> field11203_A = new Dictionary<string, Texture2D>();

	public static A Method10162_A<A>(this Node P_0, string P_1) where A : Node
	{
		if (P_0 == null)
		{
			return null;
		}
		return P_0.FindChild(P_1, recursive: true, owned: false) as A;
	}

	public static Node3D Method10163_a(this Node P_0, string P_1)
	{
		return P_0.Method10162_A<Node3D>(P_1);
	}

	public static IEnumerable<A> Method10164_A<A>(this Node P_0) where A : Node
	{
		if (P_0 == null)
		{
			yield break;
		}
		foreach (Node child in P_0.GetChildren())
		{
			if (child is A val)
			{
				yield return val;
			}
			foreach (A item in child.Method10164_A<A>())
			{
				yield return item;
			}
		}
	}

	public static void Method10165_a(this Node P_0)
	{
		foreach (Node child in P_0.GetChildren())
		{
			P_0.RemoveChild(child);
			child.QueueFree();
		}
	}

	public static Color Method10166_A(string P_0, float P_1 = -1f)
	{
		Color result = new Color(P_0);
		if (P_1 >= 0f)
		{
			result.A = P_1;
		}
		return result;
	}

	public static Node3D Method10167_A(string P_0)
	{
		if (string.IsNullOrEmpty(P_0) || !ResourceLoader.Exists(P_0))
		{
			if (field11201_A.Add(P_0 ?? "<null>"))
			{
				if (P_0 != null && P_0.Contains("__missing__"))
				{
					GD.Print("[Assets] missing scene (expected by a fallback test): " + P_0);
				}
				else
				{
					GD.PushWarning("[Assets] missing scene: " + P_0);
				}
			}
			return null;
		}
		return Method10168_a(P_0)?.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
	}

	public static PackedScene Method10168_a(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		if (field11202_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}
		if (!ResourceLoader.Exists(P_0))
		{
			return null;
		}
		PackedScene packedScene = GD.Load<PackedScene>(P_0);
		if (packedScene != null)
		{
			field11202_A[P_0] = packedScene;
		}
		return packedScene;
	}

	public static bool Method10169_B(string P_0)
	{
		if (P_0 != null && field11202_A.TryGetValue(P_0, out var value))
		{
			return GodotObject.IsInstanceValid(value);
		}
		return false;
	}

	public static Texture2D Method10170_b(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		if (field11203_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}
		if (!ResourceLoader.Exists(P_0))
		{
			return null;
		}
		Texture2D texture2D = GD.Load<Texture2D>(P_0);
		if (texture2D != null)
		{
			field11203_A[P_0] = texture2D;
		}
		return texture2D;
	}
}
