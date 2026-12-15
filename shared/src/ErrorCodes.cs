namespace ServisJaya.Shared;

public static class ErrorCodes
{
	public const string BadRequest = "permintaan_salah";

	public const string Unauthorized = "tidak_sah";

	public const string SessionInvalid = "sesi_tidak_berlaku";

	public const string DeviceKeyMismatch = "kunci_perangkat_salah";

	public const string AccountInactive = "akun_tidak_aktif";

	public const string NotFound = "tidak_ditemukan";

	public const string TooLarge = "terlalu_besar";

	public const string UpgradeRequired = "perlu_perbarui";

	public const string TooManyRequests = "terlalu_sering";

	public const string ChallengeInvalid = "tantangan_tidak_berlaku";

	public const string AttestRejected = "keaslian_ditolak";

	public const string AttestKeyUnknown = "kunci_keaslian_tidak_dikenal";

	public const string AttestUnavailable = "keaslian_tidak_tersedia";

	public const string FeatureOff = "fitur_mati";

	public const string SaveConflict = "simpanan_bentrok";

	public const string IdentityRejected = "bukti_identitas_ditolak";

	public const string IdentityTaken = "identitas_milik_akun_lain";

	public const string ProviderLinked = "penyedia_sudah_tertaut";

	public const string NotLinked = "akun_belum_tertaut";

	public const string IdentityUnavailable = "identitas_tidak_tersedia";

	public const string InviteRequired = "undangan_diperlukan";

	public const string InviteInvalid = "undangan_tidak_berlaku";

	public const string InviteUsedUp = "undangan_habis";

	public const string TicketRequired = "tiket_diperlukan";

	public const string NameRejected = "nama_ditolak";

	public const string ServerError = "galat_server";

	public static string ActionFor(string? code)
	{
		string result;
		switch (code)
		{
		case "permintaan_salah":
		case "kunci_perangkat_salah":
		case "akun_tidak_aktif":
		case "tidak_ditemukan":
		case "terlalu_besar":
		case "keaslian_ditolak":
		case "kunci_keaslian_tidak_dikenal":
		case "tantangan_tidak_berlaku":
		case "simpanan_bentrok":
		case "bukti_identitas_ditolak":
		case "identitas_milik_akun_lain":
		case "penyedia_sudah_tertaut":
		case "akun_belum_tertaut":
		case "undangan_diperlukan":
		case "undangan_tidak_berlaku":
		case "undangan_habis":
		case "nama_ditolak":
			result = "buang";
			break;
		case "tidak_sah":
			result = "segarkan";
			break;
		case "sesi_tidak_berlaku":
			result = "masuk_ulang";
			break;
		case "perlu_perbarui":
			result = "perbarui";
			break;
		default:
			result = "ulang";
			break;
		}
		return result;
	}
}
