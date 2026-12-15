using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Godot;
using Recovered_C;

namespace Recovered_B;

public static class Type870_c
{

	public const string field7934_A = "id";

	public const string field7935_a = "en";

	public const bool field7936_A = true;

	[CompilerGenerated]
	private static string field7937_B = "id";

	public static string field7938_b;

	public static bool field7939_a;

	public static bool field7940_B;

	private static Dictionary<string, string> field7941_A;

	private static readonly HashSet<string> field7942_A = new HashSet<string>();

	public static bool field7943_b;

	private static readonly Regex field7944_A = new Regex("(\\d[\\d.,]*) ([A-Za-z]+)\\(s\\)");

	public static bool Offered => true;

	public static string Current
	{
		[CompilerGenerated]
		get
		{
			return field7937_B;
		}
		[CompilerGenerated]
		private set
		{
			field7937_B = value;
		}
	}

	public static bool English => Current == "en";

	public static IReadOnlyCollection<string> Missing => field7942_A;

	public static void Method6847_A(string P_0)
	{
		if (P_0.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
		{
			field7938_b = Method6848_a(P_0.Substring(7));
		}
		else if (string.Equals(P_0, "--langcheck", StringComparison.OrdinalIgnoreCase))
		{
			field7939_a = (field7940_B = true);
		}
	}

	private static string Method6848_a(string P_0)
	{
		P_0 = (P_0 ?? "").Trim().ToLowerInvariant();
		if (!(P_0 == "en"))
		{
			if (!(P_0 == "id"))
			{
				return null;
			}
			return "id";
		}
		return "en";
	}

	public static void Method6849_A(Type1039_U P_0)
	{
		string text = field7938_b;
		if (text == null && !Type1045_v.Active)
		{
			text = Method6848_a(P_0?.Language);
			if (text == null || (P_0 != null && !P_0.LanguageAsked))
			{
				bool flag = Method6850_A();
				if (text == null)
				{
					text = (flag ? "id" : Method6851_a());
				}
				if (P_0 != null)
				{
					P_0.Language = text;
					if (flag)
					{
						P_0.LanguageAsked = true;
					}
					else if (!P_0.LanguageAsked)
					{
						field7943_b = true;
						GD.Print("[Lang] first start without a shop: '" + text + "' for now, the title screen asks");
					}
					P_0.Method9903_B();
				}
			}
		}
		Current = text ?? "id";
	}

	private static bool Method6850_A()
	{
		try
		{
			for (int i = 1; i <= 3; i++)
			{
				if (Type1041_u.Method9924_c(i))
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
			return true;
		}
		return false;
	}

	public static string Method6851_a()
	{
		try
		{
			return Method6852_A(OS.GetLocaleLanguage(), OS.GetLocale());
		}
		catch (Exception)
		{
			return "id";
		}
	}

	public static string Method6852_A(string P_0, string P_1)
	{
		if (P_0 == "id" || P_0 == "in")
		{
			return "id";
		}
		string[] array = (P_1 ?? "").Replace("-", "_").Split("_");
		for (int i = 1; i < array.Length; i++)
		{
			if (array[i].Equals("ID", StringComparison.OrdinalIgnoreCase))
			{
				return "id";
			}
		}
		return "en";
	}

	public static void Method6853_B(string P_0)
	{
		Current = Method6848_a(P_0) ?? "id";
	}

	public static string Method6855_b(string P_0)
	{
		return Method6857_c(Method6856_C(P_0));
	}

	private static string Method6856_C(string P_0)
	{
		if (Current == "id" || string.IsNullOrEmpty(P_0))
		{
			return P_0;
		}
		if (field7941_A == null)
		{
			field7941_A = Method6863_B();
		}
		if (field7941_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (!field7939_a)
		{
			return P_0;
		}
		if (field7942_A.Add(P_0))
		{
			GD.Print("[Lang] no English: " + P_0.Replace("\n", "\\n"));
		}
		return "~" + P_0;
	}

	private static string Method6857_c(string P_0)
	{
		if (!(Current != "en") && P_0 != null && P_0.Contains("(s)"))
		{
			return field7944_A.Replace(P_0, (Match match) => match.Groups[1].Value + " " + match.Groups[2].Value + ((match.Groups[1].Value == "1") ? "" : "s")).Replace("(s)", "s");
		}
		return P_0;
	}

	public static List<string> Method6858_D(string P_0)
	{
		List<string> list = new List<string>();
		if (Current != "en" || string.IsNullOrEmpty(P_0))
		{
			return list;
		}
		if (field7941_A == null)
		{
			field7941_A = Method6863_B();
		}
		if (field7941_A.TryGetValue(P_0, out var value))
		{
			list.Add(value);
		}
		string text = "] " + P_0;
		foreach (KeyValuePair<string, string> item in field7941_A)
		{
			if (item.Key.Length > text.Length && item.Key[0] == '[' && item.Key.EndsWith(text, StringComparison.Ordinal) && !list.Contains(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public static string Method6859_A(string P_0, params object[] args)
	{
		try
		{
			return Method6857_c(string.Format(CultureInfo.InvariantCulture, Method6856_C(P_0), args));
		}
		catch (FormatException)
		{
			GD.PushWarning("[Lang] bad pattern: " + P_0);
			return P_0;
		}
	}

	public static string Method6860_d(string P_0)
	{
		return P_0;
	}

	public static string Method6861_a(string P_0, string P_1)
	{
		if (Current == "id" || string.IsNullOrEmpty(P_1))
		{
			return P_1;
		}
		if (field7941_A == null)
		{
			field7941_A = Method6863_B();
		}
		if (!field7941_A.TryGetValue("[" + P_0 + "] " + P_1, out var value))
		{
			return Method6855_b(P_1);
		}
		return value;
	}

	public static bool Method6862_E(string P_0)
	{
		if (field7941_A == null)
		{
			field7941_A = Method6863_B();
		}
		return field7941_A.ContainsKey(P_0);
	}

	private static Dictionary<string, string> Method6863_B()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		(string, string)[][] tables = Type1209_c.Tables;
		foreach ((string, string)[] array in tables)
		{
			for (int j = 0; j < array.Length; j++)
			{
				var (text, text2) = array[j];
				if (dictionary.TryGetValue(text, out var value) && value != text2)
				{
					GD.PushWarning($"[Lang] two translations of \"{text}\": \"{value}\" / \"{text2}\"");
				}
				dictionary[text] = text2;
			}
		}
		return dictionary;
	}
}
