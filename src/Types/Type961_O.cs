namespace Recovered_B;

public sealed class Type961_O
{
	public int field8582_A;

	public string field8583_A = "";

	public string field8584_a;

	public string field8585_B = "";

	public string field8586_b;

	public int field8587_a;

	public bool field8588_A;

	public string field8589_C = "";

	public bool Ok
	{
		get
		{
			if (field8582_A >= 200)
			{
				return field8582_A < 300;
			}
			return false;
		}
	}

	public override string ToString()
	{
		if (!Ok)
		{
			if (field8582_A != 0)
			{
				return $"{field8582_A} {field8585_B} -> {field8586_b}" + ((field8587_a > 0) ? $" ({field8587_a} s)" : "");
			}
			return "no answer (" + field8584_a + ")";
		}
		return field8582_A.ToString();
	}
}
