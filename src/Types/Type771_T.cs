using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Recovered_B;
using Recovered_C;

namespace Recovered_a;

public static class Type771_T
{
	public sealed class Type772_A
	{
		public int field7272_A;

		public long field7273_A;

		public string field7274_A = "";

		public int field7275_a;

		public string field7276_a = "";
	}

	public const int field7247_A = 5;

	public const double field7248_A = 2400.0;

	public const int field7249_a = 2;

	public const int field7250_B = 3;

	public const int field7251_b = 30;

	public const int field7252_C = 90;

	public const float field7253_A = 4f;

	public const string field7254_A = "";

	[CompilerGenerated]
	private static Type772_A field7255_A = new Type772_A();

	private const string field7256_a = "user://rate.cfg";

	private const string field7257_B = "rate";

	private const int field7258_c = 250;

	private const int field7259_D = 4000;

	private const int field7260_d = 20000;

	private static Type866_B field7261_A;

	private static bool field7262_A;

	private static GodotObject field7263_A;

	private static GodotObject field7264_a;

	private static GodotObject field7265_B;

	private static bool field7266_a;

	private static ulong field7267_A;

	private static ulong field7268_a;

	private static ulong field7269_B;

	private const string field7270_b = "/usr/lib/libobjc.A.dylib";

	private const string field7271_C = "/System/Library/Frameworks/StoreKit.framework/StoreKit";

	public static Type772_A Notes
	{
		[CompilerGenerated]
		get
		{
			return field7255_A;
		}
		[CompilerGenerated]
		private set
		{
			field7255_A = value;
		}
	}

	public static bool Supported
	{
		get
		{
			if (Type976_p.IsAndroid || Type976_p.IsIos)
			{
				return !Type1045_v.Active;
			}
			return false;
		}
	}

	public static bool CanOpenStore
	{
		get
		{
			if (Type1045_v.Active)
			{
				return false;
			}
			if (!Type976_p.IsAndroid)
			{
				if (Type976_p.IsIos)
				{
					return false;
				}
				return false;
			}
			return true;
		}
	}

	private static void Method5907_A(string P_0)
	{
		GD.Print("[Review] " + P_0);
	}

	public static void Method5909_A()
	{
		if (Type1045_v.Active)
		{
			return;
		}
		try
		{
			ConfigFile configFile = new ConfigFile();
			if (configFile.Load("user://rate.cfg") == Error.Ok)
			{
				Notes = new Type772_A
				{
					field7272_A = configFile.GetValue("rate", "asks", 0).AsInt32(),
					field7273_A = configFile.GetValue("rate", "last_unix", 0L).AsInt64(),
					field7274_A = configFile.GetValue("rate", "last_version", "").AsString(),
					field7275_a = configFile.GetValue("rate", "open_days", 0).AsInt32(),
					field7276_a = configFile.GetValue("rate", "last_open_day", "").AsString()
				};
			}
			string text = DateTime.Now.ToString("yyyy-MM-dd");
			if (Notes.field7276_a != text)
			{
				Notes.field7276_a = text;
				Notes.field7275_a++;
				Method5910_a();
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Review] cannot read the counts: " + ex.Message);
		}
	}

	private static void Method5910_a()
	{
		if (Type1045_v.Active)
		{
			return;
		}
		try
		{
			ConfigFile configFile = new ConfigFile();
			configFile.SetValue("rate", "asks", Notes.field7272_A);
			configFile.SetValue("rate", "last_unix", Notes.field7273_A);
			configFile.SetValue("rate", "last_version", Notes.field7274_A);
			configFile.SetValue("rate", "open_days", Notes.field7275_a);
			configFile.SetValue("rate", "last_open_day", Notes.field7276_a);
			configFile.Save("user://rate.cfg");
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Review] cannot write the counts: " + ex.Message);
		}
	}

	private static string Method5911_B()
	{
		try
		{
			return ProjectSettings.GetSetting("application/config/version", "").AsString();
		}
		catch (Exception)
		{
			return "";
		}
	}

	public static bool Method5912_A(Type867_b P_0, Type866_B P_1, out string P_2)
	{
		P_2 = null;
		if (P_1 == null || P_0 == null)
		{
			P_2 = "no day";
		}
		else if (P_1.Net <= 0)
		{
			P_2 = "no profit";
		}
		else if (P_1.StarsCount == 0 || P_1.AvgStars < 4f)
		{
			P_2 = "stars below " + 4f;
		}
		else if (P_1.Failed > 0)
		{
			P_2 = "a repair failed";
		}
		else if (P_1.EventCost > 0)
		{
			P_2 = "the day had trouble that cost money";
		}
		else if (P_1.RepEnd < P_1.RepStart)
		{
			P_2 = "the reputation went down";
		}
		else
		{
			Type1269_h conflict = P_0.Conflict;
			if (conflict != null && conflict.DebtOverdue)
			{
				P_2 = "an instalment is overdue";
			}
		}
		return P_2 == null;
	}

	public static bool Method5913_A(Type772_A P_0, Type867_b P_1, Type866_B P_2, long P_3, string P_4, out string P_5)
	{
		P_5 = null;
		if (P_0 == null || P_1 == null || P_2 == null)
		{
			P_5 = "nothing to judge";
			return false;
		}
		string text;
		if (P_0.field7272_A >= 3)
		{
			P_5 = "asked " + 3 + " times already";
		}
		else if (P_0.field7275_a < 2)
		{
			P_5 = "the app was opened on fewer than " + 2 + " dates";
		}
		else if (P_2.Day < 5)
		{
			P_5 = "before day " + 5;
		}
		else if (P_1.PlaySeconds < 2400.0)
		{
			P_5 = "played too short";
		}
		else if (P_0.field7272_A > 0 && P_0.field7274_A == P_4)
		{
			P_5 = "this version has asked";
		}
		else if (P_0.field7272_A > 0 && P_3 - P_0.field7273_A < (long)((P_0.field7272_A >= 2) ? 90 : 30) * 86400L)
		{
			P_5 = "the last ask is too recent";
		}
		else if (!Method5912_A(P_1, P_2, out text))
		{
			P_5 = "not a good day: " + text;
		}
		return P_5 == null;
	}

	public static void Method5914_A(Type867_b P_0, Type866_B P_1)
	{
		field7261_A = null;
		if (Supported && !field7262_A)
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			if (!Method5913_A(Notes, P_0, P_1, num, Method5911_B(), out var text))
			{
				Method5907_A("day " + (P_1?.Day ?? 0) + ": no (" + text + ")");
			}
			else
			{
				field7261_A = P_1;
				Method5907_A("day " + P_1.Day + " was a good one: the morning may ask");
				Method5920_d();
			}
		}
	}

	public static void Method5915_A(Type866_B P_0)
	{
		Type866_B type866_B = field7261_A;
		field7261_A = null;
		if (type866_B == null || !Supported || field7262_A)
		{
			Method5919_D();
		}
		else if (type866_B != P_0 || (type866_B.Sponsor != 0L && !type866_B.SponsorAuto))
		{
			Method5907_A("not this morning (the sponsor's video was watched): a later good day");
			Method5919_D();
		}
		else
		{
			Method5917_C();
		}
	}

	public static void Method5916_b()
	{
		if (field7264_a == null && !field7266_a)
		{
			return;
		}
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field7269_B)
		{
			return;
		}
		field7269_B = ticksMsec + 250;
		try
		{
			if (field7264_a != null)
			{
				if (!field7264_a.Call("isComplete").AsBool())
				{
					if (field7266_a ? (ticksMsec - field7268_a > 4000) : (ticksMsec - field7267_A > 20000))
					{
						Method5907_A("no answer from Google Play");
						Method5919_D();
					}
					return;
				}
				if (!field7264_a.Call("isSuccessful").AsBool())
				{
					GodotObject godotObject = field7264_a.Call("getException").AsGodotObject();
					Method5907_A("Google Play has no sheet for this copy (" + ((godotObject != null) ? godotObject.Call("toString").AsString() : "request failed") + ")");
					Method5919_D();
					return;
				}
				field7265_B = field7264_a.Call("getResult").AsGodotObject();
				field7264_a = null;
				if (Method5922_A(out var text) || field7265_B == null)
				{
					Method5907_A("getResult: " + text);
					Method5919_D();
					return;
				}
			}
			if (field7266_a && field7265_B != null)
			{
				Method5921_E();
			}
		}
		catch (Exception ex)
		{
			Method5907_A("not available: " + ex.Message);
			Method5919_D();
		}
	}

	private static void Method5917_C()
	{
		if (Type976_p.IsIos)
		{
			if (Method5932_e())
			{
				Method5918_c();
			}
		}
		else if (!Type976_p.IsAndroid || field7263_A == null)
		{
			Method5919_D();
		}
		else
		{
			field7266_a = true;
			field7268_a = Time.GetTicksMsec();
			field7269_B = 0uL;
			Method5916_b();
		}
	}

	private static void Method5918_c()
	{
		field7262_A = true;
		Notes.field7272_A++;
		Notes.field7273_A = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		Notes.field7274_A = Method5911_B();
		Method5910_a();
		Method5907_A("the store was asked for its rating sheet (" + Notes.field7272_A + " of " + 3 + ")");
	}

	private static void Method5919_D()
	{
		field7263_A = null;
		field7264_a = null;
		field7265_B = null;
		field7266_a = false;
	}

	private static void Method5920_d()
	{
		if (!Type976_p.IsAndroid)
		{
			return;
		}
		Method5919_D();
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				Method5907_A("no AndroidRuntime singleton");
				return;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject();
			JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.play.core.review.ReviewManagerFactory");
			if (godotObject == null || javaClass == null)
			{
				Method5907_A("no application context / review library");
				return;
			}
			field7263_A = javaClass.Call("create", godotObject).AsGodotObject();
			if (Method5922_A(out var text) || field7263_A == null)
			{
				Method5907_A("ReviewManagerFactory.create: " + text);
				Method5919_D();
				return;
			}
			field7264_a = field7263_A.Call("requestReviewFlow").AsGodotObject();
			if (Method5922_A(out text) || field7264_a == null)
			{
				Method5907_A("requestReviewFlow: " + text);
				Method5919_D();
			}
			else
			{
				field7267_A = Time.GetTicksMsec();
				field7269_B = field7267_A + 250;
			}
		}
		catch (Exception ex)
		{
			Method5907_A("not available: " + ex.Message);
			Method5919_D();
		}
	}

	private static void Method5921_E()
	{
		GodotObject godotObject = field7263_A;
		GodotObject godotObject2 = field7265_B;
		Method5919_D();
		GodotObject godotObject3 = Engine.GetSingleton("AndroidRuntime").Call("getActivity").AsGodotObject();
		if (godotObject3 == null || godotObject == null)
		{
			Method5907_A("no activity");
			return;
		}
		godotObject.Call("launchReviewFlow", godotObject3, godotObject2);
		if (Method5922_A(out var text))
		{
			Method5907_A("launchReviewFlow: " + text);
		}
		else
		{
			Method5918_c();
		}
	}

	private static bool Method5922_A(out string P_0)
	{
		P_0 = "";
		JavaObject exception = JavaClassWrapper.GetException();
		if (exception == null)
		{
			return false;
		}
		try
		{
			P_0 = exception.Call("toString").AsString();
		}
		catch
		{
			P_0 = "Java exception";
		}
		return true;
	}

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method5923_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method5924_B([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5925_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5926_A(nint P_0, nint P_1, nint P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern nint Method5927_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern nint Method5928_A(nint P_0, nint P_1, nuint P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern nint Method5929_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method5930_b(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method5931_a(nint P_0, nint P_1, nint P_2);

	private static bool Method5932_e()
	{
		try
		{
			if (Method5930_b(Method5923_a("NSThread"), Method5924_B("isMainThread")) == 0)
			{
				Method5907_A("not on the main thread");
				return false;
			}
			nint num = Method5923_a("SKStoreReviewController");
			if (num == IntPtr.Zero)
			{
				NativeLibrary.TryLoad("/System/Library/Frameworks/StoreKit.framework/StoreKit", out var _);
				num = Method5923_a("SKStoreReviewController");
			}
			if (num == IntPtr.Zero)
			{
				Method5907_A("StoreKit has no review class here");
				return false;
			}
			nint num2 = Method5927_a(Method5923_a("UIApplication"), Method5924_B("sharedApplication"));
			nint num3 = Method5923_a("UIWindowScene");
			nint num4 = IntPtr.Zero;
			if (num2 != IntPtr.Zero && num3 != IntPtr.Zero)
			{
				nint num5 = Method5927_a(Method5927_a(num2, Method5924_B("connectedScenes")), Method5924_B("allObjects"));
				nint num6 = ((num5 == IntPtr.Zero) ? 0 : Method5929_B(num5, Method5924_B("count")));
				nint num7 = Method5924_B("objectAtIndex:");
				nint num8 = Method5924_B("isKindOfClass:");
				nint num9 = Method5924_B("activationState");
				for (nint num10 = 0; num10 < num6; num10++)
				{
					if (num4 != IntPtr.Zero)
					{
						break;
					}
					nint num11 = Method5928_A(num5, num7, (nuint)num10);
					if (num11 != IntPtr.Zero && Method5931_a(num11, num8, num3) != 0 && Method5929_B(num11, num9) == 0)
					{
						num4 = num11;
					}
				}
			}
			if (num4 != IntPtr.Zero)
			{
				Method5926_A(num, Method5924_B("requestReviewInScene:"), num4);
			}
			else
			{
				Method5925_A(num, Method5924_B("requestReview"));
			}
			return true;
		}
		catch (Exception ex)
		{
			Method5907_A("not available: " + ex.Message);
			return false;
		}
	}

	public static void Method5934_F()
	{
		string uri = "https://apps.apple.com/app/id?action=write-review";
		if (!Type976_p.IsIos)
		{
			Type773_t.Method5945_B();
			return;
		}
		Method5907_A("opening the App Store page");
		try
		{
			OS.ShellOpen(uri);
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Review] cannot open the store page: " + ex.Message);
		}
	}
}
