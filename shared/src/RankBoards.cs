namespace ServisJaya.Shared;

public static class RankBoards
{
	public const string Career = "karier";

	public const string Week = "minggu";

	public const string Perfect = "sempurna";

	public static bool IsKnown(string? value)
	{
		switch (value)
		{
		case "karier":
		case "minggu":
		case "sempurna":
			return true;
		default:
			return false;
		}
	}
}
