using ServisJaya;

namespace Recovered_b;

public sealed class Type1128_n
{
	public string field11663_A;

	public PcSeverity field11664_A;

	public PcSlot field11665_A;

	public PcSlot field11666_a;

	public string field11667_a;

	public string field11668_B;

	public string field11669_b;

	public bool Method10878_A(PcSlot P_0)
	{
		if (field11665_A != P_0 && field11666_a != P_0)
		{
			if (P_0 == PcSlot.Storage2)
			{
				if (field11665_A != PcSlot.Storage)
				{
					return field11666_a == PcSlot.Storage;
				}
				return true;
			}
			return false;
		}
		return true;
	}
}
