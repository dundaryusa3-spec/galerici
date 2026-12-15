using System.Security.Cryptography;
using System.Text;
using Godot;

namespace Recovered_B;

public static class Type872_D
{
	public const string field7947_A = "plakat";

	public const string field7948_a = "plakat_sobat";

	public const string field7949_B = "BCDFGHJKLMNPQRSTVWXZ";

	public const int field7950_A = 6;

	private static uint Method6868_A(byte[] P_0)
	{
		return (uint)((P_0[0] << 24) | (P_0[1] << 16) | (P_0[2] << 8) | P_0[3]);
	}

	public static string Method6869_A(int P_0, int P_1, int P_2, long P_3)
	{
		using HashingContext hashingContext = new HashingContext();
		hashingContext.Start(HashingContext.HashType.Sha256);
		hashingContext.Update(Encoding.UTF8.GetBytes($"{P_0}|{P_1}|{P_2}|{P_3}"));
		return (Method6868_A(hashingContext.Finish()) % 1000000000).ToString("D9");
	}

	public static string Method6870_A(string P_0 = null)
	{
		string text;
		do
		{
			char[] array = new char[6];
			for (int i = 0; i < 6; i++)
			{
				array[i] = "BCDFGHJKLMNPQRSTVWXZ"[System.Security.Cryptography.RandomNumberGenerator.GetInt32("BCDFGHJKLMNPQRSTVWXZ".Length)];
			}
			text = new string(array);
		}
		while (!(text != P_0));
		return text;
	}

	public static string Method6871_a(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = (P_0 ?? "").ToUpperInvariant();
		foreach (char value in text)
		{
			if ("BCDFGHJKLMNPQRSTVWXZ".IndexOf(value) >= 0)
			{
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString();
	}

	private static string Method6872_B(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = P_0 ?? "";
		foreach (char c in text)
		{
			if (c >= '0' && c <= '9')
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string Method6873_b(string P_0)
	{
		string text = Method6872_B(P_0);
		if (text.Length != 9)
		{
			return text;
		}
		return text.Substring(0, 3) + " " + text.Substring(3, 3) + " " + text.Substring(6, 3);
	}
}
