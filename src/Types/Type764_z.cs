using System;
using Godot;
using Recovered_B;
using Recovered_a;

namespace Recovered_g;

public sealed class Type764_z : Type766_r
{
	private const string field7187_A = "com.servisjaya.ads.SponsorAds";

	private const int field7188_A = 0;

	private const int field7189_a = 1;

	private const int field7190_B = 2;

	private const int field7191_b = 3;

	private const int field7192_C = 4;

	private const int field7193_c = 150;

	private const int field7194_D = 250;

	private const double field7195_A = 12.0;

	private const double field7196_a = 30.0;

	private GodotObject field7197_A;

	private Action<bool> field7198_A;

	private ulong field7199_A;

	private ulong field7200_a;

	private ulong field7201_B;

	private double field7202_B;

	private bool field7203_A;

	private string field7204_a = "";

	public static int field7205_d;

	public static string field7206_B = "";

	public bool Ready
	{
		get
		{
			if (field7198_A != null)
			{
				return false;
			}
			ulong ticksMsec = Time.GetTicksMsec();
			if (ticksMsec < field7201_B)
			{
				return field7203_A;
			}
			field7201_B = ticksMsec + 250;
			try
			{
				field7203_A = field7197_A.Call("isReady").AsBool();
				if (Method5853_A(out var text))
				{
					Method5843_A("isReady: " + text);
					field7203_A = false;
				}
			}
			catch (Exception ex)
			{
				Method5843_A("isReady: " + ex.Message);
				field7203_A = false;
			}
			return field7203_A;
		}
	}

	public bool PrivacyOptionsRequired
	{
		get
		{
			try
			{
				bool flag = field7197_A.Call("isPrivacyOptionsRequired").AsBool();
				string text;
				return !Method5853_A(out text) && flag;
			}
			catch
			{
				return false;
			}
		}
	}

	private static void Method5843_A(string P_0)
	{
		GD.Print("[Ads] " + P_0);
	}

	public static Type764_z Method5844_b()
	{
		if (!Type976_p.IsAndroid)
		{
			return null;
		}
		bool flag = OS.IsDebugBuild();
		if (!Type763_R.Method5834_A(flag))
		{
			Method5843_A("release build without real ad ids: no ads");
			return null;
		}
		string text = Type763_R.Method5835_a(flag);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				Method5843_A("no AndroidRuntime singleton");
				return null;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getActivity").AsGodotObject();
			if (godotObject == null)
			{
				Method5843_A("no activity");
				return null;
			}
			JavaClass javaClass = JavaClassWrapper.Wrap("com.servisjaya.ads.SponsorAds");
			if (javaClass == null || !javaClass.HasJavaMethod("showState"))
			{
				Method5853_A(out var _);
				Method5843_A("the ads library is not in this build");
				return null;
			}
			if (flag && field7205_d != 0)
			{
				javaClass.Call("debugGeography", field7205_d, field7206_B ?? "");
				if (Method5853_A(out var text3))
				{
					Method5843_A("debugGeography: " + text3);
				}
				else
				{
					Method5843_A("consent service told: debug geography " + field7205_d);
				}
			}
			javaClass.Call("start", godotObject, text);
			if (Method5853_A(out var text4))
			{
				Method5843_A("start: " + text4);
				return null;
			}
			Method5843_A(flag ? "ads library found, TEST ad unit" : "ads library found");
			return new Type764_z
			{
				field7197_A = javaClass
			};
		}
		catch (Exception ex)
		{
			Method5843_A("not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A()
	{
		try
		{
			field7197_A.Call("load");
			if (Method5853_A(out var text))
			{
				Method5843_A("load: " + text);
			}
		}
		catch (Exception ex)
		{
			Method5843_A("load: " + ex.Message);
		}
	}

	public void Virtual_A(Action<bool> P_0)
	{
		if (field7198_A != null)
		{
			P_0?.Invoke(obj: false);
			return;
		}
		field7203_A = false;
		field7201_B = 0uL;
		try
		{
			field7197_A.Call("show");
			if (Method5853_A(out var text))
			{
				Method5843_A("show: " + text);
				P_0?.Invoke(obj: false);
				return;
			}
		}
		catch (Exception ex)
		{
			Method5843_A("show: " + ex.Message);
			P_0?.Invoke(obj: false);
			return;
		}
		field7198_A = P_0;
		field7202_B = 0.0;
		field7200_a = Time.GetTicksMsec();
		field7199_A = 0uL;
	}

	public void Virtual_a()
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field7199_A)
		{
			return;
		}
		field7199_A = ticksMsec + 150;
		if (field7198_A == null)
		{
			Method5851_C();
			return;
		}
		field7202_B += Math.Min((double)(ticksMsec - field7200_a) / 1000.0, 0.3);
		field7200_a = ticksMsec;
		int num;
		try
		{
			num = field7197_A.Call("showState").AsInt32();
			string text2;
			if (Method5853_A(out var text))
			{
				Method5843_A("showState: " + text);
				num = 4;
			}
			else if (num == 1)
			{
				if (field7202_B < 12.0 || field7197_A.Call("isOnScreen").AsBool())
				{
					return;
				}
				bool flag = field7197_A.Call("giveUp").AsBool();
				if (Method5853_A(out text2))
				{
					flag = false;
				}
				if (!flag && field7202_B < 30.0)
				{
					return;
				}
				Method5843_A(flag ? "the video never started: taken back" : "the video never appeared");
				num = 4;
			}
			field7197_A.Call("clearShow");
			Method5853_A(out text2);
		}
		catch (Exception ex)
		{
			Method5843_A("showState: " + ex.Message);
			num = 4;
		}
		Method5851_C();
		Action<bool> action = field7198_A;
		field7198_A = null;
		action?.Invoke(num == 2);
	}

	public void Virtual_B()
	{
		try
		{
			field7197_A.Call("showPrivacyOptions");
			Method5853_A(out var _);
		}
		catch (Exception ex)
		{
			Method5843_A("privacy options: " + ex.Message);
		}
	}

	private void Method5851_C()
	{
		try
		{
			string text = Method5852_A(field7197_A.Call("status"));
			if (!Method5853_A(out var _) && text != null && !(text == field7204_a))
			{
				field7204_a = text;
				Method5843_A(text);
			}
		}
		catch
		{
		}
	}

	private static string Method5852_A(Variant P_0)
	{
		string text = ((P_0.VariantType != Variant.Type.Object) ? P_0.AsString() : P_0.AsGodotObject()?.Call("toString").AsString());
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private static bool Method5853_A(out string P_0)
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
