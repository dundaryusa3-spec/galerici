using System;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using Recovered_a;
using Recovered_g;

namespace Recovered_H;

public sealed class Type765_A : Type766_r
{
	private const string field7207_A = "/usr/lib/libobjc.A.dylib";

	private const string field7208_a = "SJSponsorAds";

	private const int field7209_A = 0;

	private const int field7210_a = 1;

	private const int field7211_B = 2;

	private const int field7212_b = 3;

	private const int field7213_C = 4;

	private const int field7214_c = 150;

	private const int field7215_D = 250;

	private const double field7216_A = 12.0;

	private const double field7217_a = 30.0;

	private nint field7218_A;

	private nint field7219_a;

	private nint field7220_B;

	private nint field7221_b;

	private nint field7222_C;

	private nint field7223_c;

	private nint field7224_D;

	private nint field7225_d;

	private nint field7226_E;

	private nint field7227_e;

	private nint field7228_F;

	private readonly byte[] field7229_A = new byte[512];

	private Action<bool> field7230_A;

	private ulong field7231_A;

	private ulong field7232_a;

	private ulong field7233_B;

	private double field7234_B;

	private bool field7235_A;

	private string field7236_B = "";

	public bool Ready
	{
		get
		{
			if (field7230_A != null)
			{
				return false;
			}
			ulong ticksMsec = Time.GetTicksMsec();
			if (ticksMsec < field7233_B)
			{
				return field7235_A;
			}
			field7233_B = ticksMsec + 250;
			try
			{
				field7235_A = Method5860_B(field7218_A, field7220_B) != 0;
			}
			catch (Exception ex)
			{
				Method5864_B("isReady: " + ex.Message);
				field7235_A = false;
			}
			return field7235_A;
		}
	}

	public bool PrivacyOptionsRequired
	{
		get
		{
			try
			{
				return Method5860_B(field7218_A, field7226_E) != 0;
			}
			catch
			{
				return false;
			}
		}
	}

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method5856_A([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method5857_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5858_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method5859_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method5860_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5861_A(nint P_0, nint P_1, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5862_A(nint P_0, nint P_1, int P_2, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_3);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method5863_A(nint P_0, nint P_1, byte[] P_2, int P_3);

	private static void Method5864_B(string P_0)
	{
		GD.Print("[Ads] " + P_0);
	}

	public static Type765_A Method5865_b()
	{
		if (!Type976_p.IsIos)
		{
			return null;
		}
		bool flag = OS.IsDebugBuild();
		if (!Type763_R.Method5838_b(flag))
		{
			Method5864_B("release build without real iOS ad ids: no ads");
			return null;
		}
		string text = Type763_R.Method5839_C(flag);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			nint num = Method5856_A("SJSponsorAds");
			if (num == IntPtr.Zero)
			{
				Method5864_B("the ads library is not in this build");
				return null;
			}
			if (flag && Type764_z.field7205_d != 0)
			{
				Method5862_A(num, Method5857_a("debugGeography:device:"), Type764_z.field7205_d, Type764_z.field7206_B ?? "");
				Method5864_B("consent service told: debug geography " + Type764_z.field7205_d);
			}
			Method5861_A(num, Method5857_a("start:"), text);
			Method5864_B(flag ? "ads library found, TEST ad unit" : "ads library found");
			return new Type765_A
			{
				field7218_A = num,
				field7219_a = Method5857_a("load"),
				field7220_B = Method5857_a("isReady"),
				field7221_b = Method5857_a("show"),
				field7222_C = Method5857_a("giveUp"),
				field7223_c = Method5857_a("showState"),
				field7224_D = Method5857_a("isOnScreen"),
				field7225_d = Method5857_a("clearShow"),
				field7226_E = Method5857_a("isPrivacyOptionsRequired"),
				field7227_e = Method5857_a("showPrivacyOptions"),
				field7228_F = Method5857_a("status:size:")
			};
		}
		catch (Exception ex)
		{
			Method5864_B("not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A()
	{
		try
		{
			Method5858_A(field7218_A, field7219_a);
		}
		catch (Exception ex)
		{
			Method5864_B("load: " + ex.Message);
		}
	}

	public void Virtual_A(Action<bool> P_0)
	{
		if (field7230_A != null)
		{
			P_0?.Invoke(obj: false);
			return;
		}
		field7235_A = false;
		field7233_B = 0uL;
		try
		{
			Method5858_A(field7218_A, field7221_b);
		}
		catch (Exception ex)
		{
			Method5864_B("show: " + ex.Message);
			P_0?.Invoke(obj: false);
			return;
		}
		field7230_A = P_0;
		field7234_B = 0.0;
		field7232_a = Time.GetTicksMsec();
		field7231_A = 0uL;
	}

	public void Virtual_a()
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field7231_A)
		{
			return;
		}
		field7231_A = ticksMsec + 150;
		if (field7230_A == null)
		{
			Method5872_C();
			return;
		}
		field7234_B += Math.Min((double)(ticksMsec - field7232_a) / 1000.0, 0.3);
		field7232_a = ticksMsec;
		int num;
		try
		{
			num = Method5859_a(field7218_A, field7223_c);
			if (num == 1)
			{
				if (field7234_B < 12.0 || Method5860_B(field7218_A, field7224_D) != 0)
				{
					return;
				}
				bool flag = Method5860_B(field7218_A, field7222_C) != 0;
				if (!flag && field7234_B < 30.0)
				{
					return;
				}
				Method5864_B(flag ? "the video never started: taken back" : "the video never appeared");
				num = 4;
			}
			Method5858_A(field7218_A, field7225_d);
		}
		catch (Exception ex)
		{
			Method5864_B("showState: " + ex.Message);
			num = 4;
		}
		Method5872_C();
		Action<bool> action = field7230_A;
		field7230_A = null;
		action?.Invoke(num == 2);
	}

	public void Virtual_B()
	{
		try
		{
			Method5858_A(field7218_A, field7227_e);
		}
		catch (Exception ex)
		{
			Method5864_B("privacy options: " + ex.Message);
		}
	}

	private void Method5872_C()
	{
		try
		{
			Method5863_A(field7218_A, field7228_F, field7229_A, field7229_A.Length);
			int num = Array.IndexOf(field7229_A, (byte)0);
			string text = Encoding.UTF8.GetString(field7229_A, 0, (num < 0) ? field7229_A.Length : num);
			if (text.Length != 0 && !(text == field7236_B))
			{
				field7236_B = text;
				Method5864_B(text);
			}
		}
		catch
		{
		}
	}
}
