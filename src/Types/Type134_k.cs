using Recovered_B;
using Recovered_E;
using Recovered_F;
using Recovered_G;
using Recovered_a;
using Recovered_b;
using Recovered_e;
using Recovered_f;
using Recovered_g;
using ServisJaya;

namespace Recovered_A;

public abstract class Type134_k
{
	public virtual string WhyButton => Type870_c.Method6855_b("Mulai");

	public static Type134_k Method1169_C(MiniGame P_0)
	{
		if (!(P_0 is Type426_N))
		{
			if (!(P_0 is ScrewsGame))
			{
				if (!(P_0 is QuizGame))
				{
					if (!(P_0 is SolderGame))
					{
						if (!(P_0 is ProbeGame))
						{
							if (!(P_0 is TraceGame traceGame))
							{
								if (!(P_0 is PryGame))
								{
									if (!(P_0 is PullTabGame))
									{
										if (!(P_0 is CleanGame))
										{
											if (P_0 is InstallGame)
											{
												return new Type157_C();
											}
											return null;
										}
										return new Type155_b();
									}
									return new Type153_B();
								}
								return new Type150_a();
							}
							Type1087_B step = traceGame.Step;
							return (step != null && step.Kind == StepKind.Seal) ? ((Type134_k)new Type148_A()) : ((Type134_k)new Type145_z());
						}
						return new Type141_Z();
					}
					return new Type139_y();
				}
				return new Type137_Y();
			}
			return new Type135_x();
		}
		return new Type160_c();
	}

	public abstract string Virtual_A(MiniGame P_0);

	public abstract (string title, string why) Virtual_a(MiniGame P_0);

	public virtual bool Virtual_B(MiniGame P_0)
	{
		return false;
	}

	public virtual HudSlot Virtual_b(MiniGame P_0)
	{
		return HudSlot.Top;
	}

	public abstract Type130_X.Type131_A Virtual_A(MiniGame P_0, Type130_X P_1);

	protected static string Method1176_A(string P_0)
	{
		return Type130_X.Method1151_A(P_0);
	}

	protected static string Method1177_a(string P_0)
	{
		return Type130_X.Method1152_a(P_0);
	}

	protected static string Method1178_B(string P_0)
	{
		return Type130_X.Method1153_B(P_0);
	}
}
