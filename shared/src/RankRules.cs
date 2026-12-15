using System;

namespace ServisJaya.Shared;

public static class RankRules
{
	public const int PointsPerDifficulty = 10;

	public const int MaxJobPoints = 75;

	public const int MinFaultDifficulty = 1;

	public const int MaxFaultDifficulty = 5;

	public const float MaxStars = 5f;

	public const int MaxJobsPerDay = 60;

	public const int MaxHandJobsPerDay = 30;

	public const int WeekDays = 7;

	public const long MaxWeekNet = 300000000L;

	public const int MinDaySeconds = 60;

	public static float LevelFactor(string? level)
	{
		float result;
		if (level == "mudah")
		{
			result = 0.8f;
		}
		else
		{
			result = ((!(level == "wni")) ? 1f : 1.5f);
		}
		return result;
	}

	public static int JobPoints(int faultDifficulty, float stars, string? level, bool failed, bool warranty)
	{
		if (failed || faultDifficulty < 1)
		{
			return 0;
		}
		float num = (float)(faultDifficulty * 10) * Math.Clamp(stars, 0f, 5f) / 5f * LevelFactor(level);
		if (warranty)
		{
			num *= 0.5f;
		}
		return Math.Clamp((int)MathF.Round(num), 0, 75);
	}
}
