using Godot;

namespace Recovered_A;

public sealed class Type255_t
{
	public string field2062_A;

	public Node3D field2063_A;

	public Node3D field2064_a;

	public Vector3 field2065_A;

	public float field2066_A = 0.01f;

	public bool SameNode
	{
		get
		{
			if (field2063_A != null)
			{
				return field2063_A == field2064_a;
			}
			return false;
		}
	}
}
