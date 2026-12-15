using System.Security.Cryptography;
using System.Text;

namespace ServisJaya.Shared;

public static class AttestBinding
{
	public static byte[] ClientDataHash(string challenge)
	{
		return SHA256.HashData(Encoding.UTF8.GetBytes(challenge));
	}

	public static string RequestHash(string challenge)
	{
		return Base64Url.Encode(ClientDataHash(challenge));
	}
}
