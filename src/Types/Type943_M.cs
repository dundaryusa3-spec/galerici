using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using Godot;
using Recovered_a;
using ServisJaya.Shared;

namespace Recovered_B;

public static class Type943_M
{

	public static string field8508_A = "user://antrean.json";

	public const int field8509_A = 200;

	public const int field8510_a = 262144;

	public const int field8511_B = 3;

	private static readonly int[] field8512_A = new int[6] { 5, 15, 60, 300, 900, 3600 };

	private const int field8513_b = 86400;

	private static Type931_j field8514_A;

	private static readonly HashSet<string> field8515_A = new HashSet<string>();

	private static readonly Dictionary<string, Action<Type930_J, Type961_O>> field8516_A = new Dictionary<string, Action<Type930_J, Type961_O>>();

	private static ulong field8517_A;

	private static int field8518_C;

	[CompilerGenerated]
	private static Action field8519_A;

	public static int Count => field8514_A?.Entries.Count ?? 0;

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field8519_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field8519_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field8519_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field8519_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method7466_A(string P_0)
	{
		GD.Print("[Outbox] " + P_0);
	}

	public static void Method7467_A()
	{
		field8515_A.Clear();
		field8517_A = 0uL;
		field8518_C = 0;
		field8514_A = null;
		try
		{
			if (FileAccess.FileExists(field8508_A))
			{
				field8514_A = JsonSerializer.Deserialize(FileAccess.GetFileAsString(field8508_A), Type935_l.Default.OutboxFile);
			}
		}
		catch (Exception ex)
		{
			Method7466_A("the queue file does not read and is started empty: " + ex.Message);
		}
		if (field8514_A == null)
		{
			field8514_A = new Type931_j();
		}
		Type931_j type931_j = field8514_A;
		if (type931_j.Entries == null)
		{
			List<Type930_J> list = (type931_j.Entries = new List<Type930_J>());
		}
		field8514_A.Entries.RemoveAll((Type930_J P_0) => P_0 == null || string.IsNullOrEmpty(P_0.Path) || string.IsNullOrEmpty(P_0.Id));
		if (field8514_A.Entries.Count > 0)
		{
			Method7466_A($"{field8514_A.Entries.Count} call(s) waiting from before");
		}
	}

	public static void Method7468_a()
	{
		field8514_A = null;
		field8515_A.Clear();
	}

	private static void Method7469_B()
	{
		if (field8514_A == null)
		{
			return;
		}
		try
		{
			Type1041_u.Method9933_a(field8508_A, JsonSerializer.Serialize(field8514_A, Type935_l.Default.OutboxFile));
		}
		catch (Exception ex)
		{
			Method7466_A("cannot write the queue: " + ex.Message);
		}
	}

	public static bool Method7470_A(string P_0, string P_1, string P_2, string P_3, string P_4, bool P_5 = false)
	{
		if (field8514_A == null || string.IsNullOrEmpty(P_3))
		{
			return false;
		}
		if (field8514_A.Entries.Count >= 200)
		{
			Method7466_A($"full ({200}): {P_1} is not kept");
			return false;
		}
		if (P_4 != null && Encoding.UTF8.GetByteCount(P_4) > 262144)
		{
			Method7466_A(P_1 + ": body too large");
			return false;
		}
		string id;
		using (Crypto crypto = new Crypto())
		{
			id = Base64Url.Encode(crypto.GenerateRandomBytes(12));
		}
		field8514_A.Entries.Add(new Type930_J
		{
			Id = id,
			Account = Type898_F.Id,
			Lane = (P_0 ?? ""),
			Kind = (P_1 ?? ""),
			Method = (P_2 ?? "POST"),
			Path = P_3,
			Body = P_4,
			Ticket = P_5,
			Created = Type924_h.DeviceNow
		});
		Method7469_B();
		Type814_X.Method6304_A(field8519_A, delegate(Action action)
		{
			action();
		});
		return true;
	}

	public static void Method7471_A(string P_0, Action<Type930_J, Type961_O> P_1)
	{
		field8516_A[P_0] = P_1;
	}

	public static int Method7472_a(string P_0)
	{
		if (field8514_A == null)
		{
			return 0;
		}
		int num = 0;
		foreach (Type930_J entry in field8514_A.Entries)
		{
			if (entry.Lane == P_0 && Method7473_A(entry))
			{
				num++;
			}
		}
		return num;
	}

	private static bool Method7473_A(Type930_J P_0)
	{
		if (P_0.Account.Length != 0)
		{
			return P_0.Account == Type898_F.Id;
		}
		return true;
	}

	public static void Method7474_b()
	{
		if (field8514_A == null || field8514_A.Entries.Count == 0 || !Type898_F.Ready || Type924_h.Ticks < field8517_A)
		{
			return;
		}
		long deviceNow = Type924_h.DeviceNow;
		HashSet<string> hashSet = null;
		List<Type930_J> list = null;
		foreach (Type930_J entry in field8514_A.Entries)
		{
			if (!Method7473_A(entry))
			{
				continue;
			}
			if (hashSet == null)
			{
				hashSet = new HashSet<string>();
			}
			if (!hashSet.Add(entry.Lane) || field8515_A.Contains(entry.Lane))
			{
				continue;
			}
			if (entry.HeldVersion.Length > 0)
			{
				if (entry.HeldVersion == Type966_P.VersionName)
				{
					continue;
				}
				entry.HeldVersion = "";
			}
			if (entry.NotBefore - deviceNow > 86400)
			{
				entry.NotBefore = deviceNow + 86400;
			}
			if (entry.NotBefore <= deviceNow)
			{
				(list ?? (list = new List<Type930_J>())).Add(entry);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (Type930_J item in list)
		{
			Method7475_a(item);
		}
	}

	private static void Method7475_a(Type930_J P_0)
	{
		field8515_A.Add(P_0.Lane);
		if (P_0.Account.Length == 0)
		{
			P_0.Account = Type898_F.Id;
		}
		Type924_h.Method7179_A(new Type960_n
		{
			field8577_A = P_0.Method,
			field8578_a = P_0.Path,
			field8579_B = P_0.Body
		}, delegate(Type961_O type961_O)
		{
			field8515_A.Remove(P_0.Lane);
			if (field8514_A != null && field8514_A.Entries.Contains(P_0))
			{
				Method7476_A(P_0, type961_O);
			}
		}, P_0.Ticket);
	}

	private static void Method7476_A(Type930_J P_0, Type961_O P_1)
	{
		long deviceNow = Type924_h.DeviceNow;
		if (P_1.Ok)
		{
			field8518_C = 0;
			Method7477_a(P_0, P_1);
			return;
		}
		if (P_1.field8582_A == 0)
		{
			int num = Type924_h.Method7182_A(field8512_A, Math.Min(field8518_C, 3));
			field8518_C++;
			field8517_A = Type924_h.Ticks + (ulong)((long)num * 1000L);
			return;
		}
		field8518_C = 0;
		if (P_1.field8588_A && P_1.field8586_b == "buang")
		{
			Method7466_A(P_0.Kind + " refused for good (" + P_1.field8585_B + ")");
			Method7477_a(P_0, P_1);
			return;
		}
		if (P_1.field8588_A && P_1.field8586_b == "perbarui")
		{
			P_0.HeldVersion = Type966_P.VersionName;
			Method7466_A(P_0.Kind + " waits for a newer game");
			Method7469_B();
			Type814_X.Method6304_A(field8519_A, delegate(Action action)
			{
				action();
			});
			return;
		}
		if (!P_1.field8588_A)
		{
			int field8582_A = P_1.field8582_A;
			if (field8582_A >= 400 && field8582_A < 500 && field8582_A != 429 && ++P_0.Foreign >= 3)
			{
				Method7466_A($"{P_0.Kind} dropped after {P_0.Foreign} answers that were not the server's ({P_1.field8582_A})");
				Method7477_a(P_0, P_1);
				return;
			}
		}
		P_0.Tries++;
		P_0.NotBefore = deviceNow + Math.Min(86400, Math.Max(P_1.field8587_a, Type924_h.Method7182_A(field8512_A, P_0.Tries - 1)));
		Method7469_B();
	}

	private static void Method7477_a(Type930_J P_0, Type961_O P_1)
	{
		field8514_A.Entries.Remove(P_0);
		Method7469_B();
		if (field8516_A.TryGetValue(P_0.Kind, out var value))
		{
			try
			{
				value(P_0, P_1);
			}
			catch (Exception ex)
			{
				GD.PushWarning("[Outbox] handler of " + P_0.Kind + ": " + ex);
			}
		}
		Type814_X.Method6304_A(field8519_A, delegate(Action action)
		{
			action();
		});
	}
}
