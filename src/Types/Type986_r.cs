using System;

namespace Recovered_B;

public struct Type986_r
{
	private long field8737_A;

	private long field8738_a;

	private long field8739_B;

	private static readonly Random field8740_A = new Random();

	public void Method7760_A(long P_0)
	{
		long num = (field8738_a = field8740_A.NextInt64() | 1);
		field8737_A = P_0 ^ num;
		field8739_B = Method7762_A(P_0, num);
	}

	public bool Method7761_A(out long P_0)
	{
		P_0 = field8737_A ^ field8738_a;
		if (field8739_B == Method7762_A(P_0, field8738_a))
		{
			return true;
		}
		P_0 = 0L;
		return false;
	}

	private static long Method7762_A(long P_0, long P_1)
	{
		return ~P_0 ^ ((P_1 << 17) | (P_1 >>> 47)) ^ 0x5DEECE66DL;
	}
}
