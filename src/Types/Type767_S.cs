using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_H;
using Recovered_g;

namespace Recovered_a;

public static class Type767_S
{
	[CompilerGenerated]
	private sealed class Type768_A
	{
		public int field7240_A;

		public Action<bool> field7241_A;

		internal void Method5895_A(bool P_0)
		{
			if (field7240_A != field7239_A || !Showing)
			{
				return;
			}
			Showing = false;
			Type841_x.Audio?.Method583_A(false);
			try
			{
				field7241_A?.Invoke(P_0);
			}
			catch (Exception ex)
			{
				Method5886_A("after the video: " + ex.Message);
			}
		}
	}

	public static Type766_r field7237_A;

	[CompilerGenerated]
	private static bool field7238_A;

	private static int field7239_A;

	public static bool Configured => field7237_A != null;

	public static bool Available
	{
		get
		{
			try
			{
				return field7237_A != null && !Type1072_X.NoVideo && field7237_A.Ready;
			}
			catch (Exception ex)
			{
				Method5886_A("ready: " + ex.Message);
				return false;
			}
		}
	}

	public static bool PrivacyOptionsRequired
	{
		get
		{
			try
			{
				return field7237_A != null && field7237_A.PrivacyOptionsRequired;
			}
			catch (Exception ex)
			{
				Method5886_A("privacy options: " + ex.Message);
				return false;
			}
		}
	}

	public static bool Showing
	{
		[CompilerGenerated]
		get
		{
			return field7238_A;
		}
		[CompilerGenerated]
		private set
		{
			field7238_A = value;
		}
	}

	public static void Method5883_A()
	{
		if (field7237_A == null)
		{
			return;
		}
		try
		{
			field7237_A.Virtual_B();
		}
		catch (Exception ex)
		{
			Method5886_A("privacy options: " + ex.Message);
		}
	}

	private static void Method5886_A(string P_0)
	{
		GD.Print("[Ads] " + P_0);
	}

	public static void Method5887_A(string[] P_0 = null)
	{
		if (field7237_A == null && !Type1045_v.Active)
		{
			if (Type1072_X.NoVideo)
			{
				Method5886_A("supporter: no ads in this run");
			}
			else
			{
				field7237_A = Method5888_a();
			}
		}
	}

	public static Type766_r Method5888_a()
	{
		if (!Type976_p.IsIos)
		{
			return Type764_z.Method5844_b();
		}
		return Type765_A.Method5865_b();
	}

	public static void Method5889_A(Type766_r P_0)
	{
		Method5893_C();
		field7237_A = P_0;
	}

	public static void Method5890_B()
	{
		if (field7237_A == null || Type1072_X.NoVideo)
		{
			return;
		}
		try
		{
			field7237_A.Virtual_A();
		}
		catch (Exception ex)
		{
			Method5886_A("load: " + ex.Message);
		}
	}

	public static void Method5891_b()
	{
		if (field7237_A == null)
		{
			return;
		}
		try
		{
			field7237_A.Virtual_a();
		}
		catch (Exception ex)
		{
			Method5886_A("poll: " + ex.Message);
		}
	}

	public static void Method5892_A(Action<bool> P_0)
	{
		Type768_A CS_0024_003C_003E8__locals6 = new Type768_A();
		CS_0024_003C_003E8__locals6.field7241_A = P_0;
		if (Showing)
		{
			return;
		}
		if (!Available)
		{
			CS_0024_003C_003E8__locals6.field7241_A?.Invoke(obj: false);
			return;
		}
		CS_0024_003C_003E8__locals6.field7240_A = ++field7239_A;
		Showing = true;
		Type841_x.Audio?.Method583_A(true);
		try
		{
			field7237_A.Virtual_A(delegate(bool obj)
			{
				if (CS_0024_003C_003E8__locals6.field7240_A != field7239_A || !Showing)
				{
					return;
				}
				Showing = false;
				Type841_x.Audio?.Method583_A(false);
				try
				{
					CS_0024_003C_003E8__locals6.field7241_A?.Invoke(obj);
				}
				catch (Exception ex2)
				{
					Method5886_A("after the video: " + ex2.Message);
				}
			});
		}
		catch (Exception ex)
		{
			Method5886_A("show: " + ex.Message);
			CS_0024_003C_003E8__locals6.Method5895_A(false);
		}
	}

	public static void Method5893_C()
	{
		if (Showing)
		{
			field7239_A++;
			Showing = false;
			Type841_x.Audio?.Method583_A(false);
		}
	}
}
