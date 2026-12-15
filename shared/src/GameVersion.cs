using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ServisJaya.Shared;

public readonly struct GameVersion : IComparable<GameVersion>, IEquatable<GameVersion>
{
	private const int MaxPart = 999999;

	public int Major { get; }

	public int Minor { get; }

	public int Patch { get; }

	public int Revision { get; }

	public GameVersion(int major, int minor = 0, int patch = 0, int revision = 0)
	{
		Major = major;
		Minor = minor;
		Patch = patch;
		Revision = revision;
	}

	public static bool TryParse(string? text, out GameVersion version)
	{
		version = default;
		if (string.IsNullOrEmpty(text) || text.Length > 32)
		{
			return false;
		}
		Span<int> span = stackalloc int[4];
		int num = 0;
		ReadOnlySpan<char> readOnlySpan = text;
		while (true)
		{
			if (num == 4)
			{
				return false;
			}
			int num2 = readOnlySpan.IndexOf('.');
			ReadOnlySpan<char> readOnlySpan2 = ((num2 < 0) ? readOnlySpan : readOnlySpan.Slice(0, num2));
			int length = readOnlySpan2.Length;
			if ((length > 6 || length == 0) ? true : false)
			{
				return false;
			}
			ReadOnlySpan<char> readOnlySpan3 = readOnlySpan2;
			for (int i = 0; i < readOnlySpan3.Length; i++)
			{
				char c = readOnlySpan3[i];
				if ((c < '0' || c > '9') ? true : false)
				{
					return false;
				}
			}
			int num3 = int.Parse(readOnlySpan2, NumberStyles.None, CultureInfo.InvariantCulture);
			if (num3 > 999999)
			{
				return false;
			}
			span[num++] = num3;
			if (num2 < 0)
			{
				break;
			}
			readOnlySpan = readOnlySpan.Slice(num2 + 1);
		}
		version = new GameVersion(span[0], span[1], span[2], span[3]);
		return true;
	}

	public int CompareTo(GameVersion other)
	{
		int num = Major.CompareTo(other.Major);
		if (num != 0)
		{
			return num;
		}
		num = Minor.CompareTo(other.Minor);
		if (num != 0)
		{
			return num;
		}
		num = Patch.CompareTo(other.Patch);
		return (num != 0) ? num : Revision.CompareTo(other.Revision);
	}

	public bool Equals(GameVersion other)
	{
		return CompareTo(other) == 0;
	}

	public override bool Equals(object? obj)
	{
		return obj is GameVersion other && Equals(other);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Major, Minor, Patch, Revision);
	}

	public override string ToString()
	{
		string result;
		if (Revision == 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
			handler.AppendFormatted(Major);
			handler.AppendLiteral(".");
			handler.AppendFormatted(Minor);
			handler.AppendLiteral(".");
			handler.AppendFormatted(Patch);
			result = string.Create(provider, ref handler);
		}
		else
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(3, 4, invariantCulture);
			handler2.AppendFormatted(Major);
			handler2.AppendLiteral(".");
			handler2.AppendFormatted(Minor);
			handler2.AppendLiteral(".");
			handler2.AppendFormatted(Patch);
			handler2.AppendLiteral(".");
			handler2.AppendFormatted(Revision);
			result = string.Create(provider2, ref handler2);
		}
		return result;
	}

	public static bool operator <(GameVersion a, GameVersion b)
	{
		return a.CompareTo(b) < 0;
	}

	public static bool operator >(GameVersion a, GameVersion b)
	{
		return a.CompareTo(b) > 0;
	}

	public static bool operator <=(GameVersion a, GameVersion b)
	{
		return a.CompareTo(b) <= 0;
	}

	public static bool operator >=(GameVersion a, GameVersion b)
	{
		return a.CompareTo(b) >= 0;
	}

	public static bool operator ==(GameVersion a, GameVersion b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(GameVersion a, GameVersion b)
	{
		return !a.Equals(b);
	}
}
