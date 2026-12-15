using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;

namespace Recovered_a;

public static class Type773_t
{
	public enum State
	{
		Idle,
		Checking,
		UpToDate,
		Available,
		Failed
	}

	[CompilerGenerated]
	private static State field7277_A;

	[CompilerGenerated]
	private static int field7278_A;

	[CompilerGenerated]
	private static bool field7279_A;

	private const int field7280_a = 250;

	private const int field7281_B = 20000;

	private const int field7282_b = 2;

	private static GodotObject field7283_A;

	private static GodotObject field7284_a;

	private static ulong field7285_A;

	private static ulong field7286_a;

	public static State Status
	{
		[CompilerGenerated]
		get
		{
			return field7277_A;
		}
		[CompilerGenerated]
		private set
		{
			field7277_A = value;
		}
	}

	public static int AvailableCode
	{
		[CompilerGenerated]
		get
		{
			return field7278_A;
		}
		[CompilerGenerated]
		private set
		{
			field7278_A = value;
		}
	}

	public static bool Asked
	{
		[CompilerGenerated]
		get
		{
			return field7279_A;
		}
		[CompilerGenerated]
		set
		{
			field7279_A = value;
		}
	}

	public static void Method5943_A()
	{
		if (Status != State.Idle)
		{
			return;
		}
		if (!Type976_p.IsAndroid || Type1045_v.Active)
		{
			Status = State.UpToDate;
			return;
		}
		Status = State.Checking;
		field7285_A = Time.GetTicksMsec();
		field7286_a = field7285_A + 250;
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				Method5946_A("no AndroidRuntime singleton");
				return;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject();
			JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.play.core.appupdate.AppUpdateManagerFactory");
			if (godotObject == null || javaClass == null)
			{
				Method5946_A("no application context / update library");
				return;
			}
			field7283_A = javaClass.Call("create", godotObject).AsGodotObject();
			if (Method5947_A(out var text) || field7283_A == null)
			{
				Method5946_A("AppUpdateManagerFactory.create: " + text);
				return;
			}
			field7284_a = field7283_A.Call("getAppUpdateInfo").AsGodotObject();
			if (Method5947_A(out text) || field7284_a == null)
			{
				Method5946_A("getAppUpdateInfo: " + text);
			}
			else
			{
				GD.Print("[AppUpdate] asking Google Play for a newer version");
			}
		}
		catch (Exception ex)
		{
			Method5946_A(ex.Message);
		}
	}

	public static void Method5944_a()
	{
		if (Status != State.Checking || field7284_a == null)
		{
			return;
		}
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field7286_a)
		{
			return;
		}
		field7286_a = ticksMsec + 250;
		try
		{
			if (!field7284_a.Call("isComplete").AsBool())
			{
				if (ticksMsec - field7285_A > 20000)
				{
					Method5946_A("no answer from Google Play");
				}
				return;
			}
			if (!field7284_a.Call("isSuccessful").AsBool())
			{
				GodotObject godotObject = field7284_a.Call("getException").AsGodotObject();
				Method5946_A((godotObject != null) ? godotObject.Call("toString").AsString() : "request failed");
				return;
			}
			GodotObject godotObject2 = field7284_a.Call("getResult").AsGodotObject();
			if (Method5947_A(out var text) || godotObject2 == null)
			{
				Method5946_A("getResult: " + text);
				return;
			}
			int num = godotObject2.Call("updateAvailability").AsInt32();
			AvailableCode = godotObject2.Call("availableVersionCode").AsInt32();
			Status = ((num == 2) ? State.Available : State.UpToDate);
			GD.Print($"[AppUpdate] Google Play: availability {num}, version code {AvailableCode} -> {Status}");
			field7284_a = null;
			field7283_A = null;
		}
		catch (Exception ex)
		{
			Method5946_A(ex.Message);
		}
	}

	public static void Method5945_B()
	{
		string packageId = Type769_s.PackageId;
		string uri = "https://play.google.com/store/apps/details?id=" + packageId;
		GD.Print("[AppUpdate] opening the store page");
		try
		{
			if (!Type976_p.IsAndroid || OS.ShellOpen("market://details?id=" + packageId) != Error.Ok)
			{
				OS.ShellOpen(uri);
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[AppUpdate] cannot open the store page: " + ex.Message);
		}
	}

	private static void Method5946_A(string P_0)
	{
		Status = State.Failed;
		field7284_a = null;
		field7283_A = null;
		GD.Print("[AppUpdate] no answer about updates (" + P_0 + ")");
	}

	private static bool Method5947_A(out string P_0)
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
}
