namespace ServisJaya.Shared;

public static class RankLevels
{
	public const string Easy = "mudah";

	public const string Normal = "sedang";

	public const string Hard = "wni";

	public static bool IsKnown(string? value)
	{
		switch (value)
		{
		case "mudah":
		case "sedang":
		case "wni":
			return true;
		default:
			return false;
		}
	}
}
