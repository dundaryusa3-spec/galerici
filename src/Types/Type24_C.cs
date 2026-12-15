namespace Recovered_A;

public struct Type24_C
{
	public float field347_A;

	public float field348_a;

	public float field349_B;

	public float field350_b;

	public float field351_C;

	public float field352_c;

	public float field353_D;

	public float field354_d;

	public float field355_E;

	public static Type24_C Method230_A(int P_0)
	{
		return new Type24_C
		{
			field347_A = 0f,
			field348_a = 0.85f + 0.35f * Type46_E.Method438_A(1, P_0),
			field349_B = 0.94f + 0.12f * Type46_E.Method438_A(2, P_0),
			field350_b = 6.5f + 4.5f * Type46_E.Method438_A(3, P_0),
			field351_C = 0.25f + 0.6f * Type46_E.Method438_A(4, P_0),
			field352_c = (Type46_E.Method438_A(5, P_0) * 2f - 1f) * 2.5f,
			field353_D = 0.85f + 0.3f * Type46_E.Method438_A(6, P_0),
			field354_d = 3.3f + 1.2f * Type46_E.Method438_A(7, P_0),
			field355_E = -0.03f + 0.1f * Type46_E.Method438_A(8, P_0)
		};
	}
}
