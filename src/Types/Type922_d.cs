using System;
using System.Runtime.CompilerServices;
using Recovered_B;
using Recovered_H;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type922_d : Type920_g
{

	private readonly Type783_E field8258_A;

	public string Provider => "google";

	public string Label => "Google";

	public Type922_d(Type783_E P_0)
	{
		field8258_A = P_0;
	}

	public void Virtual_A(Action<IdentityRequest, string> P_0)
	{
		field8258_A.Virtual_a(delegate(bool flag, string text)
		{
			if (!flag)
			{
				P_0?.Invoke(null, text ?? "not signed in to Play Games");
			}
			else
			{
				field8258_A.Method5988_A("821308897222-2hflgs0es4tph8fo7gd385kcnqmii2us.apps.googleusercontent.com", delegate(string text2, string text3)
				{
					if (string.IsNullOrEmpty(text2))
					{
						P_0?.Invoke(null, text3 ?? "no auth code");
					}
					else
					{
						P_0?.Invoke(new IdentityRequest
						{
							Provider = "google",
							AuthCode = text2
						}, null);
					}
				});
			}
		});
	}
}
