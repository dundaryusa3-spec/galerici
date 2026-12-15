using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Godot;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type966_P
{

	[CompilerGenerated]
	private static string field8599_A = "";

	[CompilerGenerated]
	private static Type962_o field8600_A;

	[CompilerGenerated]
	private static string field8601_a = "desktop";

	[CompilerGenerated]
	private static string field8602_B = "";

	[CompilerGenerated]
	private static int field8603_A;

	public static string BaseUrl
	{
		[CompilerGenerated]
		get
		{
			return field8599_A;
		}
		[CompilerGenerated]
		private set
		{
			field8599_A = value;
		}
	}

	public static Type962_o Transport
	{
		[CompilerGenerated]
		get
		{
			return field8600_A;
		}
		[CompilerGenerated]
		private set
		{
			field8600_A = value;
		}
	}

	public static string PlatformName
	{
		[CompilerGenerated]
		get
		{
			return field8601_a;
		}
		[CompilerGenerated]
		private set
		{
			field8601_a = value;
		}
	}

	public static string VersionName
	{
		[CompilerGenerated]
		get
		{
			return field8602_B;
		}
		[CompilerGenerated]
		private set
		{
			field8602_B = value;
		}
	}

	public static int Build
	{
		[CompilerGenerated]
		get
		{
			return field8603_A;
		}
		[CompilerGenerated]
		private set
		{
			field8603_A = value;
		}
	}

	public static bool Active
	{
		get
		{
			if (Transport != null)
			{
				return BaseUrl.Length > 0;
			}
			return false;
		}
	}

	private static void Method7585_A(string P_0)
	{
		GD.Print("[Server] " + P_0);
	}

	public static void Method7586_A(string P_0, Type962_o P_1, string P_2 = null)
	{
		BaseUrl = (P_0 ?? "").Trim().TrimEnd('/');
		Transport = P_1;
		PlatformName = (Platforms.IsKnown(P_2) ? P_2 : (Type976_p.IsAndroid ? "android" : (Type976_p.IsIos ? "ios" : "desktop")));
		string text = "";
		try
		{
			text = ProjectSettings.GetSetting("application/config/version", "").AsString();
		}
		catch (Exception)
		{
		}
		VersionName = (GameVersion.TryParse(text, out var _) ? text : "");
		if (VersionName.Length == 0 && Active)
		{
			Method7585_A("the version name '" + text + "' is not one the server reads: features with a minimum version will be refused");
		}
	}

	public static void Method7587_A()
	{
		BaseUrl = "";
		Transport = null;
	}

	public static void Method7588_A(Type960_n P_0, Action<Type961_O> P_1)
	{
		if (!Active)
		{
			Callable.From(delegate
			{
				P_1(Method7591_A(0, "", "no server"));
			}).CallDeferred();
			return;
		}
		List<string> list = new List<string>
		{
			"Accept: application/json",
			"X-SJ-Platform: " + PlatformName
		};
		if (VersionName.Length > 0)
		{
			list.Add("X-SJ-Versi: " + VersionName);
		}
		if (Build > 0)
		{
			list.Add("X-SJ-Build: " + Build.ToString(CultureInfo.InvariantCulture));
		}
		if (P_0.field8579_B != null)
		{
			list.Add("Content-Type: application/json");
		}
		if (!string.IsNullOrEmpty(P_0.field8580_b))
		{
			list.Add("Authorization: Bearer " + P_0.field8580_b);
		}
		if (!string.IsNullOrEmpty(P_0.field8581_C))
		{
			list.Add("X-SJ-Tiket: " + P_0.field8581_C);
		}
		string field8605_A = P_0.field8577_A + " " + P_0.field8578_a;
		Transport.Virtual_A(BaseUrl + P_0.field8578_a, P_0.field8577_A, list.ToArray(), P_0.field8579_B, delegate(int num, string text, string text2)
		{
			Type961_O type961_O;
			try
			{
				type961_O = Method7591_A(num, text, text2);
			}
			catch (Exception ex)
			{
				type961_O = Method7591_A(0, "", "unreadable answer: " + ex.Message);
			}
			if (!type961_O.Ok)
			{
				Method7585_A(field8605_A + ": " + type961_O);
			}
			try
			{
				P_1(type961_O);
			}
			catch (Exception ex2)
			{
				GD.PushWarning("[Server] " + field8605_A + " handler: " + ex2);
			}
		});
	}

	public static void Method7589_A<A>(Type960_n P_0, JsonTypeInfo<A> P_1, Action<Type961_O, A> P_2) where A : class
	{
		Method7588_A(P_0, delegate(Type961_O type961_O)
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
					type961_O = Method7591_A(0, "", "the answer of " + P_0.field8578_a + " does not read");
				}
			}
			P_2(type961_O, val);
		});
	}

	public static string Method7590_A<A>(A P_0, JsonTypeInfo<A> P_1)
	{
		return JsonSerializer.Serialize(P_0, P_1);
	}

	public static Type961_O Method7591_A(int P_0, string P_1, string P_2)
	{
		Type961_O type961_O = new Type961_O
		{
			field8582_A = P_0,
			field8583_A = (P_1 ?? ""),
			field8584_a = P_2
		};
		if (P_0 <= 0)
		{
			type961_O.field8582_A = 0;
			Type961_O type961_O2 = type961_O;
			if (type961_O2.field8584_a == null)
			{
				type961_O2.field8584_a = "no answer";
			}
			type961_O.field8586_b = "ulang";
			return type961_O;
		}
		if (type961_O.Ok)
		{
			string text = type961_O.field8583_A.TrimStart();
			if (text.Length > 0 && text[0] != '{' && text[0] != '[')
			{
				return new Type961_O
				{
					field8582_A = 0,
					field8584_a = "status " + P_0 + " with a body that is not the server's",
					field8586_b = "ulang"
				};
			}
			return type961_O;
		}
		ErrorBody errorBody = null;
		try
		{
			if (type961_O.field8583_A.TrimStart().StartsWith("{", StringComparison.Ordinal))
			{
				errorBody = JsonSerializer.Deserialize(type961_O.field8583_A, WireJson.Default.ErrorBody);
			}
		}
		catch (Exception)
		{
			errorBody = null;
		}
		if (errorBody != null && !string.IsNullOrEmpty(errorBody.Code))
		{
			type961_O.field8588_A = true;
			type961_O.field8585_B = errorBody.Code;
			type961_O.field8589_C = errorBody.EntryTicket ?? "";
			type961_O.field8586_b = (Method7592_a(errorBody.Action) ? errorBody.Action : ErrorCodes.ActionFor(errorBody.Code));
			type961_O.field8587_a = Math.Clamp(errorBody.RetryAfterSeconds, 0, 86400);
			return type961_O;
		}
		type961_O.field8586_b = "ulang";
		return type961_O;
	}

	private static bool Method7592_a(string P_0)
	{
		switch (P_0)
		{
		case "ulang":
		case "buang":
		case "segarkan":
		case "masuk_ulang":
		case "perbarui":
			return true;
		default:
			return false;
		}
	}
}
