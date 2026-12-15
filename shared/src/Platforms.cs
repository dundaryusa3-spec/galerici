namespace ServisJaya.Shared;

public static class Platforms
{
	public const string Android = "android";

	public const string Ios = "ios";

	public const string Desktop = "desktop";

	public static bool IsKnown(string? value)
	{
		switch (value)
		{
		case "android":
		case "ios":
		case "desktop":
			return true;
		default:
			return false;
		}
	}
}
