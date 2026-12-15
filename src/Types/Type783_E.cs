using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_a;

namespace Recovered_H;

public sealed class Type783_E : Type782_v, Type982_q
{
	private sealed class Type784_A
	{
		public GodotObject field7317_A;

		public string field7318_A;

		public ulong field7319_A;

		public int field7320_A;

		public Action<Variant, string> field7321_A;
	}

	[CompilerGenerated]
	private sealed class Type790_D
	{
		public Action<bool, byte[], string> field7329_A;

		public Type783_E field7330_A;

		public Func<byte[], byte[]> field7331_A;

		public string field7332_A;

		public long field7333_A;

		internal void Method6015_A(Variant P_0, string P_1)
		{
			if (P_1 != null)
			{
				field7329_A?.Invoke(arg1: false, null, P_1);
				return;
			}
			try
			{
				Type791_d type791_d = new Type791_d
				{
					field7335_A = this
				};
				string text;
				GodotObject godotObject = Method5996_A(P_0, out text);
				if (godotObject == null)
				{
					field7329_A?.Invoke(arg1: false, null, text);
					return;
				}
				type791_d.field7334_A = Method5995_A(godotObject, out text);
				if (text != null)
				{
					field7330_A.Method5994_A(godotObject);
					field7329_A?.Invoke(arg1: false, null, text);
					return;
				}
				byte[] array = field7331_A(type791_d.field7334_A);
				if (array == null)
				{
					field7330_A.Method5994_A(godotObject);
					field7329_A?.Invoke(arg1: false, type791_d.field7334_A, null);
					return;
				}
				bool flag = godotObject.Call("getSnapshotContents").AsGodotObject()?.Call("writeBytes", array).AsBool() ?? false;
				if (Method6001_A(out text) || !flag)
				{
					field7330_A.Method5994_A(godotObject);
					field7329_A?.Invoke(arg1: false, type791_d.field7334_A, "writeBytes: " + text);
					return;
				}
				GodotObject godotObject2 = Method5997_A(field7332_A, field7333_A, out text);
				if (godotObject2 == null)
				{
					field7330_A.Method5994_A(godotObject);
					field7329_A?.Invoke(arg1: false, type791_d.field7334_A, "metadata: " + text);
				}
				else
				{
					field7330_A.Method5999_A(field7330_A.field7308_a.Call("commitAndClose", godotObject, godotObject2).AsGodotObject(), "commitAndClose", type791_d.Method6017_A);
				}
			}
			catch (Exception ex)
			{
				field7329_A?.Invoke(arg1: false, null, ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type791_d
	{
		public byte[] field7334_A;

		public Type790_D field7335_A;

		internal void Method6017_A(Variant P_0, string P_1)
		{
			field7335_A.field7329_A?.Invoke(P_1 == null, field7334_A, P_1);
		}
	}

	private const string field7303_A = "com.google.android.gms.games.";

	private const int field7304_A = 3;

	private const int field7305_a = 150;

	private const int field7306_B = 30000;

	private GodotObject field7307_A;

	private GodotObject field7308_a;

	private GodotObject field7309_B;

	private readonly List<Type784_A> field7310_A = new List<Type784_A>();

	private ulong field7311_A;

	private const int field7312_b = 300000;

	private int field7313_C = 30000;

	private GodotObject field7314_b;

	private GodotObject field7315_C;

	private const int field7316_c = 9004;

	public int Waiting => field7310_A.Count;

	private static void Method5982_A(string P_0)
	{
		GD.Print("[Cloud] " + P_0);
	}

	public static Type783_E Method5983_A()
	{
		if (!Type976_p.IsAndroid)
		{
			return null;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				Method5982_A("no AndroidRuntime singleton");
				return null;
			}
			GodotObject singleton = Engine.GetSingleton("AndroidRuntime");
			GodotObject godotObject = singleton.Call("getActivity").AsGodotObject();
			GodotObject godotObject2 = singleton.Call("getApplicationContext").AsGodotObject();
			if (godotObject == null || godotObject2 == null)
			{
				Method5982_A("no activity / context");
				return null;
			}
			JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.gms.games.PlayGamesSdk");
			JavaClass javaClass2 = JavaClassWrapper.Wrap("com.google.android.gms.games.PlayGames");
			if (javaClass == null || javaClass2 == null || !javaClass2.HasJavaMethod("getSnapshotsClient"))
			{
				Method6001_A(out var _);
				Method5982_A("the Play Games library is not in this build (no game id in the export preset)");
				return null;
			}
			javaClass.Call("initialize", godotObject2);
			if (Method6001_A(out var text2))
			{
				Method5982_A("PlayGamesSdk.initialize: " + text2);
				return null;
			}
			Type783_E type783_E = new Type783_E();
			type783_E.field7307_A = javaClass2.Call("getGamesSignInClient", godotObject).AsGodotObject();
			type783_E.field7308_a = javaClass2.Call("getSnapshotsClient", godotObject).AsGodotObject();
			type783_E.field7309_B = javaClass2.Call("getPlayersClient", godotObject).AsGodotObject();
			Type783_E type783_E2 = type783_E;
			if (Method6001_A(out text2) || type783_E2.field7307_A == null || type783_E2.field7308_a == null)
			{
				Method5982_A("no Play Games clients: " + text2);
				return null;
			}
			type783_E2.field7314_b = godotObject;
			type783_E2.field7315_C = javaClass2.Call("getLeaderboardsClient", godotObject).AsGodotObject();
			if (Method6001_A(out text2) || type783_E2.field7315_C == null)
			{
				Method5982_A("no leaderboards client: " + text2);
				type783_E2.field7315_C = null;
			}
			Method5982_A("Play Games library found");
			return type783_E2;
		}
		catch (Exception ex)
		{
			Method5982_A("not available: " + ex.Message);
			return null;
		}
	}

	public void Virtual_A(Action<bool, string> P_0)
	{
		Method5986_A("isAuthenticated", P_0);
	}

	public void Virtual_a(Action<bool, string> P_0)
	{
		Method5986_A("signIn", P_0);
	}

	private void Method5986_A(string P_0, Action<bool, string> P_1)
	{
		Method5998_A(field7307_A, P_0, delegate(Variant variant, string text)
		{
			if (text != null)
			{
				P_1?.Invoke(arg1: false, text);
			}
			else
			{
				GodotObject godotObject = variant.AsGodotObject();
				P_1?.Invoke(godotObject?.Call("isAuthenticated").AsBool() ?? false, null);
			}
		});
	}

	public void Virtual_A(Action<string, string> P_0)
	{
		if (field7309_B == null)
		{
			P_0?.Invoke(null, null);
			return;
		}
		Method5998_A(field7309_B, "getCurrentPlayer", delegate(Variant variant, string text2)
		{
			string text = null;
			string arg = null;
			try
			{
				GodotObject godotObject = ((text2 == null) ? variant.AsGodotObject() : null);
				if (godotObject != null)
				{
					text = Method5991_A(godotObject.Call("getPlayerId"));
					arg = Method5991_A(godotObject.Call("getDisplayName"));
					Method6001_A(out var _);
				}
			}
			catch (Exception ex)
			{
				Method5982_A("player: " + ex.Message);
			}
			if (text == null)
			{
				Method5982_A("no player id (" + text2 + ")");
			}
			P_0?.Invoke(text, arg);
		});
	}

	public void Method5988_A(string P_0, Action<string, string> P_1)
	{
		try
		{
			JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.gms.games.gamessignin.AuthScope");
			JavaClass javaClass2 = JavaClassWrapper.Wrap("java.util.ArrayList");
			if (javaClass == null || javaClass2 == null)
			{
				Method6001_A(out var text);
				P_1?.Invoke(null, "no AuthScope / ArrayList: " + text);
				return;
			}
			GodotObject godotObject = javaClass2.Call("ArrayList").AsGodotObject();
			GodotObject godotObject2 = javaClass.Call("valueOf", "OPEN_ID").AsGodotObject();
			if (Method6001_A(out var text2) || godotObject == null || godotObject2 == null)
			{
				P_1?.Invoke(null, "scopes: " + text2);
				return;
			}
			godotObject.Call("add", godotObject2);
			if (Method6001_A(out text2))
			{
				P_1?.Invoke(null, "scopes: " + text2);
				return;
			}
			field7313_C = 300000;
			Method5998_A(field7307_A, "requestServerSideAccess", delegate(Variant variant, string text3)
			{
				if (text3 != null)
				{
					P_1?.Invoke(null, text3);
				}
				else
				{
					string text4 = null;
					try
					{
						GodotObject godotObject3 = variant.AsGodotObject();
						if (godotObject3 != null)
						{
							text4 = Method5991_A(godotObject3.Call("getAuthCode"));
						}
						Method6001_A(out var _);
					}
					catch (Exception ex2)
					{
						Method5982_A("server auth code: " + ex2.Message);
					}
					P_1?.Invoke(text4, (text4 == null) ? "Play Games gave no auth code" : null);
				}
			}, P_0, false, godotObject);
			field7313_C = 30000;
		}
		catch (Exception ex)
		{
			P_1?.Invoke(null, ex.Message);
		}
	}

	public void Virtual_A(string P_0, long P_1, string P_2)
	{
		if (field7315_C == null || string.IsNullOrEmpty(P_0))
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(P_2))
			{
				field7315_C.Call("submitScore", P_0, P_1);
			}
			else
			{
				field7315_C.Call("submitScore", P_0, P_1, P_2);
			}
			if (Method6001_A(out var text))
			{
				Method5982_A("submitScore: " + text);
				return;
			}
			Method5982_A($"score {P_1} sent to leaderboard {P_0}");
		}
		catch (Exception ex)
		{
			Method5982_A("submitScore: " + ex.Message);
		}
	}

	public void Virtual_A(Action<string> P_0)
	{
		if (field7315_C == null || field7314_b == null)
		{
			P_0?.Invoke("no leaderboards client");
			return;
		}
		Method5998_A(field7315_C, "getAllLeaderboardsIntent", delegate(Variant variant, string text)
		{
			if (text != null)
			{
				P_0?.Invoke(text);
				return;
			}
			try
			{
				field7314_b.Call("startActivityForResult", variant.AsGodotObject(), 9004);
				P_0?.Invoke(Method6001_A(out var text2) ? ("startActivityForResult: " + text2) : null);
			}
			catch (Exception ex)
			{
				P_0?.Invoke(ex.Message);
			}
		});
	}

	private static string Method5991_A(Variant P_0)
	{
		string text = ((P_0.VariantType != Variant.Type.Object) ? P_0.AsString() : P_0.AsGodotObject()?.Call("toString").AsString());
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public void Virtual_A(string P_0, Action<byte[], string> P_1)
	{
		Method5998_A(field7308_a, "open", delegate(Variant variant, string text)
		{
			if (text != null)
			{
				if (text.Contains("26570") || text.Contains("SNAPSHOT_NOT_FOUND"))
				{
					P_1?.Invoke(null, null);
				}
				else
				{
					P_1?.Invoke(null, text);
				}
				return;
			}
			try
			{
				string text2;
				GodotObject godotObject = Method5996_A(variant, out text2);
				if (godotObject == null)
				{
					P_1?.Invoke(null, text2);
				}
				else
				{
					byte[] arg = Method5995_A(godotObject, out text2);
					field7308_a.Call("discardAndClose", godotObject);
					Method6001_A(out var _);
					if (text2 != null)
					{
						P_1?.Invoke(null, text2);
					}
					else
					{
						P_1?.Invoke(arg, null);
					}
				}
			}
			catch (Exception ex)
			{
				P_1?.Invoke(null, ex.Message);
			}
		}, P_0, false, 3);
	}

	public void Virtual_A(string P_0, string P_1, long P_2, Func<byte[], byte[]> P_3, Action<bool, byte[], string> P_4)
	{
		Type790_D CS_0024_003C_003E8__locals0 = new Type790_D { field7329_A = P_4, field7330_A = this, field7331_A = P_3, field7332_A = P_1, field7333_A = P_2 };
		Method5998_A(field7308_a, "open", delegate(Variant variant, string text)
		{
			if (text != null)
			{
				P_4?.Invoke(arg1: false, null, text);
				return;
			}
			try
			{
				Type791_d type791_d = new Type791_d();
				type791_d.field7335_A = CS_0024_003C_003E8__locals0;
				string text2;
				GodotObject godotObject = Method5996_A(variant, out text2);
				if (godotObject == null)
				{
					P_4?.Invoke(arg1: false, null, text2);
				}
				else
				{
					type791_d.field7334_A = Method5995_A(godotObject, out text2);
					if (text2 != null)
					{
						Method5994_A(godotObject);
						P_4?.Invoke(arg1: false, null, text2);
					}
					else
					{
						byte[] array = P_3(type791_d.field7334_A);
						if (array == null)
						{
							Method5994_A(godotObject);
							P_4?.Invoke(arg1: false, type791_d.field7334_A, null);
						}
						else
						{
							bool flag = godotObject.Call("getSnapshotContents").AsGodotObject()?.Call("writeBytes", array).AsBool() ?? false;
							if (Method6001_A(out text2) || !flag)
							{
								Method5994_A(godotObject);
								P_4?.Invoke(arg1: false, type791_d.field7334_A, "writeBytes: " + text2);
							}
							else
							{
								GodotObject godotObject2 = Method5997_A(P_1, P_2, out text2);
								if (godotObject2 == null)
								{
									Method5994_A(godotObject);
									P_4?.Invoke(arg1: false, type791_d.field7334_A, "metadata: " + text2);
								}
								else
								{
									Method5999_A(field7308_a.Call("commitAndClose", godotObject, godotObject2).AsGodotObject(), "commitAndClose", type791_d.Method6017_A);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				P_4?.Invoke(arg1: false, null, ex.Message);
			}
		}, P_0, true, 3);
	}

	private void Method5994_A(GodotObject P_0)
	{
		field7308_a.Call("discardAndClose", P_0);
		Method6001_A(out var _);
	}

	private static byte[] Method5995_A(GodotObject P_0, out string P_1)
	{
		P_1 = null;
		byte[] array = P_0.Call("getSnapshotContents").AsGodotObject()?.Call("readFully").AsByteArray();
		if (Method6001_A(out var text))
		{
			P_1 = "readFully: " + text;
			return null;
		}
		if (array != null && array.Length != 0)
		{
			return array;
		}
		return null;
	}

	private static GodotObject Method5996_A(Variant P_0, out string P_1)
	{
		P_1 = "";
		GodotObject godotObject = P_0.AsGodotObject();
		if (godotObject == null)
		{
			P_1 = "open: no result";
			return null;
		}
		if (godotObject.Call("isConflict").AsBool())
		{
			P_1 = "open: conflict (the policy should have settled it)";
			return null;
		}
		GodotObject godotObject2 = godotObject.Call("getData").AsGodotObject();
		if (Method6001_A(out P_1) || godotObject2 == null)
		{
			P_1 = "open: " + ((P_1 == "") ? "no snapshot" : P_1);
			return null;
		}
		return godotObject2;
	}

	private static GodotObject Method5997_A(string P_0, long P_1, out string P_2)
	{
		P_2 = "";
		JavaClass javaClass = JavaClassWrapper.Wrap("com.google.android.gms.games.snapshot.SnapshotMetadataChange$Builder");
		if (javaClass == null)
		{
			Method6001_A(out P_2);
			return null;
		}
		GodotObject godotObject = javaClass.Call("SnapshotMetadataChange$Builder").AsGodotObject();
		if (Method6001_A(out P_2) || godotObject == null)
		{
			if (P_2 == "")
			{
				P_2 = "no builder";
			}
			return null;
		}
		godotObject.Call("setDescription", P_0 ?? "");
		if (P_1 > 0)
		{
			godotObject.Call("setPlayedTimeMillis", P_1);
		}
		GodotObject godotObject2 = godotObject.Call("build").AsGodotObject();
		if (Method6001_A(out P_2) || godotObject2 == null)
		{
			if (P_2 == "")
			{
				P_2 = "build() gave nothing";
			}
			return null;
		}
		return godotObject2;
	}

	private void Method5998_A(GodotObject P_0, string P_1, Action<Variant, string> P_2, params Variant[] args)
	{
		try
		{
			GodotObject godotObject = P_0.Call(P_1, args).AsGodotObject();
			if (Method6001_A(out var text) || godotObject == null)
			{
				P_2(default(Variant), P_1 + ": " + ((text == "") ? "no task" : text));
			}
			else
			{
				Method5999_A(godotObject, P_1, P_2);
			}
		}
		catch (Exception ex)
		{
			P_2(default(Variant), P_1 + ": " + ex.Message);
		}
	}

	private void Method5999_A(GodotObject P_0, string P_1, Action<Variant, string> P_2)
	{
		if (P_0 == null)
		{
			Method6001_A(out var text);
			P_2(default(Variant), P_1 + ": " + ((text == "") ? "no task" : text));
			return;
		}
		field7310_A.Add(new Type784_A
		{
			field7317_A = P_0,
			field7318_A = P_1,
			field7319_A = Time.GetTicksMsec(),
			field7320_A = field7313_C,
			field7321_A = P_2
		});
		field7313_C = 30000;
	}

	public void Virtual_A(bool P_0 = false)
	{
		if (field7310_A.Count == 0)
		{
			return;
		}
		ulong ticksMsec = Time.GetTicksMsec();
		if (!P_0 && ticksMsec < field7311_A)
		{
			return;
		}
		field7311_A = ticksMsec + 150;
		Type784_A[] array = field7310_A.ToArray();
		foreach (Type784_A type784_A in array)
		{
			Variant arg = default(Variant);
			string text = null;
			try
			{
				if (!type784_A.field7317_A.Call("isComplete").AsBool())
				{
					if (ticksMsec - type784_A.field7319_A <= (ulong)type784_A.field7320_A)
					{
						continue;
					}
					text = "no answer from Google Play Games";
				}
				else if (!type784_A.field7317_A.Call("isSuccessful").AsBool())
				{
					GodotObject godotObject = type784_A.field7317_A.Call("getException").AsGodotObject();
					text = ((godotObject != null) ? godotObject.Call("toString").AsString() : "request failed");
				}
				else
				{
					arg = type784_A.field7317_A.Call("getResult");
					if (Method6001_A(out var text2))
					{
						text = "getResult: " + text2;
					}
				}
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			field7310_A.Remove(type784_A);
			if (text != null && !text.Contains("26570"))
			{
				Method5982_A($"{type784_A.field7318_A}: {text} ({ticksMsec - type784_A.field7319_A} ms)");
			}
			try
			{
				type784_A.field7321_A?.Invoke(arg, text);
			}
			catch (Exception ex2)
			{
				Method5982_A(type784_A.field7318_A + " handler: " + ex2.Message);
			}
		}
	}

	private static bool Method6001_A(out string P_0)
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
