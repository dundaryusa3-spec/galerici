using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Recovered_d;

[CompilerGenerated]
internal sealed class Type2251_K
{
	internal static ReadOnlySpan<TElement> Method19077_A<A, TElement>(in A buffer, int P_1)
	{
		return MemoryMarshal.CreateReadOnlySpan(in Unsafe.As<A, TElement>(ref Unsafe.AsRef(in buffer)), P_1);
	}

	internal static ref TElement Method19078_a<A, TElement>(ref A P_0, int P_1)
	{
		return ref Unsafe.Add(ref Unsafe.As<A, TElement>(ref P_0), P_1);
	}
}
