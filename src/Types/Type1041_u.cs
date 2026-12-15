using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Godot;
using Recovered_C;
using Recovered_b;
using Recovered_c;

namespace Recovered_B;

public static class Type1041_u
{
	public enum Source
	{
		None,
		Save,
		Unfinished,
		Previous,
		Morning
	}

	private const string field10984_A = ".tmp";

	private const string field10985_a = ".bak";

	private const string field10986_B = ".precloud";

	private static readonly JsonSerializerOptions field10987_A = Type992_T.Method7830_A(false);

	public const int field10988_A = 3;

	public const string field10989_b = "user://save_slot.txt";

	public static bool field10990_A;

	private static int field10991_a;

	[CompilerGenerated]
	private static Source field10992_A;

	public static int Slots
	{
		get
		{
			if (!Type1045_v.Active || field10990_A)
			{
				return 3;
			}
			return 1;
		}
	}

	public static int Slot
	{
		get
		{
			if (Slots == 1)
			{
				return 1;
			}
			if (field10991_a == 0)
			{
				field10991_a = Method9914_a();
			}
			return field10991_a;
		}
	}

	private static string Path => Method9915_a(Slot);

	private static string MorningPath => Method9916_B(Slot);

	public static Source LoadedFrom
	{
		[CompilerGenerated]
		get
		{
			return field10992_A;
		}
		[CompilerGenerated]
		private set
		{
			field10992_A = value;
		}
	}

	public static bool HasSave => Method9924_c(Slot);

	public static void Method9912_A(int P_0)
	{
		if (Slots != 1)
		{
			P_0 = Math.Clamp(P_0, 1, Slots);
			if (P_0 != field10991_a)
			{
				field10991_a = P_0;
				Method9933_a("user://save_slot.txt", P_0.ToString());
			}
		}
	}

	public static int Method9913_A()
	{
		field10991_a = 0;
		return Slot;
	}

	private static int Method9914_a()
	{
		int num = 1;
		try
		{
			if (Godot.FileAccess.FileExists("user://save_slot.txt"))
			{
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open("user://save_slot.txt", Godot.FileAccess.ModeFlags.Read);
				if (fileAccess != null && int.TryParse(fileAccess.GetAsText().Trim(), out var result))
				{
					num = Math.Clamp(result, 1, 3);
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Save] cannot read the slot: " + ex.Message);
		}
		if (Method9924_c(num))
		{
			return num;
		}
		for (int i = 1; i <= 3; i++)
		{
			if (Method9924_c(i))
			{
				return i;
			}
		}
		return num;
	}

	private static string Method9915_a(int P_0)
	{
		if (P_0 > 1)
		{
			return $"user://save{P_0}.json";
		}
		return "user://save.json";
	}

	private static string Method9916_B(int P_0)
	{
		if (P_0 > 1)
		{
			return $"user://save{P_0}_morning.json";
		}
		return "user://save_morning.json";
	}

	private static string[] Method9919_b(int P_0)
	{
		return new string[4]
		{
			Method9915_a(P_0),
			Method9915_a(P_0) + ".tmp",
			Method9915_a(P_0) + ".bak",
			Method9916_B(P_0)
		};
	}

	public static string[] Method9920_C(int P_0)
	{
		return new string[6]
		{
			Method9915_a(P_0),
			Method9916_B(P_0),
			Method9915_a(P_0) + ".tmp",
			Method9916_B(P_0) + ".tmp",
			Method9915_a(P_0) + ".bak",
			Method9915_a(P_0) + ".precloud"
		};
	}

	public static bool Method9924_c(int P_0)
	{
		string[] array = Method9919_b(P_0);
		for (int i = 0; i < array.Length; i++)
		{
			if (Godot.FileAccess.FileExists(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static Type867_b Method9925_D(int P_0)
	{
		if (P_0 < 1 || P_0 > Slots)
		{
			return null;
		}
		string[] array = Method9919_b(P_0);
		for (int i = 0; i < array.Length; i++)
		{
			Type867_b type867_b = Method9939_a(array[i]);
			if (type867_b != null)
			{
				return type867_b;
			}
		}
		return null;
	}

	public static int Method9926_B()
	{
		for (int i = 1; i <= Slots; i++)
		{
			if (!Method9924_c(i))
			{
				return i;
			}
		}
		return 0;
	}

	private static string Method9927_A(Type867_b P_0)
	{
		if (Type1045_v.Active && P_0 != null)
		{
			P_0.Uji = true;
		}
		return JsonSerializer.Serialize(P_0, field10987_A);
	}

	public static bool Method9928_a(Type867_b P_0)
	{
		try
		{
			return Method9931_A(Path, Method9927_A(P_0), true);
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] failed: " + ex);
			return false;
		}
	}

	public static bool Method9929_A(int P_0, Type867_b P_1)
	{
		if (P_0 < 1 || P_0 > 3 || P_1 == null)
		{
			return false;
		}
		try
		{
			return Method9931_A(Method9915_a(P_0), Method9927_A(P_1), true);
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] failed: " + ex);
			return false;
		}
	}

	public static bool Method9930_B(Type867_b P_0)
	{
		try
		{
			string text = Method9927_A(P_0);
			bool flag = Method9931_A(Path, text, true);
			return Method9931_A(MorningPath, text, false) && flag;
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] failed: " + ex);
			return false;
		}
	}

	private static bool Method9931_A(string P_0, string P_1, bool P_2)
	{
		P_1 = Type1038_t.Method9850_B(P_1);
		string text = P_0 + ".tmp";
		Method9932_A(text, P_1);
		string text2 = ProjectSettings.GlobalizePath(text);
		string text3 = ProjectSettings.GlobalizePath(P_0);
		if (P_2 && Godot.FileAccess.FileExists(P_0))
		{
			Error error = DirAccess.RenameAbsolute(text3, ProjectSettings.GlobalizePath(P_0 + ".bak"));
			if (error != Error.Ok)
			{
				GD.PushWarning($"[Save] cannot keep the previous {P_0} ({error})");
			}
		}
		Error error2 = DirAccess.RenameAbsolute(text2, text3);
		if (error2 == Error.Ok)
		{
			return true;
		}
		GD.PushWarning($"[Save] cannot replace {P_0} ({error2}): writing it directly");
		Method9932_A(P_0, P_1);
		return true;
	}

	private static void Method9932_A(string P_0, string P_1)
	{
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(P_1);
			using FileStream fileStream = new FileStream(ProjectSettings.GlobalizePath(P_0), FileMode.Create, System.IO.FileAccess.Write, FileShare.None);
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush(flushToDisk: true);
			return;
		}
		catch (Exception ex)
		{
			GD.PushWarning($"[Save] cannot write {P_0} through .NET ({ex.Message}): using the engine");
		}
		using Godot.FileAccess fileAccess = Godot.FileAccess.Open(P_0, Godot.FileAccess.ModeFlags.Write);
		if (fileAccess == null)
		{
			throw new Exception($"cannot open {P_0}: {Godot.FileAccess.GetOpenError()}");
		}
		fileAccess.StoreString(P_1);
		fileAccess.Flush();
	}

	public static bool Method9933_a(string P_0, string P_1)
	{
		try
		{
			Method9932_A(P_0 + ".tmp", P_1);
			try
			{
				File.Move(ProjectSettings.GlobalizePath(P_0 + ".tmp"), ProjectSettings.GlobalizePath(P_0), overwrite: true);
			}
			catch (Exception ex)
			{
				GD.PushWarning($"[Save] cannot replace {P_0} ({ex.Message}): writing it directly");
				Method9932_A(P_0, P_1);
			}
			return true;
		}
		catch (Exception ex2)
		{
			GD.PushWarning("[Save] cannot write " + P_0 + ": " + ex2.Message);
			return false;
		}
	}

	public static Type867_b Method9934_b()
	{
		string[] array = Method9919_b(Slot);
		for (int i = 0; i < array.Length; i++)
		{
			Type867_b type867_b = Method9939_a(array[i]);
			if (type867_b != null)
			{
				LoadedFrom = (Source)(i + 1);
				if (i > 0)
				{
					GD.PushWarning($"[Save] {array[0]} is missing or damaged: loaded {array[i]} instead");
				}
				return type867_b;
			}
		}
		LoadedFrom = Source.None;
		return null;
	}

	public static Type867_b Method9935_C()
	{
		Type867_b type867_b = Method9939_a(MorningPath) ?? Method9939_a(MorningPath + ".tmp") ?? Method9934_b();
		if (type867_b != null)
		{
			type867_b.Resume = null;
		}
		return type867_b;
	}

	public static void Method9936_c()
	{
		if (Godot.FileAccess.FileExists(Path + ".bak"))
		{
			DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(Path + ".bak"));
		}
	}

	public static void Method9937_D()
	{
		try
		{
			if (Godot.FileAccess.FileExists(MorningPath))
			{
				string asText;
				using (Godot.FileAccess fileAccess = Godot.FileAccess.Open(MorningPath, Godot.FileAccess.ModeFlags.Read))
				{
					asText = fileAccess.GetAsText();
				}
				if (Type1038_t.Method9856_A(asText, out var text) && !string.IsNullOrWhiteSpace(text))
				{
					Method9931_A(Path, text, false);
					Method9936_c();
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] cannot go back to the morning save: " + ex);
		}
	}

	private static string Method9938_A(string P_0)
	{
		try
		{
			if (!Godot.FileAccess.FileExists(P_0))
			{
				return null;
			}
			using Godot.FileAccess fileAccess = Godot.FileAccess.Open(P_0, Godot.FileAccess.ModeFlags.Read);
			return fileAccess?.GetAsText();
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Save] cannot read " + P_0 + ": " + ex.Message);
			return null;
		}
	}

	private static Type867_b Method9939_a(string P_0)
	{
		return Method9944_B(Method9938_A(P_0), P_0);
	}

	public static bool Method9940_A(int P_0, out string P_1, out string P_2)
	{
		P_1 = null;
		P_2 = "";
		string[] array = Method9919_b(P_0);
		foreach (string text in array)
		{
			string text2 = Method9938_A(text);
			if (text2 != null)
			{
				Type867_b type867_b = Method9944_B(text2, text);
				if (type867_b != null)
				{
					P_1 = (Type1038_t.Method9848_A(text2) ? text2 : Type1038_t.Method9850_B(JsonSerializer.Serialize(type867_b, field10987_A)));
					break;
				}
			}
		}
		if (P_1 == null)
		{
			return false;
		}
		string text3 = Method9938_A(Method9916_B(P_0));
		if (text3 != null && Method9944_B(text3, Method9916_B(P_0)) != null)
		{
			P_2 = text3;
		}
		return true;
	}

	public static Type867_b Method9941_B(string P_0)
	{
		return Method9944_B(P_0, "the cloud copy");
	}

	public static Type867_b Method9942_b(Type867_b P_0)
	{
		return Method9944_B(Type1038_t.Method9850_B(JsonSerializer.Serialize(P_0, field10987_A)), "a round trip");
	}

	public static bool Method9943_A(int P_0, string P_1, string P_2)
	{
		try
		{
			if (!Type1038_t.Method9856_A(P_1, out var text) || Method9941_B(P_1) == null)
			{
				return false;
			}
			string text2 = Method9915_a(P_0);
			string text3 = ProjectSettings.GlobalizePath(text2);
			string text4 = ProjectSettings.GlobalizePath(text2 + ".precloud");
			if (Godot.FileAccess.FileExists(text2))
			{
				if (Godot.FileAccess.FileExists(text2 + ".precloud"))
				{
					DirAccess.RemoveAbsolute(text4);
				}
				DirAccess.RenameAbsolute(text3, text4);
			}
			string[] array = new string[4]
			{
				text2 + ".tmp",
				text2 + ".bak",
				Method9916_B(P_0),
				Method9916_B(P_0) + ".tmp"
			};
			foreach (string path in array)
			{
				if (Godot.FileAccess.FileExists(path))
				{
					DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(path));
				}
			}
			Method9931_A(text2, text, false);
			if (!string.IsNullOrEmpty(P_2) && Type1038_t.Method9856_A(P_2, out var text5) && Method9941_B(P_2) != null)
			{
				Method9931_A(Method9916_B(P_0), text5, false);
			}
			return true;
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] cannot take the cloud copy into slot " + P_0 + ": " + ex);
			return false;
		}
	}

	private static Type867_b Method9944_B(string P_0, string P_1)
	{
		try
		{
			if (P_0 == null)
			{
				return null;
			}
			if (!Type1038_t.Method9856_A(P_0, out var json))
			{
				return null;
			}
			Type867_b type867_b = JsonSerializer.Deserialize<Type867_b>(json, field10987_A);
			if (type867_b == null)
			{
				return null;
			}
			Type867_b type867_b2 = type867_b;
			if (type867_b2.Inventory == null)
			{
				Dictionary<string, int> dictionary = (type867_b2.Inventory = new Dictionary<string, int>());
			}
			type867_b2 = type867_b;
			if (type867_b2.ToolLevels == null)
			{
				Dictionary<string, int> dictionary = (type867_b2.ToolLevels = new Dictionary<string, int>());
			}
			type867_b2 = type867_b;
			if (type867_b2.Upgrades == null)
			{
				List<string> list = (type867_b2.Upgrades = new List<string>());
			}
			type867_b2 = type867_b;
			if (type867_b2.Tickets == null)
			{
				List<Type863_A> list3 = (type867_b2.Tickets = new List<Type863_A>());
			}
			type867_b2 = type867_b;
			if (type867_b2.Pickups == null)
			{
				List<Type865_a> list5 = (type867_b2.Pickups = new List<Type865_a>());
			}
			type867_b2 = type867_b;
			if (type867_b2.Flags == null)
			{
				Dictionary<string, bool> dictionary4 = (type867_b2.Flags = new Dictionary<string, bool>());
			}
			type867_b2 = type867_b;
			if (type867_b2.Staff == null)
			{
				Dictionary<string, Type1201_B> dictionary6 = (type867_b2.Staff = new Dictionary<string, Type1201_B>());
			}
			type867_b2 = type867_b;
			if (type867_b2.History == null)
			{
				List<Type866_B> list7 = (type867_b2.History = new List<Type866_B>());
			}
			type867_b2 = type867_b;
			Type1324_z type1324_z;
			if (type867_b2.Pos == null)
			{
				type1324_z = (type867_b2.Pos = new Type1324_z());
			}
			type1324_z = type867_b.Pos;
			if (type1324_z.MinStock == null)
			{
				Dictionary<string, int> dictionary = (type1324_z.MinStock = new Dictionary<string, int>());
			}
			type867_b2 = type867_b;
			Type1214_e type1214_e;
			if (type867_b2.Absen == null)
			{
				type1214_e = (type867_b2.Absen = new Type1214_e());
			}
			type1214_e = type867_b.Absen;
			if (type1214_e.HiredDay == null)
			{
				Dictionary<string, int> dictionary = (type1214_e.HiredDay = new Dictionary<string, int>());
			}
			type1214_e = type867_b.Absen;
			if (type1214_e.Leaves == null)
			{
				List<Type1213_E> list9 = (type1214_e.Leaves = new List<Type1213_E>());
			}
			type1214_e = type867_b.Absen;
			if (type1214_e.Log == null)
			{
				List<Type1212_d> list11 = (type1214_e.Log = new List<Type1212_d>());
			}
			type867_b2 = type867_b;
			Type1348_L type1348_L;
			if (type867_b2.Trx == null)
			{
				type1348_L = (type867_b2.Trx = new Type1348_L());
			}
			type1348_L = type867_b.Trx;
			if (type1348_L.Log == null)
			{
				List<Type1346_K> list13 = (type1348_L.Log = new List<Type1346_K>());
			}
			type1348_L = type867_b.Trx;
			if (type1348_L.Forced == null)
			{
				Dictionary<int, Type1342_i> dictionary10 = (type1348_L.Forced = new Dictionary<int, Type1342_i>());
			}
			type867_b.Trx.Log.RemoveAll((Type1346_K type1346_K) => type1346_K == null);
			type867_b2 = type867_b;
			Type1296_Q type1296_Q;
			if (type867_b2.Letter == null)
			{
				type1296_Q = (type867_b2.Letter = new Type1296_Q());
			}
			type1296_Q = type867_b.Letter;
			if (type1296_Q.Number == null)
			{
				string text = (type1296_Q.Number = "");
			}
			type1296_Q = type867_b.Letter;
			if (type1296_Q.Owned == null)
			{
				List<string> list = (type1296_Q.Owned = new List<string>());
			}
			type867_b2 = type867_b;
			Type1352_M type1352_M;
			if (type867_b2.Vlog == null)
			{
				type1352_M = (type867_b2.Vlog = new Type1352_M());
			}
			type1352_M = type867_b.Vlog;
			if (type1352_M.Code == null)
			{
				string text = (type1352_M.Code = "");
			}
			type1352_M = type867_b.Vlog;
			if (type1352_M.FakeCode == null)
			{
				string text = (type1352_M.FakeCode = "");
			}
			if (type867_b.Method6803_a("lantai2"))
			{
				Type1304_s loft = type867_b.Loft;
				if (loft == null || loft.ReadyDay <= 0)
				{
					type867_b2 = type867_b;
					if (type867_b2.Loft == null)
					{
						Type867_b type867_b3 = type867_b2;
						Type1304_s obj = new Type1304_s
						{
							PriceVer = 1
						};
						loft = obj;
						type867_b3.Loft = obj;
					}
					Type1304_s loft2 = type867_b.Loft;
					int boughtDay = (type867_b.Loft.ReadyDay = Math.Max(1, type867_b.Day));
					loft2.BoughtDay = boughtDay;
					type867_b.Method6805_A("resto_news");
					type867_b.Method6805_A("resto_news_seen");
				}
			}
			type867_b.Loft?.Method13098_a();
			type867_b2 = type867_b;
			if (type867_b2.Today == null)
			{
				Type867_b type867_b4 = type867_b2;
				Type866_B obj2 = new Type866_B
				{
					Day = type867_b.Day,
					RepStart = type867_b.Reputation
				};
				Type866_B type866_B = obj2;
				type867_b4.Today = obj2;
			}
			Type1093_E[] field11229_A = Type1082_a.field11229_A;
			foreach (Type1093_E type1093_E in field11229_A)
			{
				if (!type867_b.ToolLevels.ContainsKey(type1093_E.Id))
				{
					type867_b.ToolLevels[type1093_E.Id] = ((!type1093_E.Buy || !type867_b.Rintisan) ? 1 : 0);
				}
			}
			type867_b.Tickets.RemoveAll((Type863_A type863_A) => type863_A.Device == null || type863_A.Fault == null || type863_A.Customer == null);
			if (type867_b.Version < 2)
			{
				foreach (Type863_A ticket in type867_b.Tickets)
				{
					string text = ticket.FaultId;
					bool flag = ((text == "kipas_mati" || text == "kipas_lemah") ? true : false);
					if (flag && ticket.StepIndex >= 2)
					{
						ticket.StepIndex--;
						if (ticket.StepScores != null && ticket.StepScores.Count > 1)
						{
							ticket.StepScores.RemoveAt(1);
						}
					}
				}
				type867_b.Version = 2;
			}
			if (type867_b.Resume != null)
			{
				Type1331_D resume = type867_b.Resume;
				if (resume.Claims == null)
				{
					List<Type1268_H> list16 = (resume.Claims = new List<Type1268_H>());
				}
			}
			if (type867_b.Resume != null)
			{
				Type1331_D resume = type867_b.Resume;
				if (resume.DataBuyers == null)
				{
					List<Type1333_E> list18 = (resume.DataBuyers = new List<Type1333_E>());
				}
			}
			if (!Type1038_t.Method9848_A(P_0))
			{
				type867_b.Rank = Type989_s.Method7822_B(type867_b);
				type867_b.Rank.Method7821_A(Type989_s.Mark.Plain);
			}
			if (type867_b.Rank != null)
			{
				Type989_s rank = type867_b.Rank;
				if (rank.Nets == null)
				{
					List<long> list20 = (rank.Nets = new List<long>());
				}
				rank = type867_b.Rank;
				if (rank.Log == null)
				{
					List<Type987_S> list22 = (rank.Log = new List<Type987_S>());
				}
				rank = type867_b.Rank;
				if (rank.Shop == null)
				{
					string text = (rank.Shop = "");
				}
			}
			return type867_b;
		}
		catch (Exception ex)
		{
			GD.PushError("[Save] load of " + P_1 + " failed: " + ex);
			return null;
		}
	}

	public static string Method9945_d()
	{
		int num;
		return Method9946_A(out num);
	}

	public static string Method9946_A(out int P_0)
	{
		Type867_b type867_b = Method9934_b();
		int num;
		if (type867_b != null)
		{
			Type1331_D resume = type867_b.Resume;
			num = Math.Max(0, (resume != null && resume.DayClosed) ? type867_b.Day : (type867_b.Day - 1));
		}
		else
		{
			num = 0;
		}
		P_0 = num;
		if (type867_b != null)
		{
			return $"{Method9947_C(type867_b)} · {Type1077_y.Method10139_A(type867_b.Money)} · Level {type867_b.Level}";
		}
		return null;
	}

	public static string Method9947_C(Type867_b P_0)
	{
		if (P_0.Resume != null)
		{
			if (!P_0.Resume.DayClosed)
			{
				return Type870_c.Method6859_A("Hari {0}, {1}", P_0.Day, Type1077_y.Method10143_A(P_0.Minute));
			}
			return Type870_c.Method6859_A("Hari {0}", P_0.Day + 1);
		}
		return Type870_c.Method6859_A("Hari {0}", P_0.Day);
	}

	public static void Method9948_E()
	{
		Method9949_d(Slot);
	}

	public static void Method9949_d(int P_0)
	{
		string[] array = Method9920_C(P_0);
		foreach (string path in array)
		{
			if (Godot.FileAccess.FileExists(path))
			{
				DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(path));
			}
		}
	}
}
