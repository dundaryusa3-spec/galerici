using System;
using System.Globalization;
using System.Text;
using Godot;
using Recovered_B;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type918_c : Type913_f
{
	private const string field8231_A = "com.google.android.play.core.integrity.";

	private const int field8232_A = 30000;

	private GodotObject field8233_A;

	private GodotObject field8234_a;

	private long field8235_A;

	private string field8236_a;

	private string field8237_B;

	private ulong field8238_A;

	private Action<TicketRequest, string> field8239_A;

	public string Name => "Play Integrity";

	private static void Method7122_A(string P_0)
	{
		GD.Print("[Attest] " + P_0);
	}

	public static Type918_c Method7123_a()
	{
		if (!Type976_p.IsAndroid)
		{
			return null;
		}
		if (!long.TryParse("821308897222", NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			Method7122_A("no cloud project number (OnlineIds.cs): no Play Integrity in this build");
			return null;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				return null;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject();
			JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.play.core.integrity.IntegrityManagerFactory");
			if (godotObject == null || javaClass == null || !javaClass.HasJavaMethod("createStandard"))
			{
				Method7129_A(out var _);
				Method7122_A("the Play Integrity library is not in this build");
				return null;
			}
			GodotObject godotObject2 = javaClass.Call("createStandard", godotObject).AsGodotObject();
			if (Method7129_A(out var text2) || godotObject2 == null)
			{
				Method7122_A("IntegrityManagerFactory.createStandard: " + text2);
				return null;
			}
			return new Type918_c
			{
				field8233_A = godotObject2,
				field8235_A = result
			};
		}
		catch (Exception ex)
		{
			Method7122_A("Play Integrity not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A(string P_0, string P_1, Action<TicketRequest, string> P_2)
	{
		if (field8239_A != null)
		{
			P_2(null, "busy");
			return;
		}
		field8239_A = P_2;
		field8237_B = Method7125_a(P_0);
		try
		{
			GodotObject godotObject = JavaClassWrapper.Wrap("com.google.android.play.core.integrity.StandardIntegrityManager$PrepareIntegrityTokenRequest")?.Call("builder").AsGodotObject();
			if (Method7129_A(out var text) || godotObject == null)
			{
				Method7128_A(null, "PrepareIntegrityTokenRequest.builder: " + text);
				return;
			}
			godotObject.Call("setCloudProjectNumber", field8235_A);
			GodotObject godotObject2 = godotObject.Call("build").AsGodotObject();
			if (Method7129_A(out text) || godotObject2 == null)
			{
				Method7128_A(null, "PrepareIntegrityTokenRequest.build: " + text);
				return;
			}
			Method7126_A(field8233_A.Call("prepareIntegrityToken", godotObject2).AsGodotObject(), "prepareIntegrityToken");
		}
		catch (Exception ex)
		{
			Method7128_A(null, ex.Message);
		}
	}

	internal static string Method7125_a(string P_0)
	{
		try
		{
			return AttestBinding.RequestHash(P_0);
		}
		catch (Exception)
		{
			using HashingContext hashingContext = new HashingContext();
			hashingContext.Start(HashingContext.HashType.Sha256);
			hashingContext.Update(Encoding.UTF8.GetBytes(P_0));
			return Base64Url.Encode(hashingContext.Finish());
		}
	}

	private void Method7126_A(GodotObject P_0, string P_1)
	{
		if (Method7129_A(out var text) || P_0 == null)
		{
			Method7128_A(null, P_1 + ": " + ((text == "") ? "no task" : text));
			return;
		}
		field8234_a = P_0;
		field8236_a = P_1;
		field8238_A = Time.GetTicksMsec();
	}

	public void Virtual_A()
	{
		if (field8234_a == null)
		{
			return;
		}
		try
		{
			if (!field8234_a.Call("isComplete").AsBool())
			{
				if (Time.GetTicksMsec() - field8238_A > 30000)
				{
					Method7128_A(null, field8236_a + ": no answer from Google Play");
				}
				return;
			}
			GodotObject godotObject = field8234_a;
			field8234_a = null;
			if (!godotObject.Call("isSuccessful").AsBool())
			{
				GodotObject godotObject2 = godotObject.Call("getException").AsGodotObject();
				Method7128_A(null, field8236_a + ": " + ((godotObject2 != null) ? godotObject2.Call("toString").AsString() : "failed"));
				return;
			}
			GodotObject godotObject3 = godotObject.Call("getResult").AsGodotObject();
			if (Method7129_A(out var text) || godotObject3 == null)
			{
				Method7128_A(null, field8236_a + " result: " + text);
			}
			else if (field8236_a == "prepareIntegrityToken")
			{
				GodotObject godotObject4 = JavaClassWrapper.Wrap("com.google.android.play.core.integrity.StandardIntegrityManager$StandardIntegrityTokenRequest")?.Call("builder").AsGodotObject();
				if (Method7129_A(out text) || godotObject4 == null)
				{
					Method7128_A(null, "StandardIntegrityTokenRequest.builder: " + text);
					return;
				}
				godotObject4.Call("setRequestHash", field8237_B);
				GodotObject godotObject5 = godotObject4.Call("build").AsGodotObject();
				if (Method7129_A(out text) || godotObject5 == null)
				{
					Method7128_A(null, "StandardIntegrityTokenRequest.build: " + text);
					return;
				}
				Method7126_A(godotObject3.Call("request", godotObject5).AsGodotObject(), "request");
			}
			else
			{
				Variant variant = godotObject3.Call("token");
				string text2 = ((variant.VariantType != Variant.Type.Object) ? variant.AsString() : variant.AsGodotObject()?.Call("toString").AsString());
				if (Method7129_A(out text) || string.IsNullOrEmpty(text2))
				{
					Method7128_A(null, "token: " + text);
					return;
				}
				Method7128_A(new TicketRequest
				{
					IntegrityToken = text2
				}, null);
			}
		}
		catch (Exception ex)
		{
			Method7128_A(null, ex.Message);
		}
	}

	private void Method7128_A(TicketRequest P_0, string P_1)
	{
		field8234_a = null;
		Action<TicketRequest, string> action = field8239_A;
		field8239_A = null;
		action?.Invoke(P_0, P_1);
	}

	private static bool Method7129_A(out string P_0)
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
