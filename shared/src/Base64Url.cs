using System;

namespace ServisJaya.Shared;

public static class Base64Url
{
	public static string Encode(ReadOnlySpan<byte> bytes)
	{
		return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}

	public static bool TryDecode(string? text, out byte[] bytes)
	{
		bytes = Array.Empty<byte>();
		if (string.IsNullOrEmpty(text) || text.Length % 4 == 1)
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			bool flag;
			switch (text[i])
			{
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '_':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		string text2 = text.Replace('-', '+').Replace('_', '/');
		int num = text2.Length % 4;
		string text3 = num switch
		{
			2 => text2 + "==", 
			3 => text2 + "=", 
			_ => text2, 
		};
		text2 = text3;
		byte[] array = new byte[text2.Length / 4 * 3];
		if (!Convert.TryFromBase64String(text2, array, out var bytesWritten))
		{
			return false;
		}
		byte[] array2 = array.AsSpan(0, bytesWritten).ToArray();
		if (Encode(array2) != text)
		{
			return false;
		}
		bytes = array2;
		return true;
	}
}
