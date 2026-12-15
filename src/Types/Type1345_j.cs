using ServisJaya;

namespace Recovered_c;

public sealed class Type1345_j
{
	public TrxOutcome field13164_A;

	public int field13165_A;

	public int field13166_a = -1;

	public Type1337_G field13167_A;

	public bool field13168_A;

	public bool Sold => field13164_A == TrxOutcome.Sold;

	public long Price
	{
		get
		{
			if (!Sold)
			{
				return 0L;
			}
			return field13167_A.Price;
		}
	}
}
