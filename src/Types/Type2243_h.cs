using Godot;

namespace Recovered_d;

public static class Type2243_h
{
	public const float field18620_A = 3f;

	public const float field18621_a = 0.2f;

	public static readonly Rect2 field18622_A = new Rect2(0f, 0f, 6.4f, 6.4f);

	public static readonly Rect2 field18623_a = new Rect2(6.4f, -3f, 6f, 7.4f);

	public static readonly Rect2 field18624_B = new Rect2(6.6f, 4.4f, 5.8f, 2.2f);

	public static readonly Vector3 field18625_A = new Vector3(-0.1f, 1.65f, 2.1f);

	public static readonly Vector2 field18626_A = new Vector2(2.2f, 1.5f);

	public static bool Method19028_A(Vector3 P_0, float P_1 = 0f, bool P_2 = true)
	{
		if (!field18622_A.Grow(0f - P_1).HasPoint(new Vector2(P_0.X, P_0.Z)))
		{
			if (P_2)
			{
				return field18623_a.Grow(0f - P_1).HasPoint(new Vector2(P_0.X, P_0.Z));
			}
			return false;
		}
		return true;
	}

	public static void Method19029_A(Vector3 P_0, out Vector3 P_1, out Vector3 P_2)
	{
		float num = ((P_0.X < field18622_A.End.X) ? Mathf.Abs(P_0.Z - field18622_A.Position.Y) : Mathf.Abs(P_0.Z - field18623_a.Position.Y));
		float num2 = ((P_0.Z >= field18622_A.Position.Y - 0.3f && P_0.X < field18622_A.End.X) ? Mathf.Abs(P_0.X - field18622_A.Position.X) : Mathf.Abs(P_0.X - field18623_a.Position.X));
		if (num <= num2)
		{
			P_1 = Vector3.Right;
			P_2 = Vector3.Back;
		}
		else
		{
			P_1 = Vector3.Back;
			P_2 = Vector3.Right;
		}
	}
}
