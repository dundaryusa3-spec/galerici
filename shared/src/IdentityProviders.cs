namespace ServisJaya.Shared;

public static class IdentityProviders
{
	public const string Google = "google";

	public const string Apple = "apple";

	public static bool IsKnown(string? value)
	{
		if (value == "google" || value == "apple")
		{
			return true;
		}
		return false;
	}
}
