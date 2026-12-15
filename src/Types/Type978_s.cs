using System;
using Godot;
using Recovered_B;
using ServisJaya;

namespace Recovered_I;

public sealed class Type978_s : Type1071_w
{
	private const string field8680_A = "com.servisjaya.support.SupportBilling";

	private const int field8681_A = 1;

	private const int field8682_a = 2;

	private const int field8683_B = 3;

	private const int field8684_b = 4;

	private const int field8685_C = 1;

	private const int field8686_c = 2;

	private const int field8687_D = 200;

	private const int field8688_d = 500;

	private const double field8689_A = 20.0;

	private GodotObject field8690_A;

	private Action<BuyResult> field8691_A;

	private Action<bool> field8692_A;

	private ulong field8693_A;

	private ulong field8694_a;

	private ulong field8695_B;

	private double field8696_a;

	private bool field8697_A;

	private bool field8698_a;

	private SupportTier field8699_A;

	private readonly string[] field8700_A = new string[4];

	private string field8701_a = "";

	public bool Ready
	{
		get
		{
			Method7703_A();
			return field8697_A;
		}
	}

	public SupportTier Owned
	{
		get
		{
			Method7703_A();
			return field8699_A;
		}
	}

	public bool OwnedExact
	{
		get
		{
			Method7703_A();
			return field8698_a;
		}
	}

	private static void Method7697_A(string P_0)
	{
		GD.Print("[Support] " + P_0);
	}

	public static Type978_s Method7698_B()
	{
		if (!Type976_p.IsAndroid)
		{
			return null;
		}
		if (!Type1075_x.Method10128_A(OS.IsDebugBuild()))
		{
			Method7697_A("release build with the packages switched off: nothing is sold");
			return null;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				Method7697_A("no AndroidRuntime singleton");
				return null;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getActivity").AsGodotObject();
			if (godotObject == null)
			{
				Method7697_A("no activity");
				return null;
			}
			JavaClass javaClass = JavaClassWrapper.Wrap("com.servisjaya.support.SupportBilling");
			if (javaClass == null || !javaClass.HasJavaMethod("buyState"))
			{
				Method7710_A(out var _);
				Method7697_A("the billing library is not in this build");
				return null;
			}
			javaClass.Call("start", godotObject, "pendukung_kopi", "pendukung_sponsor", "pendukung_penuh", "pendukung_juragan");
			if (Method7710_A(out var text2))
			{
				Method7697_A("start: " + text2);
				return null;
			}
			Method7697_A("billing library found");
			return new Type978_s
			{
				field8690_A = javaClass
			};
		}
		catch (Exception ex)
		{
			Method7697_A("not available: " + ex.Message);
			return null;
		}
	}

	public string Virtual_A(SupportTier P_0)
	{
		Method7703_A();
		int num = (int)(P_0 - 1);
		if (num < 0 || num >= field8700_A.Length)
		{
			return null;
		}
		return field8700_A[num];
	}

	private void Method7703_A(bool P_0 = false)
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (!P_0 && ticksMsec < field8694_a)
		{
			return;
		}
		field8694_a = ticksMsec + 500;
		try
		{
			bool flag = field8690_A.Call("isReady").AsBool();
			int value = field8690_A.Call("owned").AsInt32();
			bool flag2 = field8690_A.Call("ownedExact").AsBool();
			if (Method7710_A(out var text))
			{
				Method7697_A("state: " + text);
				return;
			}
			if (flag)
			{
				for (int i = 0; i < field8700_A.Length; i++)
				{
					string text2 = Method7709_A(field8690_A.Call("price", i + 1));
					if (Method7710_A(out var _))
					{
						text2 = null;
					}
					field8700_A[i] = text2;
				}
			}
			field8697_A = flag;
			field8699_A = (SupportTier)Math.Clamp(value, 0, 4);
			field8698_a = flag2;
		}
		catch (Exception ex)
		{
			Method7697_A("state: " + ex.Message);
		}
	}

	public void Virtual_A()
	{
		try
		{
			field8690_A.Call("refresh");
			if (Method7710_A(out var text))
			{
				Method7697_A("refresh: " + text);
			}
		}
		catch (Exception ex)
		{
			Method7697_A("refresh: " + ex.Message);
		}
	}

	public void Virtual_A(SupportTier P_0, Action<BuyResult> P_1)
	{
		if (field8691_A != null)
		{
			P_1?.Invoke(BuyResult.Failed);
			return;
		}
		try
		{
			field8690_A.Call("buy", (int)P_0);
			if (Method7710_A(out var text))
			{
				Method7697_A("buy: " + text);
				P_1?.Invoke(BuyResult.Failed);
				return;
			}
		}
		catch (Exception ex)
		{
			Method7697_A("buy: " + ex.Message);
			P_1?.Invoke(BuyResult.Failed);
			return;
		}
		field8691_A = P_1;
		field8693_A = 0uL;
	}

	public void Virtual_A(Action<bool> P_0)
	{
		if (field8692_A != null)
		{
			P_0?.Invoke(obj: false);
			return;
		}
		try
		{
			field8690_A.Call("restore");
			if (Method7710_A(out var text))
			{
				Method7697_A("restore: " + text);
				P_0?.Invoke(obj: false);
				return;
			}
		}
		catch (Exception ex)
		{
			Method7697_A("restore: " + ex.Message);
			P_0?.Invoke(obj: false);
			return;
		}
		field8692_A = P_0;
		field8696_a = 0.0;
		field8695_B = Time.GetTicksMsec();
		field8693_A = 0uL;
	}

	public void Virtual_a()
	{
		ulong ticksMsec = Time.GetTicksMsec();
		if (ticksMsec < field8693_A)
		{
			return;
		}
		field8693_A = ticksMsec + 200;
		Method7708_b();
		string text2;
		if (field8691_A != null)
		{
			int num;
			try
			{
				num = field8690_A.Call("buyState").AsInt32();
				if (Method7710_A(out var text))
				{
					Method7697_A("buyState: " + text);
					num = 0;
				}
				else if (num == 1)
				{
					num = -1;
				}
				else
				{
					field8690_A.Call("clearBuy");
					Method7710_A(out text2);
				}
			}
			catch (Exception ex)
			{
				Method7697_A("buyState: " + ex.Message);
				num = 0;
			}
			if (num >= 0)
			{
				Method7703_A(true);
				Action<BuyResult> action = field8691_A;
				field8691_A = null;
				action?.Invoke(num switch
				{
					2 => BuyResult.Bought, 
					3 => BuyResult.Cancelled, 
					4 => BuyResult.Pending, 
					_ => BuyResult.Failed, 
				});
			}
		}
		if (field8692_A == null)
		{
			return;
		}
		field8696_a += Math.Min((double)(ticksMsec - field8695_B) / 1000.0, 0.5);
		field8695_B = ticksMsec;
		int num2;
		try
		{
			num2 = field8690_A.Call("restoreState").AsInt32();
			if (Method7710_A(out var text3))
			{
				Method7697_A("restoreState: " + text3);
				num2 = 0;
			}
			else if (num2 == 1 && field8696_a < 20.0)
			{
				num2 = -1;
			}
			else if (num2 != 1)
			{
				field8690_A.Call("clearRestore");
				Method7710_A(out text2);
			}
		}
		catch (Exception ex2)
		{
			Method7697_A("restoreState: " + ex2.Message);
			num2 = 0;
		}
		if (num2 >= 0)
		{
			Method7703_A(true);
			Action<bool> action2 = field8692_A;
			field8692_A = null;
			action2?.Invoke(num2 == 2);
		}
	}

	private void Method7708_b()
	{
		try
		{
			string text = Method7709_A(field8690_A.Call("status"));
			if (!Method7710_A(out var _) && text != null && !(text == field8701_a))
			{
				field8701_a = text;
				Method7697_A(text);
			}
		}
		catch
		{
		}
	}

	private static string Method7709_A(Variant P_0)
	{
		string text = ((P_0.VariantType != Variant.Type.Object) ? P_0.AsString() : P_0.AsGodotObject()?.Call("toString").AsString());
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private static bool Method7710_A(out string P_0)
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
