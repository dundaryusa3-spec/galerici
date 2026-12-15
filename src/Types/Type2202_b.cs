using Recovered_C;

namespace Recovered_d;

public struct Type2202_b
{
	public bool field17837_A;

	public bool field17838_a;

	public bool field17839_B;

	public bool field17840_b;

	public bool field17841_C;

	public bool field17842_c;

	public static Type2202_b Method18625_A(Type1218_G P_0)
	{
		Type2202_b result = default(Type2202_b);
		if (P_0 != null)
		{
			result.field17837_A = P_0.Raining;
			result.field17838_a = P_0.OutageNow;
			result.field17839_B = P_0.GensetRented;
			result.field17840_b = P_0.GensetRunning;
			result.field17841_C = P_0.SignDamaged;
			result.field17842_c = P_0.BusyStreet || P_0.VlogHere;
		}
		if (Type2248_i.field18709_G >= 0)
		{
			result.field17837_A = Type2248_i.field18709_G != 0;
		}
		if (Type2248_i.field18710_g >= 0)
		{
			result.field17838_a = Type2248_i.field18710_g != 0;
		}
		if (Type2248_i.field18711_H >= 0)
		{
			result.field17839_B = Type2248_i.field18711_H != 0;
			result.field17840_b = Type2248_i.field18711_H >= 2;
		}
		if (Type2248_i.field18712_h >= 0)
		{
			result.field17841_C = Type2248_i.field18712_h != 0;
		}
		return result;
	}
}
