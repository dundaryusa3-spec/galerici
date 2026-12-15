using Recovered_a;
using Recovered_B;
using ServisJaya;

namespace Recovered_C;

public partial class Type1218_G
{
	// Missing = no trip today, true = tripped, false = already reset today.
	// The normal save and resume path persists Flags, including false values.
	private const string BreakerFlag = "sosy_breaker_tripped";
	private const string RepairFlag = "sosy_breaker_damaged";
	private (int Minute, bool Damaged)? breakerSchedule;

	public bool BreakerTripped => State.Method6804_B(BreakerFlag);
	public bool BreakerNeedsRepair => BreakerTripped && State.Method6804_B(RepairFlag);

	private string PowerUnavailable => BreakerTripped
		? "Power cut."
		: Type870_c.Method6859_A("Listrik padam sampai {0}: solder dan heat gun tidak bisa dipakai.", Type1077_y.Method10143_A(State.Conflict.OutageUntil));

	private void ClearDailyBreaker()
	{
		breakerSchedule = null;
		State.Flags.Remove(BreakerFlag);
		State.Flags.Remove(RepairFlag);
	}

	private (int Minute, bool Damaged) PlanBreakerTrip()
	{
		// Use a separate daily RNG so loading a save preserves both the fault
		// and its time without changing customer or repair rolls.
		var roll = Method11701_c(37);
		int minute = roll.Next(510, 940);
		bool damaged = roll.Next(3) == 0;
		return (roll.Next(5) == 0 ? minute : int.MaxValue, damaged);
	}

	private void CheckBreaker()
	{
		// Keep scheduled utility cuts and rented generators independent.
		if (!ShopOpen || !ConflictOn || State.Minute < 510 || State.Minute >= 990 ||
			TodayEvent == "mati_lampu" || State.Flags.ContainsKey(BreakerFlag))
			return;

		var plan = breakerSchedule ??= PlanBreakerTrip();
		if (State.Minute < plan.Minute)
			return;

		State.Method6805_A(BreakerFlag);
		State.Method6805_A(RepairFlag, plan.Damaged);
		Type814_X.Method6302_A("Power cut.", ToastKind.Bad);
	}

	public bool RepairBreaker()
	{
		if (!BreakerNeedsRepair)
			return false;
		State.Flags.Remove(RepairFlag);
		return true;
	}

	public bool ResetBreaker()
	{
		if (!OutageNow || BreakerNeedsRepair)
			return false;
		// The rear panel doubles as an emergency reset during a grid interruption.
		if (BreakerTripped) State.Method6805_A(BreakerFlag, false);
		else Prop2120_C.OutageUntil = State.Minute;
		if (!OutageNow)
			Type814_X.Method6302_A("Power restored.", ToastKind.Good);
		return true;
	}
}
