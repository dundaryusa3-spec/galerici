using System;
using System.Runtime.CompilerServices;

namespace Recovered_b;

public sealed class Type1101_H
{
	[CompilerGenerated]
	private readonly string field11531_A;

	[CompilerGenerated]
	private readonly string field11532_a;

	[CompilerGenerated]
	private readonly string field11533_B;

	[CompilerGenerated]
	private readonly string field11534_b;

	[CompilerGenerated]
	private readonly string field11535_C;

	[CompilerGenerated]
	private readonly int field11536_A;

	[CompilerGenerated]
	private readonly int[] field11537_A = Array.Empty<int>();

	[CompilerGenerated]
	private readonly float[] field11538_A;

	[CompilerGenerated]
	private readonly int[] field11539_a = Array.Empty<int>();

	[CompilerGenerated]
	private readonly bool field11540_A;

	[CompilerGenerated]
	private readonly float field11541_A = 1f;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field11531_A;
		}
		[CompilerGenerated]
		init
		{
			field11531_A = value;
		}
	}

	public string Symptom
	{
		[CompilerGenerated]
		get
		{
			return field11532_a;
		}
		[CompilerGenerated]
		init
		{
			field11532_a = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field11533_B;
		}
		[CompilerGenerated]
		init
		{
			field11533_B = value;
		}
	}

	public string Finding
	{
		[CompilerGenerated]
		get
		{
			return field11534_b;
		}
		[CompilerGenerated]
		init
		{
			field11534_b = value;
		}
	}

	public string Target
	{
		[CompilerGenerated]
		get
		{
			return field11535_C;
		}
		[CompilerGenerated]
		init
		{
			field11535_C = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return field11536_A;
		}
		[CompilerGenerated]
		init
		{
			field11536_A = value;
		}
	}

	public int[] Pads
	{
		[CompilerGenerated]
		get
		{
			return field11537_A;
		}
		[CompilerGenerated]
		init
		{
			field11537_A = value;
		}
	}

	public float[] Tp
	{
		[CompilerGenerated]
		get
		{
			return field11538_A;
		}
		[CompilerGenerated]
		init
		{
			field11538_A = value;
		}
	}

	public int[] Unsteady
	{
		[CompilerGenerated]
		get
		{
			return field11539_a;
		}
		[CompilerGenerated]
		init
		{
			field11539_a = value;
		}
	}

	public bool Scorched
	{
		[CompilerGenerated]
		get
		{
			return field11540_A;
		}
		[CompilerGenerated]
		init
		{
			field11540_A = value;
		}
	}

	public float Weight
	{
		[CompilerGenerated]
		get
		{
			return field11541_A;
		}
		[CompilerGenerated]
		init
		{
			field11541_A = value;
		}
	}

	public string Node
	{
		get
		{
			string target = Target;
			if ((!(target == "Pad") && !(target == "Dust")) || 1 == 0)
			{
				return $"{Target}_{Index}";
			}
			return null;
		}
	}
}
