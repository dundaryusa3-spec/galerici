using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Godot;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type898_F
{
	public enum Phase
	{
		None,
		Busy,
		SignedIn,
		Waiting,
		Refused
	}

	public sealed class Type900_a
	{
		public bool field8152_A;

		public string field8153_A = "";

		public bool field8154_a;

		public bool field8155_B;

		public bool field8156_b;
	}

	public static string field8127_A = "user://akun.dat";

	public static bool field8128_A;

	private static readonly int[] field8129_A = new int[5] { 5, 15, 60, 300, 900 };

	private const int field8130_A = 30;

	private static Type929_i field8131_A;

	private static string field8132_a;

	private static long field8133_A;

	private static bool field8134_a;

	private static bool field8135_B;

	private static int field8136_a;

	private static ulong field8137_A;

	private static readonly List<Action<string>> field8138_A = new List<Action<string>>();

	public const string field8139_B = "dikeluarkan";

	public const string field8140_b = "dihapus";

	private static string field8141_C = "";

	private static string field8142_c = "";

	private static bool field8143_b;

	private static bool field8144_C;

	[CompilerGenerated]
	private static bool field8145_c;

	public static string Id => field8131_A?.AccountId ?? "";

	public static bool SignedIn
	{
		get
		{
			if (field8131_A != null && !Stopped && field8131_A.AccountId.Length > 0)
			{
				if (field8131_A.RefreshToken.Length <= 0)
				{
					return SessionValid;
				}
				return true;
			}
			return false;
		}
	}

	public static bool Ready
	{
		get
		{
			if (SignedIn)
			{
				if (!field8128_A)
				{
					return Linked;
				}
				return true;
			}
			return false;
		}
	}

	public static Phase State
	{
		get
		{
			if (field8131_A != null)
			{
				if (!field8135_B)
				{
					if (!field8134_a)
					{
						if (!SignedIn)
						{
							if (Type924_h.Ticks >= field8137_A)
							{
								return Phase.None;
							}
							return Phase.Waiting;
						}
						return Phase.SignedIn;
					}
					return Phase.Busy;
				}
				return Phase.Refused;
			}
			return Phase.None;
		}
	}

	private static bool SessionValid
	{
		get
		{
			if (!string.IsNullOrEmpty(field8132_a))
			{
				return field8133_A - 30 > Type924_h.Now;
			}
			return false;
		}
	}

	public static bool InvitePending => field8141_C.Length > 0;

	public static bool Working
	{
		[CompilerGenerated]
		get
		{
			return field8145_c;
		}
		[CompilerGenerated]
		private set
		{
			field8145_c = value;
		}
	}

	public static IReadOnlyList<string> Links
	{
		get
		{
			if (field8131_A == null)
			{
				return Array.Empty<string>();
			}
			return field8131_A.Links;
		}
	}

	public static bool Linked => Links.Count > 0;

	public static bool Stopped
	{
		get
		{
			if (field8131_A != null && !field8144_C)
			{
				if (!field8131_A.Stopped)
				{
					if (!field8128_A)
					{
						return field8131_A.Links.Count == 0;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public static string Notice => field8131_A?.Notice ?? "";

	public static string Ticket
	{
		get
		{
			if (field8131_A == null || field8131_A.Ticket.Length <= 0 || field8131_A.TicketExpiresAt <= Type924_h.Now)
			{
				return null;
			}
			return field8131_A.Ticket;
		}
	}

	public static string TicketTier
	{
		get
		{
			if (Ticket == null)
			{
				return "";
			}
			return field8131_A.TicketTier;
		}
	}

	public static long TicketExpiresAt => field8131_A?.TicketExpiresAt ?? 0;

	public static long AttestNotBefore => field8131_A?.AttestNotBefore ?? 0;

	public static string AttestKeyId
	{
		get
		{
			if (!string.IsNullOrEmpty(field8131_A?.AttestKeyId))
			{
				return field8131_A.AttestKeyId;
			}
			return null;
		}
	}

	private static void Method6992_A(string P_0)
	{
		GD.Print("[Account] " + P_0);
	}

	public static void Method6993_A()
	{
		field8132_a = null;
		field8133_A = 0L;
		field8134_a = (field8135_B = false);
		field8136_a = 0;
		field8137_A = 0uL;
		field8138_A.Clear();
		field8131_A = null;
		try
		{
			if (FileAccess.FileExists(field8127_A))
			{
				string fileAsString = FileAccess.GetFileAsString(field8127_A);
				if (Type1038_t.Method9848_A(fileAsString) && Type1038_t.Method9856_A(fileAsString, out var json))
				{
					field8131_A = JsonSerializer.Deserialize(json, Type935_l.Default.AccountFile);
				}
				if (field8131_A == null)
				{
					Method6992_A("the account file does not read: this device starts as a new one");
				}
			}
		}
		catch (Exception ex)
		{
			Method6992_A("cannot read the account file: " + ex.Message);
			field8131_A = null;
		}
		if (field8131_A == null)
		{
			field8131_A = new Type929_i();
		}
		if (field8131_A.Server != Type966_P.BaseUrl)
		{
			bool num = field8131_A.Server.Length > 0;
			field8131_A.Server = Type966_P.BaseUrl;
			Type929_i type929_i = field8131_A;
			Type929_i type929_i2 = field8131_A;
			Type929_i type929_i3 = field8131_A;
			Type929_i type929_i4 = field8131_A;
			string text = (field8131_A.AttestKeyId = "");
			string text3 = (type929_i4.TicketTier = text);
			string text5 = (type929_i3.Ticket = text3);
			string accountId = (type929_i2.RefreshToken = text5);
			type929_i.AccountId = accountId;
			Type929_i type929_i5 = field8131_A;
			Type929_i type929_i6 = field8131_A;
			long num2 = (field8131_A.AttestNotBefore = 0L);
			long refreshExpiresAt = (type929_i6.TicketExpiresAt = num2);
			type929_i5.RefreshExpiresAt = refreshExpiresAt;
			field8131_A.Links.Clear();
			field8131_A.Stopped = false;
			field8131_A.Notice = "";
			if (num)
			{
				Method6992_A("another server than last time: signing in afresh");
				Method6995_B();
			}
		}
	}

	public static void Method6994_a()
	{
		field8131_A = null;
		field8132_a = null;
		field8134_a = (field8135_B = false);
		Working = (field8143_b = (field8144_C = false));
		field8141_C = (field8142_c = "");
		field8138_A.Clear();
	}

	private static bool Method6995_B()
	{
		if (field8131_A == null)
		{
			return false;
		}
		try
		{
			return Type1041_u.Method9933_a(field8127_A, Type1038_t.Method9850_B(JsonSerializer.Serialize(field8131_A, Type935_l.Default.AccountFile)));
		}
		catch (Exception ex)
		{
			Method6992_A("cannot write the account file: " + ex.Message);
			return false;
		}
	}

	private static bool Method6996_b()
	{
		if (Method6997_a(field8131_A.DeviceId) && Base64Url.TryDecode(field8131_A.Key, out byte[] bytes) && bytes.Length == 32)
		{
			return true;
		}
		try
		{
			using Crypto crypto = new Crypto();
			field8131_A.DeviceId = Base64Url.Encode(crypto.GenerateRandomBytes(24));
			field8131_A.Key = Base64Url.Encode(crypto.GenerateRandomBytes(32));
		}
		catch (Exception ex)
		{
			Method6992_A("cannot make a device key: " + ex.Message);
			return false;
		}
		if (!Method6995_B())
		{
			Type929_i type929_i = field8131_A;
			string deviceId = (field8131_A.Key = "");
			type929_i.DeviceId = deviceId;
			return false;
		}
		Method6992_A("this device has a new device id");
		return true;
	}

	private static bool Method6997_a(string P_0)
	{
		if (P_0 == null || P_0.Length < 16 || P_0.Length > 64)
		{
			return false;
		}
		for (int i = 0; i < P_0.Length; i++)
		{
			bool flag;
			switch (P_0[i])
			{
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '_':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public static void Method6998_C()
	{
		if (field8131_A != null && !field8134_a && !field8135_B && !Stopped && !SignedIn && Type924_h.Ticks >= field8137_A)
		{
			Method7001_c();
		}
	}

	public static void Method6999_A(Action<string> P_0)
	{
		if (field8131_A == null || Stopped)
		{
			P_0(null);
			return;
		}
		if (SessionValid)
		{
			P_0(field8132_a);
			return;
		}
		if (field8135_B || (!field8134_a && Type924_h.Ticks < field8137_A))
		{
			P_0(null);
			return;
		}
		field8138_A.Add(P_0);
		if (!field8134_a)
		{
			Method7001_c();
		}
	}

	public static void Method7000_A(bool P_0)
	{
		field8132_a = null;
		field8133_A = 0L;
		if (P_0 && field8131_A != null && field8131_A.RefreshToken.Length != 0)
		{
			field8131_A.RefreshToken = "";
			field8131_A.RefreshExpiresAt = 0L;
			Method6995_B();
		}
	}

	private static void Method7001_c()
	{
		field8134_a = true;
		if (field8131_A.RefreshToken.Length > 0 && (field8131_A.RefreshExpiresAt <= 0 || field8131_A.RefreshExpiresAt > Type924_h.Now))
		{
			Method7002_D();
		}
		else
		{
			Method7003_d();
		}
	}

	private static void Method7002_D()
	{
		Type966_P.Method7589_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/akun/sesi",
			field8579_B = Type966_P.Method7590_A(new RefreshRequest
			{
				RefreshToken = field8131_A.RefreshToken
			}, WireJson.Default.RefreshRequest)
		}, WireJson.Default.TokenResponse, delegate(Type961_O P_0, TokenResponse P_1)
		{
			if (field8131_A != null && (P_1 == null || !Method7004_A(P_1, "session renewed")))
			{
				string field8586_b = P_0.field8586_b;
				if ((field8586_b == "masuk_ulang" || field8586_b == "buang") ? true : false)
				{
					field8131_A.RefreshToken = "";
					field8131_A.RefreshExpiresAt = 0L;
					Method6995_B();
					Method7003_d();
				}
				else
				{
					Method7005_A(P_0);
				}
			}
		});
	}

	private static void Method7003_d()
	{
		if (!Method6996_b())
		{
			Method7005_A(Type966_P.Method7591_A(0, "", "no device key"));
			return;
		}
		Type966_P.Method7589_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/akun/tamu",
			field8579_B = Type966_P.Method7590_A(new GuestRequest
			{
				DeviceId = field8131_A.DeviceId,
				Key = field8131_A.Key
			}, WireJson.Default.GuestRequest)
		}, WireJson.Default.TokenResponse, delegate(Type961_O P_0, TokenResponse P_1)
		{
			if (field8131_A != null && (P_1 == null || !Method7004_A(P_1, P_1.Created ? "new guest account" : "signed in")))
			{
				if (P_0.field8585_B == "akun_tidak_aktif")
				{
					Method6992_A("the account of this device was deleted");
					Method7017_c("dihapus");
					Method7006_B(null);
					Type924_h.Method7165_A();
				}
				else if (P_0.field8586_b == "buang")
				{
					field8135_B = true;
					Method6992_A("the server refuses this device (" + P_0.field8585_B + "): no online features until the game is started again");
					Method7006_B(null);
				}
				else
				{
					Method7005_A(P_0);
				}
			}
		});
	}

	private static bool Method7004_A(TokenResponse P_0, string P_1)
	{
		if (string.IsNullOrEmpty(P_0.AccountId) || string.IsNullOrEmpty(P_0.AccessToken) || string.IsNullOrEmpty(P_0.RefreshToken))
		{
			return false;
		}
		int num;
		if (field8131_A.AccountId.Length > 0)
		{
			num = ((field8131_A.AccountId != P_0.AccountId) ? 1 : 0);
			if (num != 0)
			{
				if (!field8143_b && field8131_A.Links.Count > 0)
				{
					field8131_A.Notice = "dikeluarkan";
				}
				field8131_A.Links.Clear();
				Type929_i type929_i = field8131_A;
				Type929_i type929_i2 = field8131_A;
				string text = (field8131_A.AttestKeyId = "");
				string ticket = (type929_i2.TicketTier = text);
				type929_i.Ticket = ticket;
				Type929_i type929_i3 = field8131_A;
				long ticketExpiresAt = (field8131_A.AttestNotBefore = 0L);
				type929_i3.TicketExpiresAt = ticketExpiresAt;
			}
		}
		else
		{
			num = 0;
		}
		field8131_A.AccountId = P_0.AccountId;
		field8131_A.RefreshToken = P_0.RefreshToken;
		field8131_A.RefreshExpiresAt = P_0.RefreshExpiresAt;
		if (!Method6995_B())
		{
			Method6992_A("the new refresh token could not be written: the next start signs in with the device key");
		}
		field8132_a = P_0.AccessToken;
		field8133_A = P_0.AccessExpiresAt;
		field8136_a = 0;
		field8137_A = 0uL;
		Method6992_A(P_1 + ": account " + Method7007_b(P_0.AccountId));
		Method7006_B(field8132_a);
		Type924_h.Method7165_A();
		if (num != 0 && !field8143_b && !field8128_A && !Linked)
		{
			Method7019_A(field8131_A.Notice, null);
		}
		return true;
	}

	private static void Method7005_A(Type961_O P_0)
	{
		int num = ((P_0.field8586_b == "perbarui") ? 3600 : Math.Max(P_0.field8587_a, Type924_h.Method7182_A(field8129_A, field8136_a)));
		field8136_a++;
		field8137_A = Type924_h.Ticks + (ulong)((long)num * 1000L);
		Method7006_B(null);
	}

	private static void Method7006_B(string P_0)
	{
		field8134_a = false;
		if (field8138_A.Count == 0)
		{
			return;
		}
		Action<string>[] array = field8138_A.ToArray();
		field8138_A.Clear();
		Action<string>[] array2 = array;
		foreach (Action<string> action in array2)
		{
			try
			{
				action(P_0);
			}
			catch (Exception ex)
			{
				GD.PushWarning("[Account] " + ex);
			}
		}
	}

	private static string Method7007_b(string P_0)
	{
		if (P_0.Length <= 8)
		{
			return P_0;
		}
		return P_0.Substring(0, 8);
	}

	private static bool Method7009_C(string P_0)
	{
		switch (P_0)
		{
		case "undangan_diperlukan":
		case "undangan_tidak_berlaku":
		case "undangan_habis":
			return true;
		default:
			return false;
		}
	}

	public static void Method7016_E()
	{
		if (field8131_A != null && field8131_A.Notice.Length != 0)
		{
			field8131_A.Notice = "";
			Method6995_B();
		}
	}

	private static void Method7017_c(string P_0)
	{
		Type929_i type929_i = field8131_A;
		Type929_i type929_i2 = field8131_A;
		Type929_i type929_i3 = field8131_A;
		Type929_i type929_i4 = field8131_A;
		Type929_i type929_i5 = field8131_A;
		Type929_i type929_i6 = field8131_A;
		string text = (field8131_A.AttestKeyId = "");
		string text3 = (type929_i6.TicketTier = text);
		string text5 = (type929_i5.Ticket = text3);
		string text7 = (type929_i4.RefreshToken = text5);
		string text9 = (type929_i3.AccountId = text7);
		string deviceId = (type929_i2.Key = text9);
		type929_i.DeviceId = deviceId;
		Type929_i type929_i7 = field8131_A;
		Type929_i type929_i8 = field8131_A;
		long num = (field8131_A.AttestNotBefore = 0L);
		long refreshExpiresAt = (type929_i8.TicketExpiresAt = num);
		type929_i7.RefreshExpiresAt = refreshExpiresAt;
		field8131_A.Links.Clear();
		field8131_A.Stopped = true;
		field8131_A.Notice = P_0 ?? "";
		field8132_a = null;
		field8133_A = 0L;
		field8135_B = false;
		Method6995_B();
	}

	public static void Method7018_e()
	{
		if (field8131_A != null && field8131_A.Stopped)
		{
			field8131_A.Stopped = false;
			field8131_A.Notice = "";
			field8136_a = 0;
			field8137_A = 0uL;
			Method6995_B();
			Type924_h.Method7165_A();
		}
	}

	private static void Method7019_A(string P_0, Action P_1)
	{
		string field8160_A = field8131_A?.AccountId ?? "";
		if (field8131_A == null || field8160_A.Length == 0 || Linked)
		{
			P_1?.Invoke();
			return;
		}
		field8144_C = true;
		Type924_h.Method7179_A(new Type960_n
		{
			field8577_A = "DELETE",
			field8578_a = "/v1/akun?id_akun=" + Uri.EscapeDataString(field8160_A)
		}, delegate(Type961_O type961_O)
		{
			field8144_C = false;
			if (field8131_A != null && field8131_A.AccountId == field8160_A && !Linked)
			{
				Method6992_A(type961_O.Ok ? "the account without an identity was deleted again" : ("the account without an identity could not be deleted (" + type961_O.field8585_B + "); the device forgets it"));
				Method7017_c(P_0);
			}
			Type924_h.Method7165_A();
			P_1?.Invoke();
		});
	}

	private static Type900_a Method7020_a(Type961_O P_0)
	{
		return new Type900_a
		{
			field8153_A = (P_0?.field8585_B ?? "")
		};
	}

	public static void Method7021_A(Action P_0 = null)
	{
		if (!SignedIn)
		{
			P_0?.Invoke();
			return;
		}
		string field8163_A = Id;
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = "/v1/akun"
		}, WireJson.Default.AccountResponse, delegate(Type961_O type961_O, AccountResponse accountResponse)
		{
			if (accountResponse != null && field8131_A != null && accountResponse.AccountId == Id && field8163_A == Id)
			{
				List<string> list = accountResponse.Links ?? new List<string>();
				if (!Method7022_A(list, field8131_A.Links))
				{
					field8131_A.Links = new List<string>(list);
					Method6995_B();
					Type924_h.Method7165_A();
				}
			}
			P_0?.Invoke();
		});
	}

	private static bool Method7022_A(List<string> P_0, List<string> P_1)
	{
		if (P_0.Count != P_1.Count)
		{
			return false;
		}
		foreach (string item in P_0)
		{
			if (!P_1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static void Method7023_A(IdentityRequest P_0, Action<Type900_a> P_1)
	{
		if (field8131_A == null || Working || P_0 == null)
		{
			P_1?.Invoke(new Type900_a());
			return;
		}
		Working = true;
		field8141_C = (field8142_c = "");
		field8144_C = true;
		if (field8131_A.Stopped)
		{
			field8131_A.Stopped = false;
			field8131_A.Notice = "";
		}
		field8135_B = false;
		field8136_a = 0;
		field8137_A = 0uL;
		Type924_h.Method7165_A();
		Method6999_A(delegate(string text)
		{
			if (field8131_A == null)
			{
				Working = (field8144_C = false);
			}
			else if (text == null)
			{
				Working = (field8144_C = false);
				Type924_h.Method7165_A();
				P_1?.Invoke(new Type900_a());
			}
			else
			{
				Type924_h.Method7181_A(new Type960_n
				{
					field8577_A = "POST",
					field8578_a = "/v1/akun/masuk",
					field8579_B = Type966_P.Method7590_A(P_0, WireJson.Default.IdentityRequest)
				}, WireJson.Default.TokenResponse, delegate(Type961_O type961_O, TokenResponse tokenResponse)
				{
					Method7027_A(type961_O, tokenResponse, P_0.Provider, "signed in with " + P_0.Provider, P_1);
				});
			}
		});
	}

	public static void Method7024_A(string P_0, Action<Type900_a> P_1)
	{
		if (field8131_A == null || Working || !InvitePending)
		{
			P_1?.Invoke(new Type900_a());
			return;
		}
		Working = true;
		Type924_h.Method7165_A();
		IdentityRequest field8169_A = new IdentityRequest
		{
			Provider = field8142_c,
			EntryTicket = field8141_C,
			InviteCode = (P_0 ?? "")
		};
		Method6999_A(delegate(string text)
		{
			if (field8131_A == null)
			{
				Working = false;
			}
			else if (text == null)
			{
				Working = false;
				Type924_h.Method7165_A();
				P_1?.Invoke(new Type900_a
				{
					field8156_b = InvitePending
				});
			}
			else
			{
				Type924_h.Method7181_A(new Type960_n
				{
					field8577_A = "POST",
					field8578_a = "/v1/akun/masuk",
					field8579_B = Type966_P.Method7590_A(field8169_A, WireJson.Default.IdentityRequest)
				}, WireJson.Default.TokenResponse, delegate(Type961_O type961_O, TokenResponse tokenResponse)
				{
					Method7027_A(type961_O, tokenResponse, field8169_A.Provider, "signed in with " + field8169_A.Provider + " and an invitation", P_1);
				});
			}
		});
	}

	public static void Method7025_a(Action P_0)
	{
		if (!InvitePending)
		{
			P_0?.Invoke();
			return;
		}
		field8141_C = (field8142_c = "");
		if (field8131_A != null && !field8128_A && !Linked && field8131_A.AccountId.Length > 0)
		{
			Method7019_A(null, P_0);
			return;
		}
		field8144_C = false;
		Type924_h.Method7165_A();
		P_0?.Invoke();
	}

	public static void Method7026_A(Action<Type900_a> P_0)
	{
		if (!SignedIn || Working)
		{
			P_0?.Invoke(new Type900_a());
			return;
		}
		Working = true;
		Type924_h.Method7165_A();
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/akun/keluar",
			field8579_B = "{}"
		}, WireJson.Default.TokenResponse, delegate(Type961_O type961_O, TokenResponse tokenResponse)
		{
			Method7027_A(type961_O, tokenResponse, null, "signed out", P_0);
		});
	}

	private static void Method7027_A(Type961_O P_0, TokenResponse P_1, string P_2, string P_3, Action<Type900_a> P_4)
	{
		Working = false;
		if (field8131_A == null)
		{
			return;
		}
		Type900_a field8173_A = Method7020_a(P_0);
		if (P_1 != null)
		{
			string accountId = field8131_A.AccountId;
			field8143_b = true;
			bool num = Method7004_A(P_1, P_3);
			field8143_b = false;
			if (num)
			{
				field8173_A.field8152_A = true;
				field8173_A.field8154_a = accountId != field8131_A.AccountId;
				field8173_A.field8155_B = P_1.Linked;
				if (P_2 != null && !field8131_A.Links.Contains(P_2))
				{
					field8131_A.Links.Add(P_2);
					Method6995_B();
				}
				Method7021_A();
			}
		}
		if (!field8173_A.field8152_A && P_2 != null && !Linked && field8131_A.AccountId.Length > 0)
		{
			bool num2;
			if (!Method7009_C(field8173_A.field8153_A))
			{
				if (!InvitePending)
				{
					goto IL_017b;
				}
				num2 = field8173_A.field8153_A.Length == 0;
			}
			else
			{
				num2 = !string.IsNullOrEmpty(P_0?.field8589_C);
			}
			if (num2)
			{
				if (Method7009_C(field8173_A.field8153_A))
				{
					field8141_C = P_0.field8589_C;
					field8142_c = P_2;
				}
				field8173_A.field8156_b = true;
				field8144_C = true;
				Type924_h.Method7165_A();
				P_4?.Invoke(field8173_A);
				return;
			}
		}
		goto IL_017b;
		IL_017b:
		field8141_C = (field8142_c = "");
		int num3;
		if (!field8128_A && !Linked)
		{
			num3 = ((field8131_A.AccountId.Length > 0) ? 1 : 0);
			if (num3 != 0)
			{
				goto IL_01b7;
			}
		}
		else
		{
			num3 = 0;
		}
		field8144_C = false;
		goto IL_01b7;
		IL_01b7:
		Type924_h.Method7165_A();
		if (num3 != 0)
		{
			Method7019_A(null, delegate
			{
				P_4?.Invoke(field8173_A);
			});
		}
		else
		{
			P_4?.Invoke(field8173_A);
		}
	}

	public static void Method7028_a(Action<Type900_a> P_0)
	{
		if (!SignedIn || Working)
		{
			P_0?.Invoke(new Type900_a());
			return;
		}
		Working = true;
		Type924_h.Method7165_A();
		string field8174_A = Id;
		Type924_h.Method7179_A(new Type960_n
		{
			field8577_A = "DELETE",
			field8578_a = "/v1/akun?id_akun=" + Uri.EscapeDataString(field8174_A)
		}, delegate(Type961_O type961_O)
		{
			Working = false;
			if (field8131_A != null)
			{
				Type900_a type900_a = Method7020_a(type961_O);
				if ((type961_O.Ok || type961_O.field8585_B == "akun_tidak_aktif") && field8174_A == Id)
				{
					Method6992_A("the account was deleted: this device stays off the server until it is connected again");
					Method7017_c(null);
					type900_a.field8152_A = true;
				}
				Type924_h.Method7165_A();
				P_0?.Invoke(type900_a);
			}
		});
	}

	public static void Method7029_A(Action<List<DeviceInfo>> P_0)
	{
		if (!SignedIn)
		{
			P_0?.Invoke(null);
			return;
		}
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = "/v1/akun/perangkat"
		}, WireJson.Default.DeviceListResponse, delegate(Type961_O type961_O, DeviceListResponse deviceListResponse)
		{
			P_0?.Invoke(deviceListResponse?.Devices);
		});
	}

	public static void Method7030_A(IdentityRequest P_0, Action<Type900_a, List<DeviceInfo>> P_1)
	{
		if (!SignedIn || Working || P_0 == null)
		{
			P_1?.Invoke(new Type900_a(), null);
			return;
		}
		Working = true;
		Type924_h.Method7165_A();
		EvictRequest evictRequest = new EvictRequest
		{
			Provider = P_0.Provider,
			IdToken = P_0.IdToken,
			AuthCode = P_0.AuthCode,
			DeviceId = ""
		};
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/akun/perangkat/keluarkan",
			field8579_B = Type966_P.Method7590_A(evictRequest, WireJson.Default.EvictRequest)
		}, WireJson.Default.DeviceListResponse, delegate(Type961_O type961_O, DeviceListResponse deviceListResponse)
		{
			Working = false;
			Type900_a type900_a = Method7020_a(type961_O);
			type900_a.field8152_A = deviceListResponse != null;
			Type924_h.Method7165_A();
			P_1?.Invoke(type900_a, deviceListResponse?.Devices);
		});
	}

	internal static void Method7036_A(TicketResponse P_0, string P_1)
	{
		if (field8131_A != null)
		{
			field8131_A.Ticket = P_0.Ticket ?? "";
			field8131_A.TicketExpiresAt = P_0.ExpiresAt;
			field8131_A.TicketTier = P_0.Tier ?? "";
			field8131_A.AttestNotBefore = 0L;
			if (P_1 != null)
			{
				field8131_A.AttestKeyId = P_1;
			}
			Method6995_B();
			Type924_h.Method7165_A();
		}
	}

	internal static void Method7037_F()
	{
		if (field8131_A != null && field8131_A.Ticket.Length != 0)
		{
			Type929_i type929_i = field8131_A;
			string ticket = (field8131_A.TicketTier = "");
			type929_i.Ticket = ticket;
			field8131_A.TicketExpiresAt = 0L;
			Method6995_B();
		}
	}

	internal static void Method7038_A(long P_0)
	{
		if (field8131_A != null)
		{
			field8131_A.AttestNotBefore = P_0;
			Method6995_B();
		}
	}

	internal static void Method7039_f()
	{
		if (field8131_A != null && field8131_A.AttestKeyId.Length != 0)
		{
			field8131_A.AttestKeyId = "";
			Method6995_B();
		}
	}
}
