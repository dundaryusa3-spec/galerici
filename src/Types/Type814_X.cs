using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Recovered_B;
using Recovered_C;
using ServisJaya;

namespace Recovered_a;

public static class Type814_X
{

	[CompilerGenerated]
	private static Action<long, long, string> field7498_A;

	[CompilerGenerated]
	private static Action<float, float> field7499_A;

	[CompilerGenerated]
	private static Action<int, int> field7500_A;

	[CompilerGenerated]
	private static Action<int> field7501_A;

	[CompilerGenerated]
	private static Action<string> field7502_A;

	[CompilerGenerated]
	private static Action<string> field7503_a;

	[CompilerGenerated]
	private static Action<string, int> field7504_A;

	[CompilerGenerated]
	private static Action<int> field7505_a;

	[CompilerGenerated]
	private static Action<Type866_B> field7506_A;

	[CompilerGenerated]
	private static Action<float> field7507_A;

	[CompilerGenerated]
	private static Action<float> field7508_a;

	[CompilerGenerated]
	private static Action<bool> field7509_A;

	[CompilerGenerated]
	private static Action<Type1279_k> field7510_A;

	[CompilerGenerated]
	private static Action<Type1279_k> field7511_a;

	[CompilerGenerated]
	private static Action<Type1279_k> field7512_B;

	[CompilerGenerated]
	private static Action<Type1279_k, string> field7513_A;

	[CompilerGenerated]
	private static Action<string, string> field7514_A;

	[CompilerGenerated]
	private static Action<Type863_A> field7515_A;

	[CompilerGenerated]
	private static Action<Type863_A> field7516_a;

	[CompilerGenerated]
	private static Action<Type863_A, Type1284_m> field7517_A;

	[CompilerGenerated]
	private static Action<string> field7518_B;

	[CompilerGenerated]
	private static Action<string> field7519_b;

	[CompilerGenerated]
	private static Action<string, ToastKind, string> field7520_A;

	[CompilerGenerated]
	private static Action field7521_A;

	[CompilerGenerated]
	private static Action field7522_a;

	[CompilerGenerated]
	private static Action field7523_B;

	[CompilerGenerated]
	private static Action<string> field7524_C;

	[CompilerGenerated]
	private static Action field7525_b;

	[CompilerGenerated]
	private static Action field7526_C;

	[CompilerGenerated]
	private static Action field7527_c;

	[CompilerGenerated]
	private static Action field7528_D;

	[CompilerGenerated]
	private static Action field7529_d;

	[CompilerGenerated]
	private static Action field7530_E;

	[CompilerGenerated]
	private static Action field7531_e;

	[CompilerGenerated]
	private static Action<string> field7532_c;

	[CompilerGenerated]
	private static Action field7533_F;

	[CompilerGenerated]
	private static Action field7534_f;

	[CompilerGenerated]
	private static Action field7535_G;

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<long, long, string> P_0)
	{
		Action<long, long, string> action = field7498_A;
		Action<long, long, string> action2;
		do
		{
			action2 = action;
			Action<long, long, string> value = (Action<long, long, string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7498_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<long, long, string> P_0)
	{
		Action<long, long, string> action = field7498_A;
		Action<long, long, string> action2;
		do
		{
			action2 = action;
			Action<long, long, string> value = (Action<long, long, string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7498_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<float, float> P_0)
	{
		Action<float, float> action = field7499_A;
		Action<float, float> action2;
		do
		{
			action2 = action;
			Action<float, float> value = (Action<float, float>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7499_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<float, float> P_0)
	{
		Action<float, float> action = field7499_A;
		Action<float, float> action2;
		do
		{
			action2 = action;
			Action<float, float> value = (Action<float, float>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7499_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<int, int> P_0)
	{
		Action<int, int> action = field7500_A;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7500_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<int, int> P_0)
	{
		Action<int, int> action = field7500_A;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7500_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<int> P_0)
	{
		Action<int> action = field7501_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7501_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<int> P_0)
	{
		Action<int> action = field7501_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7501_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<string> P_0)
	{
		Action<string> action = field7502_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7502_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<string> P_0)
	{
		Action<string> action = field7502_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7502_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action<string> P_0)
	{
		Action<string> action = field7503_a;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7503_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action<string> P_0)
	{
		Action<string> action = field7503_a;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7503_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<string, int> P_0)
	{
		Action<string, int> action = field7504_A;
		Action<string, int> action2;
		do
		{
			action2 = action;
			Action<string, int> value = (Action<string, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7504_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<string, int> P_0)
	{
		Action<string, int> action = field7504_A;
		Action<string, int> action2;
		do
		{
			action2 = action;
			Action<string, int> value = (Action<string, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7504_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action<int> P_0)
	{
		Action<int> action = field7505_a;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7505_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action<int> P_0)
	{
		Action<int> action = field7505_a;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7505_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<Type866_B> P_0)
	{
		Action<Type866_B> action = field7506_A;
		Action<Type866_B> action2;
		do
		{
			action2 = action;
			Action<Type866_B> value = (Action<Type866_B>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7506_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<Type866_B> P_0)
	{
		Action<Type866_B> action = field7506_A;
		Action<Type866_B> action2;
		do
		{
			action2 = action;
			Action<Type866_B> value = (Action<Type866_B>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7506_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<float> P_0)
	{
		Action<float> action = field7507_A;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7507_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<float> P_0)
	{
		Action<float> action = field7507_A;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7507_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action<float> P_0)
	{
		Action<float> action = field7508_a;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7508_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action<float> P_0)
	{
		Action<float> action = field7508_a;
		Action<float> action2;
		do
		{
			action2 = action;
			Action<float> value = (Action<float>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7508_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<bool> P_0)
	{
		Action<bool> action = field7509_A;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7509_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<bool> P_0)
	{
		Action<bool> action = field7509_A;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7509_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7510_A;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7510_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7510_A;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7510_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7511_a;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7511_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7511_a;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7511_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void C(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7512_B;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7512_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void c(Action<Type1279_k> P_0)
	{
		Action<Type1279_k> action = field7512_B;
		Action<Type1279_k> action2;
		do
		{
			action2 = action;
			Action<Type1279_k> value = (Action<Type1279_k>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7512_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<Type1279_k, string> P_0)
	{
		Action<Type1279_k, string> action = field7513_A;
		Action<Type1279_k, string> action2;
		do
		{
			action2 = action;
			Action<Type1279_k, string> value = (Action<Type1279_k, string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7513_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<Type1279_k, string> P_0)
	{
		Action<Type1279_k, string> action = field7513_A;
		Action<Type1279_k, string> action2;
		do
		{
			action2 = action;
			Action<Type1279_k, string> value = (Action<Type1279_k, string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7513_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<string, string> P_0)
	{
		Action<string, string> action = field7514_A;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value = (Action<string, string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7514_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<string, string> P_0)
	{
		Action<string, string> action = field7514_A;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value = (Action<string, string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7514_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<Type863_A> P_0)
	{
		Action<Type863_A> action = field7515_A;
		Action<Type863_A> action2;
		do
		{
			action2 = action;
			Action<Type863_A> value = (Action<Type863_A>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7515_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<Type863_A> P_0)
	{
		Action<Type863_A> action = field7515_A;
		Action<Type863_A> action2;
		do
		{
			action2 = action;
			Action<Type863_A> value = (Action<Type863_A>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7515_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action<Type863_A> P_0)
	{
		Action<Type863_A> action = field7516_a;
		Action<Type863_A> action2;
		do
		{
			action2 = action;
			Action<Type863_A> value = (Action<Type863_A>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7516_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action<Type863_A> P_0)
	{
		Action<Type863_A> action = field7516_a;
		Action<Type863_A> action2;
		do
		{
			action2 = action;
			Action<Type863_A> value = (Action<Type863_A>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7516_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<Type863_A, Type1284_m> P_0)
	{
		Action<Type863_A, Type1284_m> action = field7517_A;
		Action<Type863_A, Type1284_m> action2;
		do
		{
			action2 = action;
			Action<Type863_A, Type1284_m> value = (Action<Type863_A, Type1284_m>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7517_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<Type863_A, Type1284_m> P_0)
	{
		Action<Type863_A, Type1284_m> action = field7517_A;
		Action<Type863_A, Type1284_m> action2;
		do
		{
			action2 = action;
			Action<Type863_A, Type1284_m> value = (Action<Type863_A, Type1284_m>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7517_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void C(Action<string> P_0)
	{
		Action<string> action = field7518_B;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7518_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void c(Action<string> P_0)
	{
		Action<string> action = field7518_B;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7518_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void D(Action<string> P_0)
	{
		Action<string> action = field7519_b;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7519_b, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void d(Action<string> P_0)
	{
		Action<string> action = field7519_b;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7519_b, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action<string, ToastKind, string> P_0)
	{
		Action<string, ToastKind, string> action = field7520_A;
		Action<string, ToastKind, string> action2;
		do
		{
			action2 = action;
			Action<string, ToastKind, string> value = (Action<string, ToastKind, string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7520_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action<string, ToastKind, string> P_0)
	{
		Action<string, ToastKind, string> action = field7520_A;
		Action<string, ToastKind, string> action2;
		do
		{
			action2 = action;
			Action<string, ToastKind, string> value = (Action<string, ToastKind, string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7520_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field7521_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7521_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field7521_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7521_A, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6280_A(long P_0, long P_1, string P_2)
	{
		Method6304_A(field7498_A, delegate(Action<long, long, string> action)
		{
			action(P_0, P_1, P_2);
		});
	}

	public static void Method6281_A(float P_0, float P_1)
	{
		Method6304_A(field7499_A, delegate(Action<float, float> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6282_A(int P_0, int P_1)
	{
		Method6304_A(field7500_A, delegate(Action<int, int> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6283_A(int P_0)
	{
		Method6304_A(field7501_A, delegate(Action<int> action)
		{
			action(P_0);
		});
	}

	public static void Method6284_A(string P_0)
	{
		Method6304_A(field7502_A, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	public static void Method6285_a(string P_0)
	{
		Method6304_A(field7503_a, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	public static void Method6286_A(string P_0, int P_1)
	{
		Method6304_A(field7504_A, delegate(Action<string, int> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6287_a(int P_0)
	{
		Method6304_A(field7505_a, delegate(Action<int> action)
		{
			action(P_0);
		});
	}

	public static void Method6288_A(Type866_B P_0)
	{
		Method6304_A(field7506_A, delegate(Action<Type866_B> action)
		{
			action(P_0);
		});
	}

	public static void Method6289_A(float P_0)
	{
		Method6304_A(field7507_A, delegate(Action<float> action)
		{
			action(P_0);
		});
	}

	public static void Method6290_a(float P_0)
	{
		Method6304_A(field7508_a, delegate(Action<float> action)
		{
			action(P_0);
		});
	}

	public static void Method6291_A(bool P_0)
	{
		Method6304_A(field7509_A, delegate(Action<bool> action)
		{
			action(P_0);
		});
	}

	public static void Method6292_A(Type1279_k P_0)
	{
		Method6304_A(field7510_A, delegate(Action<Type1279_k> action)
		{
			action(P_0);
		});
	}

	public static void Method6293_a(Type1279_k P_0)
	{
		Method6304_A(field7511_a, delegate(Action<Type1279_k> action)
		{
			action(P_0);
		});
	}

	public static void Method6294_B(Type1279_k P_0)
	{
		Method6304_A(field7512_B, delegate(Action<Type1279_k> action)
		{
			action(P_0);
		});
	}

	public static void Method6295_A(Type1279_k P_0, string P_1)
	{
		Method6304_A(field7513_A, delegate(Action<Type1279_k, string> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6296_A(string P_0, string P_1)
	{
		Method6304_A(field7514_A, delegate(Action<string, string> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6297_A(Type863_A P_0)
	{
		Method6304_A(field7515_A, delegate(Action<Type863_A> action)
		{
			action(P_0);
		});
	}

	public static void Method6298_a(Type863_A P_0)
	{
		Method6304_A(field7516_a, delegate(Action<Type863_A> action)
		{
			action(P_0);
		});
	}

	public static void Method6299_A(Type863_A P_0, Type1284_m P_1)
	{
		Method6304_A(field7517_A, delegate(Action<Type863_A, Type1284_m> action)
		{
			action(P_0, P_1);
		});
	}

	public static void Method6300_B(string P_0)
	{
		Method6304_A(field7518_B, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	public static void Method6301_b(string P_0)
	{
		Method6304_A(field7519_b, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	public static void Method6302_A(string P_0, ToastKind P_1 = ToastKind.Info, string P_2 = null)
	{
		Method6304_A(field7520_A, delegate(Action<string, ToastKind, string> action)
		{
			action(P_0, P_1, P_2);
		});
	}

	public static void Method6303_A()
	{
		Method6304_A(field7521_A, delegate(Action P_0)
		{
			P_0();
		});
	}

	public static void Method6304_A<A>(A P_0, Action<A> P_1) where A : Delegate
	{
		if (P_0 == null)
		{
			return;
		}
		Delegate[] invocationList = P_0.GetInvocationList();
		foreach (Delegate obj in invocationList)
		{
			try
			{
				if (!(obj.Target is GodotObject instance) || GodotObject.IsInstanceValid(instance))
				{
					P_1((A)obj);
				}
			}
			catch (Exception value)
			{
				GD.PushError($"[Events] handler {obj.Method.DeclaringType?.Name}.{obj.Method.Name} failed: {value}");
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void B(Action P_0)
	{
		Action action = field7522_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7522_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void b(Action P_0)
	{
		Action action = field7522_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7522_a, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6307_a()
	{
		Method6304_A(field7522_a, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void C(Action P_0)
	{
		Action action = field7523_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7523_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void c(Action P_0)
	{
		Action action = field7523_B;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7523_B, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void E(Action<string> P_0)
	{
		Action<string> action = field7524_C;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7524_C, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void e(Action<string> P_0)
	{
		Action<string> action = field7524_C;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7524_C, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6312_B()
	{
		Method6304_A(field7523_B, delegate(Action P_0)
		{
			P_0();
		});
	}

	public static void Method6313_C(string P_0)
	{
		Method6304_A(field7524_C, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void D(Action P_0)
	{
		Action action = field7525_b;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7525_b, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void d(Action P_0)
	{
		Action action = field7525_b;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7525_b, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6316_b()
	{
		Method6304_A(field7525_b, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void E(Action P_0)
	{
		Action action = field7526_C;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7526_C, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void e(Action P_0)
	{
		Action action = field7526_C;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7526_C, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6319_C()
	{
		Method6304_A(field7526_C, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void F(Action P_0)
	{
		Action action = field7527_c;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7527_c, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void f(Action P_0)
	{
		Action action = field7527_c;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7527_c, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6322_c()
	{
		Method6304_A(field7527_c, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void G(Action P_0)
	{
		Action action = field7528_D;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7528_D, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void g(Action P_0)
	{
		Action action = field7528_D;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7528_D, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6325_D()
	{
		Method6304_A(field7528_D, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void H(Action P_0)
	{
		Action action = field7529_d;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7529_d, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void h(Action P_0)
	{
		Action action = field7529_d;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7529_d, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6328_d()
	{
		Method6304_A(field7529_d, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void I(Action P_0)
	{
		Action action = field7530_E;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7530_E, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void i(Action P_0)
	{
		Action action = field7530_E;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7530_E, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6331_E()
	{
		Method6304_A(field7530_E, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void J(Action P_0)
	{
		Action action = field7531_e;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7531_e, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void j(Action P_0)
	{
		Action action = field7531_e;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7531_e, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6334_e()
	{
		Method6304_A(field7531_e, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void F(Action<string> P_0)
	{
		Action<string> action = field7532_c;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7532_c, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void f(Action<string> P_0)
	{
		Action<string> action = field7532_c;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7532_c, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6337_c(string P_0)
	{
		Method6304_A(field7532_c, delegate(Action<string> action)
		{
			action(P_0);
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void K(Action P_0)
	{
		Action action = field7533_F;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7533_F, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void k(Action P_0)
	{
		Action action = field7533_F;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7533_F, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6340_F()
	{
		Method6304_A(field7533_F, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void L(Action P_0)
	{
		Action action = field7534_f;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7534_f, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void l(Action P_0)
	{
		Action action = field7534_f;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7534_f, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6343_f()
	{
		Method6304_A(field7534_f, delegate(Action P_0)
		{
			P_0();
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void M(Action P_0)
	{
		Action action = field7535_G;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7535_G, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void m(Action P_0)
	{
		Action action = field7535_G;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7535_G, value, action2);
		}
		while ((object)action != action2);
	}

	public static void Method6346_G()
	{
		Method6304_A(field7535_G, delegate(Action P_0)
		{
			P_0();
		});
	}
}
