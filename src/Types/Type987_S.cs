using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type987_S
{
	[CompilerGenerated]
	private int field8741_A;

	[CompilerGenerated]
	private long field8742_A;

	[CompilerGenerated]
	private long field8743_a;

	[CompilerGenerated]
	private int field8744_a;

	[CompilerGenerated]
	private int field8745_B;

	[CompilerGenerated]
	private string field8746_A = "";

	public const int field8747_b = 100;

	public int Prop1419_D
	{
		[CompilerGenerated]
		get
		{
			return field8741_A;
		}
		[CompilerGenerated]
		set
		{
			field8741_A = value;
		}
	}

	public long Prop1420_N
	{
		[CompilerGenerated]
		get
		{
			return field8742_A;
		}
		[CompilerGenerated]
		set
		{
			field8742_A = value;
		}
	}

	public long Prop1421_P
	{
		[CompilerGenerated]
		get
		{
			return field8743_a;
		}
		[CompilerGenerated]
		set
		{
			field8743_a = value;
		}
	}

	public int Prop1422_H
	{
		[CompilerGenerated]
		get
		{
			return field8744_a;
		}
		[CompilerGenerated]
		set
		{
			field8744_a = value;
		}
	}

	public int Prop1423_F
	{
		[CompilerGenerated]
		get
		{
			return field8745_B;
		}
		[CompilerGenerated]
		set
		{
			field8745_B = value;
		}
	}

	public string Prop1424_J
	{
		[CompilerGenerated]
		get
		{
			return field8746_A;
		}
		[CompilerGenerated]
		set
		{
			field8746_A = value;
		}
	}

	[JsonIgnore]
	public int JobCount => (Prop1424_J?.Length ?? 0) / 4;

	public static float Method7777_A(float P_0)
	{
		return MathF.Round(Math.Clamp(P_0, 0f, 5f) * 100f) / 100f;
	}

	public static string Method7778_A(int P_0, float P_1, bool P_2, bool P_3)
	{
		int num = (int)MathF.Round(Method7777_A(P_1) * 100f);
		int num2 = Math.Clamp(P_0, 1, 5);
		return ((num << 5) | (num2 << 2) | (P_2 ? 2 : 0) | (P_3 ? 1 : 0)).ToString("x4");
	}

	public IEnumerable<(int Difficulty, float Stars, bool Failed, bool Warranty)> Method7779_A()
	{
		string text = Prop1424_J ?? "";
		for (int i = 0; i + 4 <= text.Length; i += 4)
		{
			if (int.TryParse(text.AsSpan(i, 4), NumberStyles.HexNumber, null, out var result))
			{
				int num = (result >> 2) & 7;
				int num2 = result >> 5;
				if (num >= 1 && num <= 5 && num2 <= 500)
				{
					yield return (Difficulty: num, Stars: (float)num2 / 100f, Failed: (result & 2) != 0, Warranty: (result & 1) != 0);
				}
			}
		}
	}
}
