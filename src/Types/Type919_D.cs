using System;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type919_D : Type920_g
{
	private const string field8240_A = "/usr/lib/libobjc.A.dylib";

	private const string field8241_a = "SJGoogleSignIn";

	private const int field8242_A = 1;

	private const int field8243_a = 2;

	private const int field8244_B = 4;

	private const int field8245_b = 300000;

	private nint field8246_A;

	private nint field8247_a;

	private nint field8248_B;

	private nint field8249_b;

	private nint field8250_C;

	private nint field8251_c;

	private Action<IdentityRequest, string> field8252_A;

	private ulong field8253_A;

	private SceneTree field8254_A;

	public string Provider => "google";

	public string Label => "Google";

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method7131_A([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method7132_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method7133_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method7134_A(nint P_0, nint P_1, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_2);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7135_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method7136_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7137_A(nint P_0, nint P_1, byte[] P_2, int P_3);

	private static void Method7140_B(string P_0)
	{
		GD.Print("[Account] " + P_0);
	}

	public static Type919_D Method7141_A()
	{
		if (!Type976_p.IsIos || "821308897222-ndma8ed72ldhlr8rjmtdulovd1mfekul.apps.googleusercontent.com".Length == 0)
		{
			return null;
		}
		try
		{
			nint num = Method7131_A("SJGoogleSignIn");
			if (num == IntPtr.Zero)
			{
				Method7140_B("the Google sign-in helper is not in this build (tools/ios/google_signin_sdk.sh)");
				return null;
			}
			if (Method7136_B(num, Method7132_a("supported")) == 0)
			{
				Method7140_B("the sign-in window is not supported on this device");
				return null;
			}
			return new Type919_D
			{
				field8246_A = num,
				field8247_a = Method7132_a("start:"),
				field8248_B = Method7132_a("state"),
				field8249_b = Method7132_a("copyToken:size:"),
				field8250_C = Method7132_a("copyError:size:"),
				field8251_c = Method7132_a("clear")
			};
		}
		catch (Exception ex)
		{
			Method7140_B("Google sign-in not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A(Action<IdentityRequest, string> P_0)
	{
		if (field8252_A != null)
		{
			P_0?.Invoke(null, "busy");
			return;
		}
		try
		{
			field8254_A = Engine.GetMainLoop() as SceneTree;
			if (field8254_A == null)
			{
				P_0?.Invoke(null, "no scene tree");
				return;
			}
			field8252_A = P_0;
			field8253_A = Time.GetTicksMsec();
			Method7134_A(field8246_A, field8247_a, "821308897222-ndma8ed72ldhlr8rjmtdulovd1mfekul.apps.googleusercontent.com");
			field8254_A.ProcessFrame += Method7143_a;
		}
		catch (Exception ex)
		{
			field8252_A = null;
			P_0?.Invoke(null, ex.Message);
		}
	}

	private void Method7143_a()
	{
		if (field8252_A == null)
		{
			return;
		}
		try
		{
			switch (Method7135_a(field8246_A, field8248_B))
			{
			case 1:
				if (Time.GetTicksMsec() - field8253_A > 300000)
				{
					Method7145_A(null, "no answer from the Google sign-in");
				}
				break;
			case 4:
				Method7145_A(null, "cancelled");
				break;
			default:
				Method7145_A(null, Method7144_A(field8250_C) ?? "failed");
				break;
			case 2:
			{
				string text = Method7144_A(field8249_b);
				if (string.IsNullOrEmpty(text))
				{
					Method7145_A(null, "Google gave no ID token");
					break;
				}
				Method7145_A(new IdentityRequest
				{
					Provider = "google",
					IdToken = text
				}, null);
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Method7145_A(null, ex.Message);
		}
	}

	private string Method7144_A(nint P_0)
	{
		int num = Method7137_A(field8246_A, P_0, null, 0);
		if (num <= 0)
		{
			return null;
		}
		byte[] array = new byte[num + 1];
		int num2 = Method7137_A(field8246_A, P_0, array, array.Length);
		if (num2 > 0)
		{
			return Encoding.UTF8.GetString(array, 0, Math.Min(num2, num));
		}
		return null;
	}

	private void Method7145_A(IdentityRequest P_0, string P_1)
	{
		Action<IdentityRequest, string> action = field8252_A;
		field8252_A = null;
		try
		{
			if (field8254_A != null && GodotObject.IsInstanceValid(field8254_A))
			{
				field8254_A.ProcessFrame -= Method7143_a;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			Method7133_A(field8246_A, field8251_c);
		}
		catch (Exception)
		{
		}
		action?.Invoke(P_0, P_1);
	}
}
