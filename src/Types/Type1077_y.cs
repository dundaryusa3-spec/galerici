using System;
using System.Globalization;
using Godot;

namespace Recovered_B;

public static class Type1077_y
{
	private static readonly CultureInfo field11200_A = new CultureInfo("id-ID");

	public static string Method10139_A(long P_0)
	{
		string text = Math.Abs(P_0).ToString("N0", field11200_A);
		return ((P_0 < 0) ? "-Rp " : "Rp ") + text;
	}

	public static string Method10140_a(long P_0)
	{
		return P_0.ToString("N0", Type870_c.English ? CultureInfo.InvariantCulture : field11200_A);
	}

	public static string Method10141_B(long P_0)
	{
		long num = Math.Abs(P_0);
		string text = ((P_0 < 0) ? "-" : "");
		CultureInfo cultureInfo = (Type870_c.English ? CultureInfo.InvariantCulture : field11200_A);
		if (num >= 1000000)
		{
			return text + Type870_c.Method6859_A("{0}jt", ((double)num / 1000000.0).ToString("0.##", cultureInfo));
		}
		if (num >= 1000)
		{
			return text + Type870_c.Method6859_A("{0}rb", ((double)num / 1000.0).ToString("0.#", cultureInfo));
		}
		return text + num.ToString(field11200_A);
	}

	public static string Method10142_b(long P_0)
	{
		return ((P_0 >= 0) ? "+" : "-") + "Rp " + Math.Abs(P_0).ToString("N0", field11200_A);
	}

	public static string Method10143_A(float P_0)
	{
		int num = Mathf.Clamp(Mathf.FloorToInt(P_0), 0, 1439);
		return $"{num / 60:00}:{num % 60:00}";
	}

	public static string Method10144_a(float P_0)
	{
		int num = Mathf.Max(0, Mathf.RoundToInt(P_0));
		if (num < 60)
		{
			return Type870_c.Method6859_A("{0} mnt", num);
		}
		if (num % 60 != 0)
		{
			return Type870_c.Method6859_A("{0} jam {1} mnt", num / 60, num % 60);
		}
		return Type870_c.Method6859_A("{0} jam", num / 60);
	}

	public static string Method10145_A(int P_0)
	{
		return "#" + P_0.ToString("000");
	}

	public static string Method10146_B(float P_0)
	{
		return Mathf.RoundToInt(Mathf.Clamp(P_0, 0f, 1f) * 100f) + "%";
	}

	public static string Method10147_A(double P_0)
	{
		if (P_0 >= 1000000.0)
		{
			return Method10148_a(P_0 / 1000000.0) + "M Ohm";
		}
		if (P_0 >= 1000.0)
		{
			return Method10148_a(P_0 / 1000.0) + "k Ohm";
		}
		return Method10148_a(P_0) + " Ohm";
	}

	private static string Method10148_a(double P_0)
	{
		return P_0.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
