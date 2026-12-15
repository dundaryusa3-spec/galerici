using System.Text;

namespace ServisJaya.Shared;

public static class PlaqueKinds
{
	public const string LoyalCreator = "kreator_setia";

	public const int TextMaxLength = 24;

	public static bool IsKnown(string? value)
	{
		return value == "kreator_setia";
	}

	public static string? CleanText(string? text)
	{
		if (text == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		bool flag = false;
		string text2 = text.Trim();
		foreach (char c in text2)
		{
			bool flag2;
			switch (c)
			{
			case ' ':
				flag = true;
				continue;
			default:
				flag2 = true;
				break;
			case '!':
			case '"':
			case '#':
			case '$':
			case '%':
			case '&':
			case '\'':
			case '(':
			case ')':
			case '*':
			case '+':
			case ',':
			case '-':
			case '.':
			case '/':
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
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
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
			case '[':
			case '\\':
			case ']':
			case '^':
			case '_':
			case '`':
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
			case '{':
			case '|':
			case '}':
			case '~':
				flag2 = false;
				break;
			}
			if (flag2)
			{
				return null;
			}
			if (flag && stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			flag = false;
			stringBuilder.Append(c);
		}
		int length = stringBuilder.Length;
		return (length >= 1 && length <= 24) ? stringBuilder.ToString() : null;
	}
}
