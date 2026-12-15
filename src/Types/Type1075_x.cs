using ServisJaya;

namespace Recovered_B;

public static class Type1075_x
{
	public const bool field11186_A = true;

	public const string field11187_A = "pendukung_kopi";

	public const string field11188_a = "pendukung_sponsor";

	public const string field11189_B = "pendukung_penuh";

	public const string field11190_b = "pendukung_juragan";

	public const string field11191_C = "https://saweria.co/iniadil";

	public static bool Method10128_A(bool P_0)
	{
		if (!P_0)
		{
			return true;
		}
		return true;
	}

	public static string Method10129_A(SupportTier P_0)
	{
		return P_0 switch
		{
			SupportTier.Kopi => "pendukung_kopi", 
			SupportTier.Sponsor => "pendukung_sponsor", 
			SupportTier.Penuh => "pendukung_penuh", 
			SupportTier.Juragan => "pendukung_juragan", 
			_ => null, 
		};
	}

	public static SupportTier Method10130_A(string P_0)
	{
		return P_0 switch
		{
			"pendukung_kopi" => SupportTier.Kopi, 
			"pendukung_sponsor" => SupportTier.Sponsor, 
			"pendukung_penuh" => SupportTier.Penuh, 
			"pendukung_juragan" => SupportTier.Juragan, 
			_ => SupportTier.None, 
		};
	}
}
