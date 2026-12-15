using System;
using System.Collections.Generic;
using Recovered_B;
using Recovered_c;
using ServisJaya;

namespace Recovered_C;

public sealed class Type1276_K
{
	public string field12662_A;

	public string field12663_a;

	public string field12664_B;

	public string field12665_b;

	public Type1472_V.Kind field12666_A = Type1472_V.Kind.Info;

	public bool field12667_A;

	public float field12668_A;

	public float field12669_a;

	public string field12670_C;

	public string field12671_c;

	public string field12672_D;

	public string field12673_d;

	public List<Type1275_j> field12674_A = new List<Type1275_j>();

	public Type1276_K Method12849_A(string P_0 = null, Func<string> P_1 = null)
	{
		field12674_A.Add(new Type1275_j
		{
			field12656_A = (P_0 ?? Type870_c.Method6855_b("Mengerti")),
			field12658_A = ChoiceTone.Good,
			field12660_A = P_1
		});
		return this;
	}

	public Type1276_K Method12850_A(string P_0, string P_1, ChoiceTone P_2, Func<string> P_3, bool P_4 = true)
	{
		field12674_A.Add(new Type1275_j
		{
			field12656_A = P_0,
			field12657_a = P_1,
			field12658_A = P_2,
			field12660_A = P_3,
			field12659_A = P_4
		});
		return this;
	}
}
