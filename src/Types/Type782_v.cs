using System;

namespace Recovered_a;

public interface Type782_v
{
	int Waiting { get; }

	bool Compact => false;

	bool Stale => false;

	void Virtual_A(Action<bool, string> P_0);

	void Virtual_a(Action<bool, string> P_0);

	void Virtual_A(Action<string, string> P_0);

	void Virtual_A(string P_0, Action<byte[], string> P_1);

	void Virtual_A(string P_0, string P_1, long P_2, Func<byte[], byte[]> P_3, Action<bool, byte[], string> P_4);

	void Virtual_A(bool P_0 = false);
}
