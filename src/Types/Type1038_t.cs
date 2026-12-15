using System;
using System.Text;
using Godot;

namespace Recovered_B;

public static class Type1038_t
{
	private const string field10948_A = "SJE1:";

	private const string field10949_a = "SJE2:";

	private const int field10950_A = 16;

	private const int field10951_a = 32;

	private const int field10952_B = 16777216;

	public static readonly bool field10953_A = false;

	public static readonly bool field10954_a = false;

	private static readonly string[] field10955_A = new string[8] { "NEStenFBI", "6kRkwUGgQ", "aCP5bPzeu", "VH6lRZzWr", "HscLKV622", "zSpdQJtpg", "kSnFXLzbc", "b" };

	private static byte[] field10956_A;

	private static byte[] field10957_a;

	private static void Method9846_A()
	{
		if (field10956_A != null)
		{
			return;
		}
		string text = string.Concat(field10955_A);
		if (field10954_a)
		{
			string uniqueId = OS.GetUniqueId();
			if (!string.IsNullOrEmpty(uniqueId))
			{
				text = text + "|" + uniqueId;
			}
		}
		field10957_a = Method9847_A(Encoding.UTF8.GetBytes(text + "::mac"));
		field10956_A = Method9847_A(Encoding.UTF8.GetBytes(text + "::enc"));
	}

	private static byte[] Method9847_A(byte[] P_0)
	{
		using HashingContext hashingContext = new HashingContext();
		hashingContext.Start(HashingContext.HashType.Sha256);
		hashingContext.Update(P_0);
		return hashingContext.Finish();
	}

	public static bool Method9848_A(string P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.StartsWith("SJE1:", StringComparison.Ordinal))
			{
				return P_0.StartsWith("SJE2:", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static string Method9849_a(string P_0)
	{
		Method9846_A();
		using Crypto crypto = new Crypto();
		return Convert.ToBase64String(crypto.HmacDigest(HashingContext.HashType.Sha256, field10957_a, Encoding.UTF8.GetBytes("tag:" + P_0)), 0, 12).Replace('+', '-').Replace('/', '_');
	}

	public static string Method9850_B(string P_0)
	{
		return "SJE1:" + Convert.ToBase64String(Method9854_B(Encoding.UTF8.GetBytes(P_0 ?? "")));
	}

	public static byte[] Method9851_b(string P_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(P_0 ?? "");
		byte[] array = ((bytes.Length == 0) ? Array.Empty<byte>() : bytes.Compress(FileAccess.CompressionMode.Deflate));
		if (bytes.Length != 0 && (array == null || array.Length == 0))
		{
			throw new Exception("the save could not be compressed");
		}
		byte[] array2 = new byte[4 + array.Length];
		array2[0] = (byte)bytes.Length;
		array2[1] = (byte)(bytes.Length >> 8);
		array2[2] = (byte)(bytes.Length >> 16);
		array2[3] = (byte)(bytes.Length >> 24);
		Buffer.BlockCopy(array, 0, array2, 4, array.Length);
		return Method9854_B(array2);
	}

	public static string Method9852_a(byte[] P_0)
	{
		return "SJE2:" + Convert.ToBase64String(P_0 ?? Array.Empty<byte>());
	}

	public static bool Method9853_A(byte[] P_0, out string P_1)
	{
		P_1 = null;
		try
		{
			byte[] array = Method9855_b(P_0);
			if (array == null || array.Length < 4)
			{
				return false;
			}
			int num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
			if (num < 0 || num > 16777216)
			{
				return false;
			}
			if (num == 0)
			{
				P_1 = "";
				return array.Length == 4;
			}
			byte[] array2 = new byte[array.Length - 4];
			Buffer.BlockCopy(array, 4, array2, 0, array2.Length);
			byte[] array3 = array2.Decompress(num, FileAccess.CompressionMode.Deflate);
			if (array3 == null || array3.Length != num)
			{
				return false;
			}
			P_1 = Encoding.UTF8.GetString(array3);
			return true;
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Save] cannot read the compact save: " + ex.Message);
			return false;
		}
	}

	private static byte[] Method9854_B(byte[] P_0)
	{
		Method9846_A();
		int num = 16 - P_0.Length % 16;
		byte[] array = new byte[P_0.Length + num];
		Buffer.BlockCopy(P_0, 0, array, 0, P_0.Length);
		for (int i = P_0.Length; i < array.Length; i++)
		{
			array[i] = (byte)num;
		}
		using Crypto crypto = new Crypto();
		byte[] array2 = crypto.GenerateRandomBytes(16);
		byte[] array3;
		using (AesContext aesContext = new AesContext())
		{
			Error error = aesContext.Start(AesContext.Mode.CbcEncrypt, field10956_A, array2);
			if (error != Error.Ok)
			{
				throw new Exception("AES start failed: " + error);
			}
			array3 = aesContext.Update(array);
			aesContext.Finish();
		}
		byte[] array4 = Method9857_A(array2, array3);
		byte[] array5 = crypto.HmacDigest(HashingContext.HashType.Sha256, field10957_a, array4);
		return Method9857_A(array4, array5);
	}

	private static byte[] Method9855_b(byte[] P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		Method9846_A();
		int num = P_0.Length - 16 - 32;
		if (num < 16 || num % 16 != 0)
		{
			return null;
		}
		byte[] array = new byte[16 + num];
		byte[] array2 = new byte[32];
		Buffer.BlockCopy(P_0, 0, array, 0, array.Length);
		Buffer.BlockCopy(P_0, array.Length, array2, 0, 32);
		using Crypto crypto = new Crypto();
		byte[] received = crypto.HmacDigest(HashingContext.HashType.Sha256, field10957_a, array);
		if (!crypto.ConstantTimeCompare(array2, received))
		{
			GD.PushWarning("[Save] the signature of the save does not match: the file was changed, it is not loaded");
			return null;
		}
		byte[] array3 = new byte[16];
		byte[] array4 = new byte[num];
		Buffer.BlockCopy(array, 0, array3, 0, 16);
		Buffer.BlockCopy(array, 16, array4, 0, num);
		byte[] array5;
		using (AesContext aesContext = new AesContext())
		{
			if (aesContext.Start(AesContext.Mode.CbcDecrypt, field10956_A, array3) != Error.Ok)
			{
				return null;
			}
			array5 = aesContext.Update(array4);
			aesContext.Finish();
		}
		int num2 = array5[^1];
		if (num2 < 1 || num2 > 16 || num2 > array5.Length)
		{
			return null;
		}
		byte[] array6 = new byte[array5.Length - num2];
		Buffer.BlockCopy(array5, 0, array6, 0, array6.Length);
		return array6;
	}

	public static bool Method9856_A(string P_0, out string P_1)
	{
		P_1 = null;
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		bool flag = P_0.StartsWith("SJE2:", StringComparison.Ordinal);
		if (!flag && !P_0.StartsWith("SJE1:", StringComparison.Ordinal))
		{
			if (!field10953_A || !P_0.TrimStart().StartsWith("{"))
			{
				return false;
			}
			P_1 = P_0;
			return true;
		}
		try
		{
			byte[] array = Convert.FromBase64String(P_0.Substring("SJE1:".Length).Trim());
			if (flag)
			{
				return Method9853_A(array, out P_1);
			}
			byte[] array2 = Method9855_b(array);
			if (array2 == null)
			{
				return false;
			}
			P_1 = Encoding.UTF8.GetString(array2);
			return true;
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Save] cannot read the save: " + ex.Message);
			return false;
		}
	}

	private static byte[] Method9857_A(byte[] P_0, byte[] P_1)
	{
		byte[] array = new byte[P_0.Length + P_1.Length];
		Buffer.BlockCopy(P_0, 0, array, 0, P_0.Length);
		Buffer.BlockCopy(P_1, 0, array, P_0.Length, P_1.Length);
		return array;
	}
}
