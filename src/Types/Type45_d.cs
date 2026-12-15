using Godot;

namespace Recovered_A;

public struct Type45_d
{
	public float field609_A;

	public Vector3 field610_A;

	public Vector3 field611_a;

	public Vector3 field612_B;

	public Vector3 field613_b;

	public Vector3 field614_C;

	public Vector3 field615_c;

	public Vector3 field616_D;

	public Vector3 field617_d;

	public float field618_a;

	public float field619_B;

	public float field620_b;

	public float field621_C;

	public float field622_c;

	public float field623_D;

	public float field624_d;

	public float field625_E;

	public readonly float Leg => field621_C + field622_c;

	public readonly float Arm => field618_a + field619_B + field620_b;

	public readonly Vector3 Method404_A(int P_0)
	{
		if (P_0 <= 0)
		{
			return field615_c;
		}
		return field614_C;
	}

	public readonly Vector3 Method405_a(int P_0)
	{
		if (P_0 <= 0)
		{
			return field617_d;
		}
		return field616_D;
	}
}
