using System;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type912_a : Type920_g
{
	private const string field8195_A = "/usr/lib/libobjc.A.dylib";

	private const string field8196_a = "SJAppleSignIn";

	private const int field8197_A = 1;

	private const int field8198_a = 2;

	private const int field8199_B = 4;

	private const int field8200_b = 300000;

	private nint field8201_A;

	private nint field8202_a;

	private nint field8203_B;

	private nint field8204_b;

	private nint field8205_C;

	private nint field8206_c;

	private Action<IdentityRequest, string> field8207_A;

	private ulong field8208_A;

	private SceneTree field8209_A;

	public string Provider => "apple";

	public string Label => "Apple";

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method7081_A([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method7082_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method7083_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7084_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method7085_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7086_A(nint P_0, nint P_1, byte[] P_2, int P_3);

	private static void Method7089_B(string P_0)
	{
		GD.Print("[Account] " + P_0);
	}

	public static Type912_a Method7090_A()
	{
		if (!Type976_p.IsIos)
		{
			return null;
		}
		try
		{
			nint num = Method7081_A("SJAppleSignIn");
			if (num == IntPtr.Zero)
			{
				Method7089_B("the Sign in with Apple helper is not in this build (tools/ios/apple_signin_sdk.sh)");
				return null;
			}
			if (Method7085_B(num, Method7082_a("supported")) == 0)
			{
				Method7089_B("Sign in with Apple is not supported on this device");
				return null;
			}
			return new Type912_a
			{
				field8201_A = num,
				field8202_a = Method7082_a("start"),
				field8203_B = Method7082_a("state"),
				field8204_b = Method7082_a("copyToken:size:"),
				field8205_C = Method7082_a("copyError:size:"),
				field8206_c = Method7082_a("clear")
			};
		}
		catch (Exception ex)
		{
			Method7089_B("Sign in with Apple not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A(Action<IdentityRequest, string> P_0)
	{
		if (field8207_A != null)
		{
			P_0?.Invoke(null, "busy");
			return;
		}
		try
		{
			field8209_A = Engine.GetMainLoop() as SceneTree;
			if (field8209_A == null)
			{
				P_0?.Invoke(null, "no scene tree");
				return;
			}
			field8207_A = P_0;
			field8208_A = Time.GetTicksMsec();
			Method7083_A(field8201_A, field8202_a);
			field8209_A.ProcessFrame += Method7092_a;
		}
		catch (Exception ex)
		{
			field8207_A = null;
			P_0?.Invoke(null, ex.Message);
		}
	}

	private void Method7092_a()
	{
		if (field8207_A == null)
		{
			return;
		}
		try
		{
			switch (Method7084_a(field8201_A, field8203_B))
			{
			case 1:
				if (Time.GetTicksMsec() - field8208_A > 300000)
				{
					Method7094_A(null, "no answer from Sign in with Apple");
				}
				break;
			case 4:
				Method7094_A(null, "cancelled");
				break;
			default:
				Method7094_A(null, Method7093_A(field8205_C) ?? "failed");
				break;
			case 2:
			{
				string text = Method7093_A(field8204_b);
				if (string.IsNullOrEmpty(text))
				{
					Method7094_A(null, "Apple gave no identity token");
					break;
				}
				Method7094_A(new IdentityRequest
				{
					Provider = "apple",
					IdToken = text
				}, null);
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Method7094_A(null, ex.Message);
		}
	}

	private string Method7093_A(nint P_0)
	{
		int num = Method7086_A(field8201_A, P_0, null, 0);
		if (num <= 0)
		{
			return null;
		}
		byte[] array = new byte[num + 1];
		int num2 = Method7086_A(field8201_A, P_0, array, array.Length);
		if (num2 > 0)
		{
			return Encoding.UTF8.GetString(array, 0, Math.Min(num2, num));
		}
		return null;
	}

	private void Method7094_A(IdentityRequest P_0, string P_1)
	{
		Action<IdentityRequest, string> action = field8207_A;
		field8207_A = null;
		try
		{
			if (field8209_A != null && GodotObject.IsInstanceValid(field8209_A))
			{
				field8209_A.ProcessFrame -= Method7092_a;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			Method7083_A(field8201_A, field8206_c);
		}
		catch (Exception)
		{
		}
		action?.Invoke(P_0, P_1);
	}
}
