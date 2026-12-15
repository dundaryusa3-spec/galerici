using System.Runtime.CompilerServices;

namespace Recovered_c;

public sealed class Type1337_G
{
	[CompilerGenerated]
	private readonly string field13125_A;

	[CompilerGenerated]
	private readonly string field13126_a;

	[CompilerGenerated]
	private readonly long field13127_A;

	[CompilerGenerated]
	private readonly long field13128_a;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field13125_A;
		}
		[CompilerGenerated]
		init
		{
			field13125_A = value;
		}
	}

	public string Quota
	{
		[CompilerGenerated]
		get
		{
			return field13126_a;
		}
		[CompilerGenerated]
		init
		{
			field13126_a = value;
		}
	}

	public long Price
	{
		[CompilerGenerated]
		get
		{
			return field13127_A;
		}
		[CompilerGenerated]
		init
		{
			field13127_A = value;
		}
	}

	public long Cost
	{
		[CompilerGenerated]
		get
		{
			return field13128_a;
		}
		[CompilerGenerated]
		init
		{
			field13128_a = value;
		}
	}

	public long Profit => Price - Cost;
}
