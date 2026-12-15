using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using Godot;
using Recovered_I;
using Recovered_a;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type924_h
{


	private const int field8262_A = 250;

	private const int field8263_a = 1800;

	private const int field8264_B = 300;

	private static readonly int[] field8265_A = new int[4] { 15, 60, 300, 900 };

	private static ConfigResponse field8266_A;

	private static bool field8267_A;

	private static int field8268_b;

	private static ulong field8269_A;

	private static ulong field8270_a;

	private static ulong field8271_B;

	private static long field8272_A;

	private static long field8273_a;

	[CompilerGenerated]
	private static Action field8274_A;

	public static bool Active => Type966_P.Active;

	public static bool Ready => field8266_A != null;

	public static ulong Ticks => Time.GetTicksMsec() + (ulong)field8273_a;

	public static long Now => DeviceNow + field8272_A;

	public static long DeviceNow => DateTimeOffset.UtcNow.ToUnixTimeSeconds() + field8273_a / 1000;

	private static bool Dev => false;

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field8274_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field8274_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field8274_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field8274_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method7164_A(string P_0)
	{
		GD.Print("[Online] " + P_0);
	}

	internal static void Method7165_A()
	{
		Type814_X.Method6304_A(field8274_A, delegate(Action P_0)
		{
			P_0();
		});
	}

	public static void Method7169_A(Node P_0, string[] P_1)
	{
		if (Active || Type1045_v.Active || P_0 == null)
		{
			return;
		}
		string text = "https://servis-jaya-infra.sekolab.tech";
		string text2 = null;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!text.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !Dev)
			{
				GD.PushWarning("[Online] the server address is not https: no server in this build");
				return;
			}
			Type913_f type913_f = null;
			Method7171_A(text, new Type963_Q(P_0), text2, type913_f ?? Type914_G.Method7106_A());
			Method7164_A($"server {Type966_P.BaseUrl} as {Type966_P.PlatformName} {Type966_P.VersionName}" + ((Type914_G.Provider != null) ? (", proof of the app: " + Type914_G.Provider.Name) : ", no proof of the app on this device"));
			Type792_W.Method6034_a();
		}
	}

	public static void Method7171_A(string P_0, Type962_o P_1, string P_2, Type913_f P_3)
	{
		field8266_A = null;
		field8267_A = false;
		field8268_b = 0;
		field8269_A = (field8270_a = (field8271_B = 0uL));
		field8272_A = 0L;
		Type966_P.Method7586_A(P_0, P_1, P_2);
		Type898_F.Method6993_A();
		Type943_M.Method7467_A();
		Type953_N.Method7530_A();
		Type946_m.Method7497_A();
		Type914_G.Method7107_A(P_3);
	}

	public static void Method7172_a()
	{
		Type966_P.Method7587_A();
		field8266_A = null;
		field8267_A = false;
		field8273_a = 0L;
		field8272_A = 0L;
		Type898_F.Method6994_a();
		Type943_M.Method7468_a();
		Type953_N.Method7531_a();
		Type946_m.Method7498_a();
		Type914_G.Method7107_A(null);
	}

	public static void Method7173_B()
	{
		if (!Type966_P.Active)
		{
			return;
		}
		ulong ticks = Ticks;
		if (ticks < field8271_B)
		{
			return;
		}
		field8271_B = ticks + 250;
		try
		{
			Type914_G.Provider?.Virtual_A();
			if (!field8267_A && ticks >= field8269_A)
			{
				Method7178_C();
			}
			if (field8266_A == null || !Method7175_a("akun"))
			{
				return;
			}
			Type898_F.Method6998_C();
			if (Type898_F.Ready)
			{
				Type943_M.Method7474_b();
				if (Method7175_a("keaslian"))
				{
					Type914_G.Method7108_a();
				}
				Type953_N.Method7538_c();
				Type946_m.Method7501_b();
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Online] " + ex);
		}
	}

	public static void Method7174_b()
	{
		if (Type966_P.Active)
		{
			Type946_m.Method7502_C();
			if (!field8267_A && (field8266_A == null || Ticks - field8270_a > 300000))
			{
				field8269_A = 0uL;
			}
		}
	}

	public static bool Method7175_a(string P_0)
	{
		FeatureInfo featureInfo = Method7177_b(P_0);
		if (featureInfo != null && featureInfo.Enabled)
		{
			return !featureInfo.UpgradeRequired;
		}
		return false;
	}

	public static bool Method7176_B(string P_0)
	{
		FeatureInfo featureInfo = Method7177_b(P_0);
		if (featureInfo != null && featureInfo.Enabled)
		{
			return featureInfo.UpgradeRequired;
		}
		return false;
	}

	private static FeatureInfo Method7177_b(string P_0)
	{
		if (field8266_A?.Features == null)
		{
			return null;
		}
		foreach (FeatureInfo feature in field8266_A.Features)
		{
			if (feature != null && feature.Name == P_0)
			{
				return feature;
			}
		}
		return null;
	}

	private static void Method7178_C()
	{
		field8267_A = true;
		Type966_P.Method7589_A(new Type960_n
		{
			field8578_a = "/v1/konfigurasi"
		}, WireJson.Default.ConfigResponse, delegate(Type961_O P_0, ConfigResponse P_1)
		{
			field8267_A = false;
			if (Type966_P.Active)
			{
				if (P_1 == null)
				{
					int num = Math.Max(P_0.field8587_a, field8265_A[Math.Min(field8268_b, field8265_A.Length - 1)]);
					field8268_b++;
					field8269_A = Ticks + (ulong)((long)num * 1000L);
				}
				else
				{
					bool num2 = field8266_A == null;
					field8266_A = P_1;
					field8268_b = 0;
					field8270_a = Ticks;
					field8269_A = Ticks + 1800000;
					if (P_1.ServerTime > 0)
					{
						field8272_A = P_1.ServerTime - DeviceNow;
					}
					if (num2)
					{
						string text = "";
						foreach (FeatureInfo feature in P_1.Features)
						{
							if (feature != null)
							{
								text = text + ((text.Length > 0) ? ", " : "") + feature.Name + ((!feature.Enabled) ? " off" : (feature.UpgradeRequired ? " (needs a newer game)" : " on"));
							}
						}
						Method7164_A("features: " + ((text.Length > 0) ? text : "none") + ((Math.Abs(field8272_A) > 120) ? $"; the device's clock is {-field8272_A} s off" : ""));
					}
					Method7165_A();
				}
			}
		});
	}

	public static void Method7179_A(Type960_n P_0, Action<Type961_O> P_1, bool P_2 = false)
	{
		Method7180_A(P_0, P_1, P_2, false);
	}

	private static void Method7180_A(Type960_n P_0, Action<Type961_O> P_1, bool P_2, bool P_3)
	{
		Type898_F.Method6999_A(delegate(string text)
		{
			if (text == null)
			{
				P_1(Type966_P.Method7591_A(0, "", "no session"));
			}
			else
			{
				P_0.field8580_b = text;
				P_0.field8581_C = (P_2 ? Type898_F.Ticket : null);
				Type966_P.Method7588_A(P_0, delegate(Type961_O type961_O)
				{
					if (!P_3 && type961_O.field8586_b == "segarkan")
					{
						Type898_F.Method7000_A(false);
						Method7180_A(P_0, P_1, P_2, true);
					}
					else if (!P_3 && type961_O.field8586_b == "masuk_ulang")
					{
						Type898_F.Method7000_A(true);
						Method7180_A(P_0, P_1, P_2, true);
					}
					else
					{
						P_1(type961_O);
					}
				});
			}
		});
	}

	public static void Method7181_A<A>(Type960_n P_0, JsonTypeInfo<A> P_1, Action<Type961_O, A> P_2) where A : class
	{
		Method7179_A(P_0, delegate(Type961_O type961_O)
		{
			A val = null;
			if (type961_O.Ok)
			{
				try
				{
					val = JsonSerializer.Deserialize(type961_O.field8583_A, P_1);
				}
				catch (Exception)
				{
					val = null;
				}
				if (val == null)
				{
					type961_O = Type966_P.Method7591_A(0, "", "the answer of " + P_0.field8578_a + " does not read");
				}
			}
			P_2(type961_O, val);
		});
	}

	internal static int Method7182_A(int[] P_0, int P_1)
	{
		int num = P_0[Math.Clamp(P_1, 0, P_0.Length - 1)];
		return num + (int)(GD.Randf() * (float)num * 0.2f);
	}
}
