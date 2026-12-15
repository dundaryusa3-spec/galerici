using System.Globalization;

namespace ServisJaya.Shared;

public static class ApiRoutes
{
	public const string Prefix = "/v1";

	public const string Config = "/v1/konfigurasi";

	public const string Guest = "/v1/akun/tamu";

	public const string Session = "/v1/akun/sesi";

	public const string Account = "/v1/akun";

	public const string AttestChallenge = "/v1/keaslian/tantangan";

	public const string AttestTicket = "/v1/keaslian/tiket";

	public const string Link = "/v1/akun/tautkan";

	public const string SignIn = "/v1/akun/masuk";

	public const string SignOut = "/v1/akun/keluar";

	public const string DeleteByIdentity = "/v1/akun/hapus";

	public const string Devices = "/v1/akun/perangkat";

	public const string EvictDevices = "/v1/akun/perangkat/keluarkan";

	public const string Slots = "/v1/slot";

	public const string DisplayName = "/v1/akun/nama";

	public const string RankDay = "/v1/rank/hari";

	public const string RankBoardPrefix = "/v1/rank/papan";

	public const string Plaques = "/v1/plakat";

	public static string Slot(int number)
	{
		return "/v1/slot/" + number.ToString(CultureInfo.InvariantCulture);
	}

	public static string RankBoard(string board)
	{
		return "/v1/rank/papan/" + board;
	}
}
