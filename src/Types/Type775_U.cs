using Recovered_B;
using ServisJaya;

namespace Recovered_a;

public static class Type775_U
{
	public const string field7293_A = "pemula_tour";

	public const string field7294_a = "pemula_tour_done";

	public static bool field7295_A;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field7295_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	public static bool TourRunning
	{
		get
		{
			Type867_b state = Type841_x.State;
			if (Enabled && state != null && state.Method6804_B("pemula_tour"))
			{
				return !state.Method6804_B("pemula_tour_done");
			}
			return false;
		}
	}

	public static bool Method5949_A(Difficulty P_0)
	{
		return P_0 == Difficulty.Mudah;
	}

	public static bool Method5950_A(Type867_b P_0)
	{
		if (P_0 != null && P_0.Rintisan)
		{
			return Method5949_A((Difficulty)P_0.Difficulty);
		}
		return false;
	}

	public static void Method5951_a(Type867_b P_0)
	{
		if (P_0 != null && Method5950_A(P_0) && Enabled)
		{
			P_0.Method6805_A("pemula_tour");
		}
	}

	public static void Method5953_A()
	{
		Type867_b state = Type841_x.State;
		if (state != null && state.Method6804_B("pemula_tour") && !state.Method6804_B("pemula_tour_done"))
		{
			state.Method6805_A("pemula_tour_done");
			Method5954_a();
		}
	}

	public static void Method5954_a()
	{
		if (Type841_x.Settings != null && !Type841_x.Settings.BeginnerSeen)
		{
			Type841_x.Settings.BeginnerSeen = true;
			if (!Type1045_v.Active)
			{
				Type841_x.Settings.Method9903_B();
			}
		}
	}
}
