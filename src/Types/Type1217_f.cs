using System.Collections.Generic;
using ServisJaya;

namespace Recovered_C;

public sealed class Type1217_f
{
	public string field12223_A;

	public string field12224_a;

	public string field12225_B;

	public int field12226_A;

	public int field12227_a;

	public int field12228_B;

	public int field12229_b;

	public int field12230_C;

	public int field12231_c;

	public int field12232_D;

	public long field12233_A;

	public long field12234_a;

	public long field12235_B;

	public readonly List<(int Day, AbsenStatus Status)> field12236_A = new List<(int, AbsenStatus)>();

	public long Total => field12233_A + field12234_a;
}
