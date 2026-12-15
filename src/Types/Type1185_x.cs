using System;
using System.Runtime.CompilerServices;
using ServisJaya;

namespace Recovered_b;

public sealed class Type1185_x
{
	[CompilerGenerated]
	private readonly string field11978_A;

	[CompilerGenerated]
	private readonly TearKind field11979_A;

	[CompilerGenerated]
	private readonly string field11980_a;

	[CompilerGenerated]
	private readonly TearFace field11981_A = TearFace.Back;

	[CompilerGenerated]
	private readonly string[] field11982_A = Array.Empty<string>();

	[CompilerGenerated]
	private readonly string field11983_B;

	[CompilerGenerated]
	private readonly string field11984_b;

	[CompilerGenerated]
	private readonly string field11985_C;

	[CompilerGenerated]
	private readonly bool field11986_A;

	[CompilerGenerated]
	private readonly bool field11987_a;

	[CompilerGenerated]
	private readonly int field11988_A;

	[CompilerGenerated]
	private readonly float field11989_A;

	public string Node
	{
		[CompilerGenerated]
		get
		{
			return field11978_A;
		}
		[CompilerGenerated]
		init
		{
			field11978_A = value;
		}
	}

	public TearKind Kind
	{
		[CompilerGenerated]
		get
		{
			return field11979_A;
		}
		[CompilerGenerated]
		init
		{
			field11979_A = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field11980_a;
		}
		[CompilerGenerated]
		init
		{
			field11980_a = value;
		}
	}

	public TearFace Face
	{
		[CompilerGenerated]
		get
		{
			return field11981_A;
		}
		[CompilerGenerated]
		init
		{
			field11981_A = value;
		}
	}

	public string[] Under
	{
		[CompilerGenerated]
		get
		{
			return field11982_A;
		}
		[CompilerGenerated]
		init
		{
			field11982_A = value;
		}
	}

	public string Swap
	{
		[CompilerGenerated]
		get
		{
			return field11983_B;
		}
		[CompilerGenerated]
		init
		{
			field11983_B = value;
		}
	}

	public string Part
	{
		[CompilerGenerated]
		get
		{
			return field11984_b;
		}
		[CompilerGenerated]
		init
		{
			field11984_b = value;
		}
	}

	public string Layer
	{
		[CompilerGenerated]
		get
		{
			return field11985_C;
		}
		[CompilerGenerated]
		init
		{
			field11985_C = value;
		}
	}

	public bool Power
	{
		[CompilerGenerated]
		get
		{
			return field11986_A;
		}
		[CompilerGenerated]
		init
		{
			field11986_A = value;
		}
	}

	public bool Polar
	{
		[CompilerGenerated]
		get
		{
			return field11987_a;
		}
		[CompilerGenerated]
		init
		{
			field11987_a = value;
		}
	}

	public int Legs
	{
		[CompilerGenerated]
		get
		{
			return field11988_A;
		}
		[CompilerGenerated]
		init
		{
			field11988_A = value;
		}
	}

	public float LegPitch
	{
		[CompilerGenerated]
		get
		{
			return field11989_A;
		}
		[CompilerGenerated]
		init
		{
			field11989_A = value;
		}
	}

	public bool Stays
	{
		get
		{
			TearKind kind = Kind;
			if ((uint)(kind - 4) <= 2u)
			{
				return true;
			}
			return false;
		}
	}
}
