using System;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using ServisJaya;

namespace Recovered_J;

public sealed class Type1068_E : Type1071_w
{
	private const string field11128_A = "/usr/lib/libobjc.A.dylib";

	private const string field11129_a = "SJSupportStore";

	private const int field11130_A = 1;

	private const int field11131_a = 2;

	private const int field11132_B = 3;

	private const int field11133_b = 4;

	private const int field11134_C = 1;

	private const int field11135_c = 2;

	private const int field11136_D = 200;

	private const int field11137_d = 500;

	private const double field11138_A = 60.0;

	private nint field11139_A;

	private nint field11140_a;

	private nint field11141_B;

	private nint field11142_b;

	private nint field11143_C;

	private nint field11144_c;

	private nint field11145_D;

	private nint field11146_d;

	private nint field11147_E;

	private nint field11148_e;

	private nint field11149_F;

	private nint field11150_f;

	private nint field11151_G;

	private readonly byte[] field11152_A = new byte[512];

	private Action<BuyResult> field11153_A;

	private Action<bool> field11154_A;

	private ulong field11155_A;

	private ulong field11156_a;

	private ulong field11157_B;

	private double field11158_a;

	private bool field11159_A;

	private bool field11160_a;

	private SupportTier field11161_A;

	private readonly string[] field11162_A = new string[4];

	private string field11163_B = "";

	public bool Ready
	{
		get
		{
			Method10076_A();
			return field11159_A;
		}
	}

	public SupportTier Owned
	{
		get
		{
			Method10076_A();
			return field11161_A;
		}
	}

	public bool OwnedExact
	{
		get
		{
			Method10076_A();
			return field11160_a;
		}
	}

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method10060_A([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method10061_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method10062_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method10063_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method10064_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method10065_A(nint P_0, nint P_1, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method10066_A(nint P_0, nint P_1, int P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method10067_A(nint P_0, nint P_1, byte[] P_2, int P_3);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method10068_A(nint P_0, nint P_1, int P_2, byte[] P_3, int P_4);

	private static void Method10069_B(string P_0)
	{
		GD.Print("[Support] " + P_0);
	}

	public static Type1068_E Method10070_B()
	{
		if (!Type976_p.IsIos)
		{
			return null;
		}
		if (!Type1075_x.Method10128_A(OS.IsDebugBuild()))
		{
			Method10069_B("release build with the packages switched off: nothing is sold");
			return null;
		}
		try
		{
			nint num = Method10060_A("SJSupportStore");
			if (num == IntPtr.Zero)
			{
				Method10069_B("the purchase library is not in this build");
				return null;
			}
			Method10065_A(num, Method10061_a("start:"), "pendukung_kopi,pendukung_sponsor,pendukung_penuh,pendukung_juragan");
			Method10069_B("purchase library found");
			return new Type1068_E
			{
				field11139_A = num,
				field11140_a = Method10061_a("refresh"),
				field11141_B = Method10061_a("isReady"),
				field11142_b = Method10061_a("price:buffer:size:"),
				field11143_C = Method10061_a("owned"),
				field11144_c = Method10061_a("ownedExact"),
				field11145_D = Method10061_a("buy:"),
				field11146_d = Method10061_a("buyState"),
				field11147_E = Method10061_a("clearBuy"),
				field11148_e = Method10061_a("restore"),
				field11149_F = Method10061_a("restoreState"),
				field11150_f = Method10061_a("clearRestore"),
				field11151_G = Method10061_a("status:size:")
			};
		}
		catch (Exception ex)
		{
			Method10069_B("not available: " + ex.Message);
			return null;
		}
	}

	public string Virtual_A(SupportTier P_0)
	{
		Method10076_A();
		int num = (int)(P_0 - 1);
		if (num < 0 || num >= field11162_A.Length)
		{
			return null;
		}
		return field11162_A[num];
	}

	private string Method10075_b()
	{
		int num = Array.IndexOf(field11152_A, (byte)0);
		return Encoding.UTF8.GetString(field11152_A, 0, (num < 0) ? field11152_A.Length : num);
	}

	private void Method10076_A(bool P_0 = false)
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (!P_0 && ticksMsec < field11156_a)
		{
			return;
		}
		field11156_a = ticksMsec + 500;
		try
		{
			field11159_A = Method10064_B(field11139_A, field11141_B) != 0;
			field11161_A = (SupportTier)Math.Clamp(Method10063_a(field11139_A, field11143_C), 0, 4);
			field11160_a = Method10064_B(field11139_A, field11144_c) != 0;
			if (field11159_A)
			{
				for (int i = 0; i < field11162_A.Length; i++)
				{
					Method10068_A(field11139_A, field11142_b, i + 1, field11152_A, field11152_A.Length);
					string text = Method10075_b();
					field11162_A[i] = ((text.Length == 0) ? null : text);
				}
			}
		}
		catch (Exception ex)
		{
			Method10069_B("state: " + ex.Message);
		}
	}

	public void Virtual_A()
	{
		try
		{
			Method10062_A(field11139_A, field11140_a);
		}
		catch (Exception ex)
		{
			Method10069_B("refresh: " + ex.Message);
		}
	}

	public void Virtual_A(SupportTier P_0, Action<BuyResult> P_1)
	{
		if (field11153_A != null)
		{
			P_1?.Invoke(BuyResult.Failed);
			return;
		}
		try
		{
			Method10066_A(field11139_A, field11145_D, (int)P_0);
		}
		catch (Exception ex)
		{
			Method10069_B("buy: " + ex.Message);
			P_1?.Invoke(BuyResult.Failed);
			return;
		}
		field11153_A = P_1;
		field11155_A = 0uL;
	}

	public void Virtual_A(Action<bool> P_0)
	{
		if (field11154_A != null)
		{
			P_0?.Invoke(obj: false);
			return;
		}
		try
		{
			Method10062_A(field11139_A, field11148_e);
		}
		catch (Exception ex)
		{
			Method10069_B("restore: " + ex.Message);
			P_0?.Invoke(obj: false);
			return;
		}
		field11154_A = P_0;
		field11158_a = 0.0;
		field11157_B = Time.GetTicksMsec();
		field11155_A = 0uL;
	}

	public void Virtual_a()
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field11155_A)
		{
			return;
		}
		field11155_A = ticksMsec + 200;
		Method10081_C();
		if (field11153_A != null)
		{
			int num;
			try
			{
				num = Method10063_a(field11139_A, field11146_d);
				if (num == 1)
				{
					num = -1;
				}
				else
				{
					Method10062_A(field11139_A, field11147_E);
				}
			}
			catch (Exception ex)
			{
				Method10069_B("buyState: " + ex.Message);
				num = 0;
			}
			if (num >= 0)
			{
				Method10076_A(true);
				Action<BuyResult> action = field11153_A;
				field11153_A = null;
				action?.Invoke(num switch
				{
					2 => BuyResult.Bought, 
					3 => BuyResult.Cancelled, 
					4 => BuyResult.Pending, 
					_ => BuyResult.Failed, 
				});
			}
		}
		if (field11154_A == null)
		{
			return;
		}
		field11158_a += Math.Min((double)(ticksMsec - field11157_B) / 1000.0, 0.5);
		field11157_B = ticksMsec;
		int num2;
		try
		{
			num2 = Method10063_a(field11139_A, field11149_F);
			if (num2 == 1 && field11158_a < 60.0)
			{
				num2 = -1;
			}
			else if (num2 != 1)
			{
				Method10062_A(field11139_A, field11150_f);
			}
		}
		catch (Exception ex2)
		{
			Method10069_B("restoreState: " + ex2.Message);
			num2 = 0;
		}
		if (num2 >= 0)
		{
			Method10076_A(true);
			Action<bool> action2 = field11154_A;
			field11154_A = null;
			action2?.Invoke(num2 == 2);
		}
	}

	private void Method10081_C()
	{
		try
		{
			Method10067_A(field11139_A, field11151_G, field11152_A, field11152_A.Length);
			string text = Method10075_b();
			if (text.Length != 0 && !(text == field11163_B))
			{
				field11163_B = text;
				Method10069_B(text);
			}
		}
		catch
		{
		}
	}
}
