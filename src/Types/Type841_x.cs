using System;
using System.Runtime.CompilerServices;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_c;
using Recovered_d;

namespace Recovered_a;

public static class Type841_x
{
	[CompilerGenerated]
	private static GameRoot field7585_A;

	[CompilerGenerated]
	private static Type867_b field7586_A;

	[CompilerGenerated]
	private static Type1218_G field7587_A;

	[CompilerGenerated]
	private static AudioManager field7588_A;

	[CompilerGenerated]
	private static Type1039_U field7589_A;

	[CompilerGenerated]
	private static ShopScene field7590_A;

	[CompilerGenerated]
	private static ShopScene field7591_a;

	[CompilerGenerated]
	private static BenchScene field7592_A;

	[CompilerGenerated]
	private static TearScene field7593_A;

	public static readonly Random field7594_A = new Random();

	public static GameRoot Root
	{
		[CompilerGenerated]
		get
		{
			return field7585_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7585_A = value;
		}
	}

	public static Type867_b State
	{
		[CompilerGenerated]
		get
		{
			return field7586_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7586_A = value;
		}
	}

	public static Type1218_G Sim
	{
		[CompilerGenerated]
		get
		{
			return field7587_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7587_A = value;
		}
	}

	public static AudioManager Audio
	{
		[CompilerGenerated]
		get
		{
			return field7588_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7588_A = value;
		}
	}

	public static Type1039_U Settings
	{
		[CompilerGenerated]
		get
		{
			return field7589_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7589_A = value;
		}
	}

	public static ShopScene Shop
	{
		[CompilerGenerated]
		get
		{
			return field7590_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7590_A = value;
		}
	}

	public static ShopScene Loft
	{
		[CompilerGenerated]
		get
		{
			return field7591_a;
		}
		[CompilerGenerated]
		internal set
		{
			field7591_a = value;
		}
	}

	public static BenchScene Bench
	{
		[CompilerGenerated]
		get
		{
			return field7592_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7592_A = value;
		}
	}

	public static TearScene Tear
	{
		[CompilerGenerated]
		get
		{
			return field7593_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7593_A = value;
		}
	}

	public static bool InGame
	{
		get
		{
			if (State != null)
			{
				return Sim != null;
			}
			return false;
		}
	}
}
