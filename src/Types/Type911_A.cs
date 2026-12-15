using System;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type911_A : Type913_f
{
	private const string field8178_A = "/usr/lib/libobjc.A.dylib";

	private const string field8179_a = "SJAttest";

	private const int field8180_A = 1;

	private const int field8181_a = 2;

	private const int field8182_B = 3;

	private const int field8183_b = 1;

	private const int field8184_C = 45000;

	private nint field8185_A;

	private nint field8186_a;

	private nint field8187_B;

	private nint field8188_b;

	private nint field8189_C;

	private nint field8190_c;

	private nint field8191_D;

	private nint field8192_d;

	private Action<TicketRequest, string> field8193_A;

	private ulong field8194_A;

	public string Name => "App Attest";

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_getClass")]
	private static extern nint Method7066_A([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
	private static extern nint Method7067_a([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method7068_A(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7069_a(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern byte Method7070_B(nint P_0, nint P_1);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern int Method7071_A(nint P_0, nint P_1, byte[] P_2, int P_3);

	[DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
	private static extern void Method7072_A(nint P_0, nint P_1, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_2, byte[] P_3, int P_4);

	private static void Method7074_B(string P_0)
	{
		GD.Print("[Attest] " + P_0);
	}

	public static Type911_A Method7075_a()
	{
		if (!Type976_p.IsIos)
		{
			return null;
		}
		try
		{
			nint num = Method7066_A("SJAttest");
			if (num == IntPtr.Zero)
			{
				Method7074_B("the App Attest helper is not in this build (tools/ios/attest_sdk.sh)");
				return null;
			}
			if (Method7070_B(num, Method7067_a("supported")) == 0)
			{
				Method7074_B("App Attest is not supported on this device");
				return null;
			}
			return new Type911_A
			{
				field8185_A = num,
				field8186_a = Method7067_a("prove:hash:length:"),
				field8187_B = Method7067_a("state"),
				field8188_b = Method7067_a("kind"),
				field8189_C = Method7067_a("copyKeyId:size:"),
				field8190_c = Method7067_a("copyProof:size:"),
				field8191_D = Method7067_a("copyError:size:"),
				field8192_d = Method7067_a("clear")
			};
		}
		catch (Exception ex)
		{
			Method7074_B("App Attest not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A(string P_0, string P_1, Action<TicketRequest, string> P_2)
	{
		if (field8193_A != null)
		{
			P_2(null, "busy");
			return;
		}
		try
		{
			byte[] array = AttestBinding.ClientDataHash(P_0);
			field8193_A = P_2;
			field8194_A = Time.GetTicksMsec();
			Method7072_A(field8185_A, field8186_a, P_1 ?? "", array, array.Length);
		}
		catch (Exception ex)
		{
			field8193_A = null;
			P_2(null, ex.Message);
		}
	}

	public void Virtual_A()
	{
		if (field8193_A == null)
		{
			return;
		}
		try
		{
			switch (Method7069_a(field8185_A, field8187_B))
			{
			case 1:
				if (Time.GetTicksMsec() - field8194_A > 45000)
				{
					Method7079_A(null, "no answer from App Attest");
				}
				break;
			default:
				Method7079_A(null, Method7078_A(field8191_D) ?? "failed");
				break;
			case 2:
			{
				string text = Method7078_A(field8189_C);
				string text2 = Method7078_A(field8190_c);
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					Method7079_A(null, "App Attest gave no key or no proof");
					break;
				}
				TicketRequest ticketRequest = new TicketRequest
				{
					KeyId = text
				};
				if (Method7069_a(field8185_A, field8188_b) == 1)
				{
					ticketRequest.Attestation = text2;
				}
				else
				{
					ticketRequest.Assertion = text2;
				}
				Method7079_A(ticketRequest, null);
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Method7079_A(null, ex.Message);
		}
	}

	private string Method7078_A(nint P_0)
	{
		int num = Method7071_A(field8185_A, P_0, null, 0);
		if (num <= 0)
		{
			return null;
		}
		byte[] array = new byte[num + 1];
		int num2 = Method7071_A(field8185_A, P_0, array, array.Length);
		if (num2 > 0)
		{
			return Encoding.UTF8.GetString(array, 0, Math.Min(num2, num));
		}
		return null;
	}

	private void Method7079_A(TicketRequest P_0, string P_1)
	{
		Action<TicketRequest, string> action = field8193_A;
		field8193_A = null;
		try
		{
			Method7068_A(field8185_A, field8192_d);
		}
		catch (Exception)
		{
		}
		action?.Invoke(P_0, P_1);
	}
}
