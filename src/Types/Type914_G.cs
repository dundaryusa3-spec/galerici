using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_I;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type914_G
{
	[CompilerGenerated]
	private sealed class Type915_A
	{
		public int field8226_A;

		internal void Method7116_A(Type961_O P_0, ChallengeResponse P_1)
		{
			Type916_a type916_a = new Type916_a
			{
				field8228_A = this,
				field8227_A = P_1
			};
			if (field8226_A != field8223_E)
			{
				return;
			}
			if (type916_a.field8227_A == null || string.IsNullOrEmpty(type916_a.field8227_A.Challenge))
			{
				Method7111_A(P_0);
				return;
			}
			string attestKeyId = Type898_F.AttestKeyId;
			try
			{
				Provider.Virtual_A(type916_a.field8227_A.Challenge, attestKeyId, type916_a.Method7118_A);
			}
			catch (Exception ex)
			{
				Method7112_a(ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type916_a
	{
		public ChallengeResponse field8227_A;

		public Type915_A field8228_A;

		internal void Method7118_A(TicketRequest P_0, string P_1)
		{
			if (field8228_A.field8226_A == field8223_E)
			{
				if (P_0 == null)
				{
					Method7112_a(P_1);
					return;
				}
				P_0.Challenge = field8227_A.Challenge;
				Method7110_A(P_0, field8228_A.field8226_A);
			}
		}
	}

	public const int field8210_A = 3600;

	private const int field8211_a = 86400;

	private const int field8212_B = 3600;

	private const int field8213_b = 5;

	private const int field8214_C = 2;

	private static readonly int[] field8215_A = new int[4] { 60, 300, 900, 3600 };

	private static readonly int[] field8216_a = new int[4] { 300, 1800, 7200, 21600 };

	[CompilerGenerated]
	private static Type913_f field8217_A;

	[CompilerGenerated]
	private static bool field8218_A;

	[CompilerGenerated]
	private static string field8219_A = "";

	private static int field8220_c;

	private static int field8221_D;

	private static int field8222_d;

	private static int field8223_E;

	private static ulong field8224_A;

	private static bool field8225_a;

	public static Type913_f Provider
	{
		[CompilerGenerated]
		get
		{
			return field8217_A;
		}
		[CompilerGenerated]
		private set
		{
			field8217_A = value;
		}
	}

	public static bool Busy
	{
		[CompilerGenerated]
		get
		{
			return field8218_A;
		}
		[CompilerGenerated]
		private set
		{
			field8218_A = value;
		}
	}

	public static string LastResult
	{
		[CompilerGenerated]
		get
		{
			return field8219_A;
		}
		[CompilerGenerated]
		private set
		{
			field8219_A = value;
		}
	}

	private static void Method7105_A(string P_0)
	{
		GD.Print("[Attest] " + P_0);
	}

	public static Type913_f Method7106_A()
	{
		if (!Type976_p.IsAndroid)
		{
			return Type976_p.IsIos ? Type911_A.Method7075_a() : null;
		}
		return Type918_c.Method7123_a();
	}

	public static void Method7107_A(Type913_f P_0)
	{
		Provider = P_0;
		Busy = (field8225_a = false);
		field8220_c = (field8221_D = (field8222_d = 0));
		field8224_A = 0uL;
		field8223_E++;
		LastResult = "";
	}

	public static void Method7108_a()
	{
		if (Provider != null && !Busy && !field8225_a && (Type898_F.Ticket == null || Type898_F.TicketExpiresAt - Type924_h.Now <= 3600) && Type924_h.Ticks >= field8224_A && Type924_h.Now >= Type898_F.AttestNotBefore)
		{
			Method7109_B();
		}
	}

	private static void Method7109_B()
	{
		Busy = true;
		int field8226_A = field8223_E;
		Type915_A CS_0024_003C_003E8__locals0 = new Type915_A { field8226_A = field8226_A };
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/keaslian/tantangan"
		}, WireJson.Default.ChallengeResponse, delegate(Type961_O P_0, ChallengeResponse P_1)
		{
			Type916_a type916_a = new Type916_a();
			type916_a.field8228_A = CS_0024_003C_003E8__locals0;
			type916_a.field8227_A = P_1;
			if (field8226_A == field8223_E)
			{
				if (type916_a.field8227_A != null && !string.IsNullOrEmpty(type916_a.field8227_A.Challenge))
				{
					string attestKeyId = Type898_F.AttestKeyId;
					try
					{
						Provider.Virtual_A(type916_a.field8227_A.Challenge, attestKeyId, type916_a.Method7118_A);
						return;
					}
					catch (Exception ex)
					{
						Method7112_a(ex.Message);
						return;
					}
				}
				Method7111_A(P_0);
			}
		});
	}

	private static void Method7110_A(TicketRequest P_0, int P_1)
	{
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/keaslian/tiket",
			field8579_B = Type966_P.Method7590_A(P_0, WireJson.Default.TicketRequest)
		}, WireJson.Default.TicketResponse, delegate(Type961_O type961_O, TicketResponse ticketResponse)
		{
			if (P_1 == field8223_E)
			{
				if (ticketResponse == null || string.IsNullOrEmpty(ticketResponse.Ticket))
				{
					if (type961_O.field8585_B == "kunci_keaslian_tidak_dikenal")
					{
						Type898_F.Method7039_f();
					}
					Method7111_A(type961_O);
				}
				else
				{
					Type898_F.Method7036_A(ticketResponse, string.IsNullOrEmpty(P_0.KeyId) ? null : P_0.KeyId);
					Busy = false;
					field8220_c = (field8221_D = (field8222_d = 0));
					field8224_A = 0uL;
					LastResult = "ok " + ticketResponse.Tier;
					Method7105_A($"ticket ({ticketResponse.Tier}), good for {(double)Math.Max(0L, ticketResponse.ExpiresAt - Type924_h.Now) / 3600.0:0.#} h");
				}
			}
		});
	}

	private static void Method7111_A(Type961_O P_0)
	{
		Busy = false;
		LastResult = ((P_0.field8582_A == 0) ? "no answer" : ((P_0.field8585_B.Length > 0) ? P_0.field8585_B : P_0.field8582_A.ToString()));
		int num;
		if (P_0.field8585_B == "keaslian_ditolak")
		{
			Method7105_A("the proof was not accepted: the game goes on without a ticket");
			num = 86400;
		}
		else
		{
			if (P_0.field8586_b == "perbarui")
			{
				Method7105_A("the server wants a newer game for the ticket");
				field8225_a = true;
				return;
			}
			string field8585_B = P_0.field8585_B;
			bool flag = ((field8585_B == "tantangan_tidak_berlaku" || field8585_B == "kunci_keaslian_tidak_dikenal") ? true : false);
			if (flag && field8222_d < 2)
			{
				field8222_d++;
				num = 5;
			}
			else
			{
				num = Math.Max(P_0.field8587_a, Type924_h.Method7182_A(field8215_A, field8220_c));
				field8220_c++;
			}
		}
		Method7113_A(num);
	}

	private static void Method7112_a(string P_0)
	{
		Busy = false;
		LastResult = "provider: " + P_0;
		if (P_0 != null && P_0.StartsWith("unsupported", StringComparison.OrdinalIgnoreCase))
		{
			Method7105_A("this device has no proof of the app (" + P_0 + "): no ticket");
			field8225_a = true;
			return;
		}
		if (P_0 != null && P_0.Contains("invalid key", StringComparison.OrdinalIgnoreCase))
		{
			Type898_F.Method7039_f();
		}
		Method7105_A("no proof this time (" + P_0 + ")");
		Method7113_A(Type924_h.Method7182_A(field8216_a, field8221_D));
		field8221_D++;
	}

	private static void Method7113_A(int P_0)
	{
		field8224_A = Type924_h.Ticks + (ulong)((long)P_0 * 1000L);
		if (P_0 >= 3600)
		{
			Type898_F.Method7038_A(Type924_h.Now + P_0);
		}
	}
}
