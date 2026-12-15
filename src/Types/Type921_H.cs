using Recovered_H;
using Recovered_I;
using Recovered_a;

namespace Recovered_B;

public static class Type921_H
{
	private static Type920_g field8255_A;

	private static Type920_g field8256_a;

	private static bool field8257_A;

	public static Type920_g Provider
	{
		get
		{
			if (field8255_A != null)
			{
				return field8255_A;
			}
			if (!field8257_A)
			{
				field8257_A = true;
				if (!Type1045_v.Active && "821308897222-2hflgs0es4tph8fo7gd385kcnqmii2us.apps.googleusercontent.com".Length > 0 && Type792_W.Games is Type783_E type783_E)
				{
					field8256_a = new Type922_d(type783_E);
				}
				else if (!Type1045_v.Active && Type976_p.IsIos)
				{
					field8256_a = Type919_D.Method7141_A();
				}
			}
			return field8256_a;
		}
	}

	public static void Method7151_A(Type920_g P_0)
	{
		field8255_A = P_0;
	}

	public static string Method7152_A(string P_0)
	{
		if (!(P_0 == "google"))
		{
			if (P_0 == "apple")
			{
				return "Apple";
			}
			return P_0 ?? "";
		}
		return "Google";
	}
}
