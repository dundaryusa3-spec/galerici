using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using Godot;
using Recovered_a;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type953_N
{
	private sealed class Type954_A
	{
		public string field8562_A;

		public string field8563_a;

		public int field8564_A;

		public readonly SortedDictionary<int, Type987_S> field8565_A = new SortedDictionary<int, Type987_S>();
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Type955_a
	{
		public static readonly Type955_a field8566_A = new Type955_a();

		internal void Method7549_A(Action P_0)
		{
			P_0();
		}

		internal void Method7550_a(Action P_0)
		{
			P_0();
		}

		internal void Method7551_B(Action P_0)
		{
			P_0();
		}
	}

	public static string field8549_A = "user://rank_kirim.json";

	private static readonly int[] field8550_A = new int[5] { 15, 60, 300, 900, 3600 };

	private static Type932_K field8551_A;

	private static readonly Dictionary<string, Type954_A> field8552_A = new Dictionary<string, Type954_A>();

	private static bool field8553_A;

	private static bool field8554_a;

	private static int field8555_A;

	private static int field8556_a;

	private static ulong field8557_A;

	private static string field8558_a;

	[CompilerGenerated]
	private static string field8559_B = "";

	[CompilerGenerated]
	private static int field8560_B;

	[CompilerGenerated]
	private static Action field8561_A;

	public static string MyName
	{
		[CompilerGenerated]
		get
		{
			return field8559_B;
		}
		[CompilerGenerated]
		private set
		{
			field8559_B = value;
		}
	}

	public static int Sent
	{
		[CompilerGenerated]
		get
		{
			return field8560_B;
		}
		[CompilerGenerated]
		private set
		{
			field8560_B = value;
		}
	}

	public static bool On
	{
		get
		{
			if (Type924_h.Method7175_a("rank"))
			{
				return Type898_F.Ready;
			}
			return false;
		}
	}

	public static int Waiting
	{
		get
		{
			int num = 0;
			foreach (Type954_A value in field8552_A.Values)
			{
				num += value.field8565_A.Count;
			}
			return num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field8561_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field8561_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field8561_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field8561_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method7527_A(string P_0)
	{
		GD.Print("[RankSync] " + P_0);
	}

	public static void Method7530_A()
	{
		field8552_A.Clear();
		field8553_A = (field8554_a = false);
		field8555_A = 0;
		field8557_A = 0uL;
		field8558_a = null;
		field8556_a++;
		MyName = "";
		Sent = 0;
		field8551_A = null;
		try
		{
			if (FileAccess.FileExists(field8549_A))
			{
				field8551_A = JsonSerializer.Deserialize(FileAccess.GetFileAsString(field8549_A), Type935_l.Default.RankSentFile);
			}
		}
		catch (Exception ex)
		{
			Method7527_A("the file does not read and is started empty: " + ex.Message);
		}
		if (field8551_A == null)
		{
			field8551_A = new Type932_K();
		}
		Type932_K type932_K = field8551_A;
		if (type932_K.Shops == null)
		{
			Dictionary<string, int> dictionary = (type932_K.Shops = new Dictionary<string, int>());
		}
	}

	public static void Method7531_a()
	{
		field8551_A = null;
		field8552_A.Clear();
		field8553_A = false;
		field8556_a++;
	}

	private static void Method7532_B()
	{
		if (field8551_A == null)
		{
			return;
		}
		try
		{
			Type1041_u.Method9933_a(field8549_A, JsonSerializer.Serialize(field8551_A, Type935_l.Default.RankSentFile));
		}
		catch (Exception ex)
		{
			Method7527_A("cannot write " + field8549_A + ": " + ex.Message);
		}
	}

	public static int Method7533_a(string P_0)
	{
		if (field8551_A == null || string.IsNullOrEmpty(P_0))
		{
			return 0;
		}
		if (field8551_A.Account != Type898_F.Id)
		{
			return 0;
		}
		if (!field8551_A.Shops.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return value;
	}

	private static void Method7534_A(string P_0, int P_1)
	{
		if (field8551_A != null)
		{
			if (field8551_A.Account != Type898_F.Id)
			{
				field8551_A.Account = Type898_F.Id;
				field8551_A.Shops.Clear();
			}
			if (!field8551_A.Shops.TryGetValue(P_0, out var value) || value < P_1)
			{
				field8551_A.Shops[P_0] = P_1;
				Method7532_B();
			}
		}
	}

	public static void Method7535_A(Type867_b P_0)
	{
		if (field8551_A == null || !Type966_P.Active)
		{
			return;
		}
		Type989_s type989_s = P_0?.Rank;
		if (type989_s == null || string.IsNullOrEmpty(type989_s.Shop) || type989_s.Log == null || type989_s.Log.Count == 0)
		{
			return;
		}
		int num = Method7533_a(type989_s.Shop);
		type989_s.Method7827_A(P_0, out var _);
		Type954_A type954_A = new Type954_A
		{
			field8562_A = type989_s.Shop,
			field8563_a = Type989_s.Method7789_A(P_0),
			field8564_A = type989_s.Marks
		};
		foreach (Type987_S item in type989_s.Log)
		{
			if (item != null && item.Prop1419_D > num && item.Prop1419_D >= 1)
			{
				type954_A.field8565_A[item.Prop1419_D] = item;
			}
		}
		if (type954_A.field8565_A.Count == 0)
		{
			field8552_A.Remove(type989_s.Shop);
		}
		else
		{
			field8552_A[type989_s.Shop] = type954_A;
		}
	}

	public static void Method7536_b()
	{
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			try
			{
				Method7535_A(Type1041_u.Method9925_D(i));
			}
			catch (Exception ex)
			{
				Method7527_A("slot " + i + ": " + ex.Message);
			}
		}
	}

	public static void Method7537_C()
	{
		if (field8551_A != null && On && Type792_W.Looked && !(field8558_a == Type898_F.Id))
		{
			field8558_a = Type898_F.Id;
			Method7536_b();
		}
	}

	public static void Method7538_c()
	{
		if (field8551_A == null || field8553_A || field8554_a || field8552_A.Count == 0 || !On || Type924_h.Ticks < field8557_A || Type898_F.Ticket == null)
		{
			return;
		}
		Type954_A type954_A = null;
		using (Dictionary<string, Type954_A>.ValueCollection.Enumerator enumerator = field8552_A.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				type954_A = enumerator.Current;
			}
		}
		int num = Method7533_a(type954_A.field8562_A);
		Type987_S type987_S = null;
		foreach (KeyValuePair<int, Type987_S> item in type954_A.field8565_A)
		{
			if (item.Key > num)
			{
				type987_S = item.Value;
				break;
			}
		}
		if (type987_S == null)
		{
			field8552_A.Remove(type954_A.field8562_A);
		}
		else
		{
			Method7539_A(type954_A, type987_S);
		}
	}

	private static void Method7539_A(Type954_A P_0, Type987_S P_1)
	{
		RankDayRequest rankDayRequest = new RankDayRequest
		{
			AccountId = Type898_F.Id,
			ShopId = P_0.field8562_A,
			Day = P_1.Prop1419_D,
			Level = P_0.field8563_a,
			Marks = P_0.field8564_A,
			Net = P_1.Prop1420_N,
			PlaySeconds = P_1.Prop1421_P,
			Hand = P_1.Prop1422_H,
			Perfect = P_1.Prop1423_F
		};
		foreach (var item in P_1.Method7779_A())
		{
			List<RankJob> jobs = rankDayRequest.Jobs;
			RankJob rankJob = new RankJob();
			(rankJob.Difficulty, rankJob.Stars, rankJob.Failed, rankJob.Warranty) = item;
			jobs.Add(rankJob);
		}
		field8553_A = true;
		int field8570_A = field8556_a;
		string field8571_A = Type898_F.Id;
		Type924_h.Method7179_A(new Type960_n
		{
			field8577_A = "POST",
			field8578_a = "/v1/rank/hari",
			field8579_B = Type966_P.Method7590_A(rankDayRequest, WireJson.Default.RankDayRequest)
		}, delegate(Type961_O type961_O)
		{
			if (field8570_A == field8556_a)
			{
				field8553_A = false;
				if (field8571_A != Type898_F.Id)
				{
					field8552_A.Clear();
					field8558_a = null;
				}
				else
				{
					Method7540_A(P_0, P_1, type961_O);
				}
			}
		}, true);
	}

	private static void Method7540_A(Type954_A P_0, Type987_S P_1, Type961_O P_2)
	{
		if (P_2.Ok)
		{
			RankDayResponse rankDayResponse = null;
			try
			{
				rankDayResponse = JsonSerializer.Deserialize(P_2.field8583_A, WireJson.Default.RankDayResponse);
			}
			catch (Exception)
			{
				rankDayResponse = null;
			}
			field8555_A = 0;
			Sent++;
			Method7541_A(P_0, Math.Max(P_1.Prop1419_D, rankDayResponse?.LastDay ?? 0));
		}
		else if (P_2.field8588_A && P_2.field8586_b == "buang")
		{
			if (P_2.field8585_B == "keaslian_ditolak")
			{
				field8554_a = true;
				Method7527_A("this device sends no days: " + P_2.field8585_B);
				return;
			}
			Method7527_A($"day {P_1.Prop1419_D} was refused for good ({P_2.field8585_B})");
			field8555_A = 0;
			Method7541_A(P_0, P_1.Prop1419_D);
		}
		else if (P_2.field8588_A && P_2.field8586_b == "perbarui")
		{
			field8554_a = true;
			Method7527_A("the server wants a newer game for the leaderboards");
		}
		else
		{
			if (P_2.field8585_B == "tiket_diperlukan")
			{
				Type898_F.Method7037_F();
			}
			int num = Math.Max(P_2.field8587_a, Type924_h.Method7182_A(field8550_A, field8555_A));
			field8555_A++;
			field8557_A = Type924_h.Ticks + (ulong)((long)num * 1000L);
		}
	}

	private static void Method7541_A(Type954_A P_0, int P_1)
	{
		Method7534_A(P_0.field8562_A, P_1);
		List<int> list = new List<int>();
		foreach (int key in P_0.field8565_A.Keys)
		{
			if (key <= P_1)
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			P_0.field8565_A.Remove(item);
		}
		if (P_0.field8565_A.Count == 0)
		{
			field8552_A.Remove(P_0.field8562_A);
		}
		Type814_X.Method6304_A(field8561_A, delegate(Action action)
		{
			action();
		});
	}

	public static void Method7542_A(string P_0, string P_1, Action<Type961_O, RankBoardResponse> P_2)
	{
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = ApiRoutes.RankBoard(P_0) + "?musim=" + Uri.EscapeDataString(P_1 ?? "sekarang")
		}, WireJson.Default.RankBoardResponse, delegate(Type961_O arg, RankBoardResponse arg2)
		{
			P_2?.Invoke(arg, arg2);
		});
	}

	public static void Method7543_B(Action P_0 = null)
	{
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = "/v1/akun"
		}, WireJson.Default.AccountResponse, delegate(Type961_O type961_O, AccountResponse accountResponse)
		{
			if (accountResponse != null && accountResponse.AccountId == Type898_F.Id && accountResponse.DisplayName != MyName)
			{
				MyName = accountResponse.DisplayName ?? "";
				Type814_X.Method6304_A(field8561_A, Type955_a.field8566_A.Method7550_a);
			}
			P_0?.Invoke();
		});
	}

	public static void Method7544_A(string P_0, Action<Type961_O> P_1)
	{
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "PUT",
			field8578_a = "/v1/akun/nama",
			field8579_B = Type966_P.Method7590_A(new NameRequest
			{
				Name = (P_0 ?? "")
			}, WireJson.Default.NameRequest)
		}, WireJson.Default.AccountResponse, delegate(Type961_O obj, AccountResponse accountResponse)
		{
			if (accountResponse != null)
			{
				MyName = accountResponse.DisplayName ?? "";
				Type814_X.Method6304_A(field8561_A, Type955_a.field8566_A.Method7551_B);
			}
			P_1?.Invoke(obj);
		});
	}
}
