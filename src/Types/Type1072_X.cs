using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Recovered_I;
using Recovered_J;
using ServisJaya;

namespace Recovered_B;

public static class Type1072_X
{
	[CompilerGenerated]
	private sealed class Type1073_A
	{
		public Action<BuyResult> field11184_A;

		internal void Method10125_A(BuyResult P_0)
		{
			if (!Busy)
			{
				return;
			}
			Busy = false;
			Method10101_A("the store answered: " + P_0);
			Method10107_a();
			try
			{
				field11184_A?.Invoke(P_0);
			}
			catch (Exception ex)
			{
				GD.PushError("[Support] after the purchase: " + ex);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type1074_a
	{
		public Action<bool> field11185_A;

		internal void Method10127_A(bool P_0)
		{
			if (!Busy)
			{
				return;
			}
			Busy = false;
			Method10101_A(P_0 ? "the store listed the purchases" : "the store did not answer");
			Method10107_a();
			try
			{
				field11185_A?.Invoke(P_0);
			}
			catch (Exception ex)
			{
				GD.PushError("[Support] after the restore: " + ex);
			}
		}
	}

	public static Type1071_w field11175_A;

	[CompilerGenerated]
	private static SupportTier field11176_A;

	[CompilerGenerated]
	private static Action field11177_A;

	[CompilerGenerated]
	private static bool field11178_A;

	private const string field11179_A = "user://support.cfg";

	private const string field11180_a = "support";

	public static readonly SupportTier[] field11181_A = new SupportTier[4]
	{
		SupportTier.Kopi,
		SupportTier.Sponsor,
		SupportTier.Penuh,
		SupportTier.Juragan
	};

	public static Action<string> field11182_A;

	public static string field11183_B;

	public static bool Configured => field11175_A != null;

	public static SupportTier Tier
	{
		[CompilerGenerated]
		get
		{
			return field11176_A;
		}
		[CompilerGenerated]
		private set
		{
			field11176_A = value;
		}
	}

	public static bool AutoSponsor => Tier >= SupportTier.Sponsor;

	public static bool NoVideo => Tier >= SupportTier.Penuh;

	public static bool Gold => Tier >= SupportTier.Juragan;

	public static bool Busy
	{
		[CompilerGenerated]
		get
		{
			return field11178_A;
		}
		[CompilerGenerated]
		private set
		{
			field11178_A = value;
		}
	}

	public static bool Ready
	{
		get
		{
			try
			{
				return field11175_A != null && field11175_A.Ready;
			}
			catch (Exception ex)
			{
				Method10101_A("ready: " + ex.Message);
				return false;
			}
		}
	}

	public static string SaweriaUrl => field11183_B ?? "https://saweria.co/iniadil";

	public static bool SaweriaAvailable
	{
		get
		{
			if (!Type976_p.PhoneBuild && !string.IsNullOrEmpty(SaweriaUrl))
			{
				if (Type1045_v.Active)
				{
					return field11182_A != null;
				}
				return true;
			}
			return false;
		}
	}

	public static bool Offerable
	{
		get
		{
			if (!Ready && Tier <= SupportTier.None)
			{
				return SaweriaAvailable;
			}
			return true;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field11177_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field11177_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field11177_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field11177_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method10101_A(string P_0)
	{
		GD.Print("[Support] " + P_0);
	}

	public static string Method10102_A(SupportTier P_0)
	{
		return P_0 switch
		{
			SupportTier.Kopi => Type870_c.Method6860_d("Sumbang Timah Solder"), 
			SupportTier.Sponsor => Type870_c.Method6860_d("Sponsor Tetap"), 
			SupportTier.Penuh => Type870_c.Method6860_d("Mitra Bengkel"), 
			SupportTier.Juragan => Type870_c.Method6860_d("Juragan Bengkel"), 
			_ => "", 
		};
	}

	public static void Method10103_A(string[] P_0 = null)
	{
		if (field11175_A == null && !Type1045_v.Active)
		{
			Tier = Method10121_D();
			if (Tier != SupportTier.None)
			{
				Method10101_A("this device remembers the package " + Tier);
			}
			field11175_A = Method10104_A();
			Method10109_b();
		}
	}

	public static Type1071_w Method10104_A()
	{
		if (!Type976_p.IsIos)
		{
			return Type978_s.Method7698_B();
		}
		return Type1068_E.Method10070_B();
	}

	public static void Method10105_A(Type1071_w P_0, SupportTier P_1 = SupportTier.None)
	{
		field11175_A = P_0;
		Busy = false;
		Method10106_A(P_1, true);
	}

	private static void Method10106_A(SupportTier P_0, bool P_1 = false)
	{
		if (P_0 == Tier)
		{
			return;
		}
		SupportTier tier = Tier;
		Tier = P_0;
		if (P_1)
		{
			return;
		}
		Method10101_A($"package {tier} -> {P_0}");
		Method10122_b(P_0);
		try
		{
			field11177_A?.Invoke();
		}
		catch (Exception ex)
		{
			GD.PushError("[Support] after the change: " + ex);
		}
	}

	private static void Method10107_a()
	{
		if (field11175_A == null)
		{
			return;
		}
		try
		{
			SupportTier owned = field11175_A.Owned;
			if (field11175_A.OwnedExact)
			{
				Method10106_A(owned);
			}
			else if (owned > Tier)
			{
				Method10106_A(owned);
			}
		}
		catch (Exception ex)
		{
			Method10101_A("owned: " + ex.Message);
		}
	}

	public static void Method10108_B()
	{
		if (field11175_A != null)
		{
			try
			{
				field11175_A.Virtual_a();
			}
			catch (Exception ex)
			{
				Method10101_A("poll: " + ex.Message);
			}
			Method10107_a();
		}
	}

	public static void Method10109_b()
	{
		if (field11175_A == null)
		{
			return;
		}
		try
		{
			field11175_A.Virtual_A();
		}
		catch (Exception ex)
		{
			Method10101_A("refresh: " + ex.Message);
		}
	}

	public static string Method10111_a(SupportTier P_0)
	{
		try
		{
			return field11175_A?.Virtual_A(P_0);
		}
		catch (Exception ex)
		{
			Method10101_A("price: " + ex.Message);
			return null;
		}
	}

	public static bool Method10112_B(SupportTier P_0)
	{
		if (!Busy && P_0 > Tier && Ready)
		{
			return !string.IsNullOrEmpty(Method10111_a(P_0));
		}
		return false;
	}

	public static void Method10113_A(SupportTier P_0, Action<BuyResult> P_1)
	{
		Type1073_A CS_0024_003C_003E8__locals4 = new Type1073_A();
		CS_0024_003C_003E8__locals4.field11184_A = P_1;
		if (!Method10112_B(P_0))
		{
			CS_0024_003C_003E8__locals4.field11184_A?.Invoke(BuyResult.Failed);
			return;
		}
		Busy = true;
		Method10101_A("buying " + P_0);
		try
		{
			field11175_A.Virtual_A(P_0, delegate(BuyResult obj)
			{
				if (!Busy)
				{
					return;
				}
				Busy = false;
				Method10101_A("the store answered: " + obj);
				Method10107_a();
				try
				{
					CS_0024_003C_003E8__locals4.field11184_A?.Invoke(obj);
				}
				catch (Exception ex2)
				{
					GD.PushError("[Support] after the purchase: " + ex2);
				}
			});
		}
		catch (Exception ex)
		{
			Method10101_A("buy: " + ex.Message);
			CS_0024_003C_003E8__locals4.Method10125_A(BuyResult.Failed);
		}
	}

	public static void Method10114_A(Action<bool> P_0)
	{
		Type1074_a CS_0024_003C_003E8__locals4 = new Type1074_a();
		CS_0024_003C_003E8__locals4.field11185_A = P_0;
		if (field11175_A == null || Busy)
		{
			CS_0024_003C_003E8__locals4.field11185_A?.Invoke(obj: false);
			return;
		}
		Busy = true;
		Method10101_A("restoring purchases");
		try
		{
			field11175_A.Virtual_A(delegate(bool flag)
			{
				if (!Busy)
				{
					return;
				}
				Busy = false;
				Method10101_A(flag ? "the store listed the purchases" : "the store did not answer");
				Method10107_a();
				try
				{
					CS_0024_003C_003E8__locals4.field11185_A?.Invoke(flag);
				}
				catch (Exception ex2)
				{
					GD.PushError("[Support] after the restore: " + ex2);
				}
			});
		}
		catch (Exception ex)
		{
			Method10101_A("restore: " + ex.Message);
			CS_0024_003C_003E8__locals4.Method10127_A(false);
		}
	}

	public static void Method10117_C()
	{
		if (!SaweriaAvailable)
		{
			return;
		}
		Method10101_A("opening " + SaweriaUrl);
		if (field11182_A != null)
		{
			field11182_A(SaweriaUrl);
			return;
		}
		try
		{
			OS.ShellOpen(SaweriaUrl);
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Support] cannot open the page: " + ex.Message);
		}
	}

	private static string Method10119_c()
	{
		try
		{
			return OS.GetUniqueId() ?? "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	private static string Method10120_A(int P_0)
	{
		return Type1038_t.Method9849_a("support:" + P_0 + ":" + Method10119_c());
	}

	private static SupportTier Method10121_D()
	{
		try
		{
			ConfigFile configFile = new ConfigFile();
			if (configFile.Load("user://support.cfg") != Error.Ok)
			{
				return SupportTier.None;
			}
			int num = configFile.GetValue("support", "tier", 0).AsInt32();
			string text = configFile.GetValue("support", "seal", "").AsString();
			if (num <= 0 || num > 4)
			{
				return SupportTier.None;
			}
			if (text != Method10120_A(num))
			{
				Method10101_A("the note of this device does not match: ignored");
				return SupportTier.None;
			}
			return (SupportTier)num;
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Support] cannot read the note: " + ex.Message);
			return SupportTier.None;
		}
	}

	private static void Method10122_b(SupportTier P_0)
	{
		if (Type1045_v.Active)
		{
			return;
		}
		try
		{
			ConfigFile configFile = new ConfigFile();
			configFile.SetValue("support", "tier", (int)P_0);
			configFile.SetValue("support", "seal", Method10120_A((int)P_0));
			configFile.Save("user://support.cfg");
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Support] cannot write the note: " + ex.Message);
		}
	}
}
