using System;
using ServisJaya;

namespace Recovered_B;

public interface Type1071_w
{
	bool Ready { get; }

	SupportTier Owned { get; }

	bool OwnedExact { get; }

	string Virtual_A(SupportTier P_0);

	void Virtual_A();

	void Virtual_A(SupportTier P_0, Action<BuyResult> P_1);

	void Virtual_A(Action<bool> P_0);

	void Virtual_a()
	{
	}
}
