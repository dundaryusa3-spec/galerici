using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using Godot;
using Recovered_a;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_B;

public static class Type946_m
{

	[CompilerGenerated]
	private sealed class Type952_c
	{
		public string field8548_A;

		internal bool Method7519_A(Type933_k P_0)
		{
			return P_0.Kind == field8548_A;
		}

		internal bool Method7520_a(Type933_k P_0)
		{
			return P_0.Kind == field8548_A;
		}
	}

	public static string field8526_A = "user://plakat.dat";

	private const int field8527_A = 300;

	private const int field8528_a = 60;

	private static readonly int[] field8529_A = new int[4] { 15, 60, 300, 900 };

	private static Type934_L field8530_A;

	private static bool field8531_A;

	private static int field8532_B;

	private static int field8533_b;

	private static ulong field8534_A;

	private static ulong field8535_a;

	private static string field8536_a;

	[CompilerGenerated]
	private static int field8537_C;

	[CompilerGenerated]
	private static Action field8538_A;

	public static int Answers
	{
		[CompilerGenerated]
		get
		{
			return field8537_C;
		}
		[CompilerGenerated]
		private set
		{
			field8537_C = value;
		}
	}

	public static bool On
	{
		get
		{
			if (Type924_h.Method7175_a("plakat"))
			{
				return Type898_F.Ready;
			}
			return false;
		}
	}

	private static bool Shown
	{
		get
		{
			if (field8530_A == null || !Type898_F.Ready || field8530_A.Account != Type898_F.Id)
			{
				return false;
			}
			if (Type924_h.Ready)
			{
				return Type924_h.Method7175_a("plakat");
			}
			return true;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field8538_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field8538_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field8538_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field8538_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method7491_A(string P_0)
	{
		GD.Print("[PlaqueSync] " + P_0);
	}

	public static string Method7494_a(string P_0)
	{
		if (!Shown)
		{
			return null;
		}
		foreach (Type933_k plaque in field8530_A.Plaques)
		{
			if (plaque.Kind == P_0 && !string.IsNullOrEmpty(plaque.Text))
			{
				return plaque.Text;
			}
		}
		return null;
	}

	public static bool Method7495_B(string P_0)
	{
		if (Method7494_a(P_0) != null)
		{
			return !field8530_A.Seen.Contains(P_0);
		}
		return false;
	}

	public static void Method7496_b(string P_0)
	{
		if (field8530_A != null && !field8530_A.Seen.Contains(P_0))
		{
			field8530_A.Seen.Add(P_0);
			Method7499_B();
		}
	}

	public static void Method7497_A()
	{
		field8531_A = false;
		field8532_B = 0;
		field8534_A = (field8535_a = 0uL);
		field8536_a = null;
		field8533_b++;
		Answers = 0;
		field8530_A = null;
		try
		{
			if (FileAccess.FileExists(field8526_A))
			{
				string fileAsString = FileAccess.GetFileAsString(field8526_A);
				if (Type1038_t.Method9848_A(fileAsString) && Type1038_t.Method9856_A(fileAsString, out var json))
				{
					field8530_A = JsonSerializer.Deserialize(json, Type935_l.Default.PlaqueFile);
				}
			}
		}
		catch (Exception ex)
		{
			Method7491_A("the file does not read and is started empty: " + ex.Message);
		}
		if (field8530_A == null)
		{
			field8530_A = new Type934_L();
		}
		Type934_L type934_L = field8530_A;
		if (type934_L.Account == null)
		{
			string text = (type934_L.Account = "");
		}
		type934_L = field8530_A;
		if (type934_L.Plaques == null)
		{
			List<Type933_k> list = (type934_L.Plaques = new List<Type933_k>());
		}
		type934_L = field8530_A;
		if (type934_L.Seen == null)
		{
			List<string> list3 = (type934_L.Seen = new List<string>());
		}
		field8530_A.Plaques.RemoveAll((Type933_k P_0) => P_0 == null || Method7500_C(P_0.Text) != P_0.Text);
	}

	public static void Method7498_a()
	{
		field8530_A = null;
		field8531_A = false;
		field8533_b++;
	}

	private static void Method7499_B()
	{
		if (field8530_A == null)
		{
			return;
		}
		try
		{
			Type1041_u.Method9933_a(field8526_A, Type1038_t.Method9850_B(JsonSerializer.Serialize(field8530_A, Type935_l.Default.PlaqueFile)));
		}
		catch (Exception ex)
		{
			Method7491_A("cannot write " + field8526_A + ": " + ex.Message);
		}
	}

	private static string Method7500_C(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		bool flag = false;
		string text = P_0.Trim();
		foreach (char c in text)
		{
			switch (c)
			{
			case ' ':
				flag = true;
				break;
			default:
				return null;
			case '!':
			case '"':
			case '#':
			case '$':
			case '%':
			case '&':
			case '\'':
			case '(':
			case ')':
			case '*':
			case '+':
			case ',':
			case '-':
			case '.':
			case '/':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '[':
			case '\\':
			case ']':
			case '^':
			case '_':
			case '`':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
			case '{':
			case '|':
			case '}':
			case '~':
				if (flag && stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				flag = false;
				stringBuilder.Append(c);
				break;
			}
		}
		if (stringBuilder.Length < 1 || stringBuilder.Length > 24)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	public static void Method7501_b()
	{
		if (field8530_A != null && !field8531_A && On)
		{
			if (field8536_a != Type898_F.Id)
			{
				field8534_A = 0uL;
				field8532_B = 0;
			}
			if (Type924_h.Ticks >= field8534_A)
			{
				Method7503_c();
			}
		}
	}

	public static void Method7502_C()
	{
		if (field8530_A != null && !field8531_A && Type924_h.Ticks - field8535_a > 60000)
		{
			field8534_A = 0uL;
		}
	}

	private static void Method7503_c()
	{
		field8531_A = true;
		int field8542_A = field8533_b;
		string field8543_A = Type898_F.Id;
		field8536_a = field8543_A;
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = "/v1/plakat"
		}, WireJson.Default.PlaqueListResponse, delegate(Type961_O P_0, PlaqueListResponse P_1)
		{
			if (field8542_A == field8533_b)
			{
				field8531_A = false;
				if (field8543_A != Type898_F.Id)
				{
					field8536_a = null;
				}
				else if (P_0.Ok && P_1 != null && P_1.AccountId == field8543_A)
				{
					field8532_B = 0;
					Answers++;
					field8535_a = Type924_h.Ticks;
					field8534_A = Type924_h.Ticks + 300000;
					Method7504_A(field8543_A, P_1);
				}
				else
				{
					int num = ((P_0.field8588_A && (P_0.field8586_b == "buang" || P_0.field8586_b == "perbarui")) ? field8529_A[^1] : Math.Max(P_0.field8587_a, Type924_h.Method7182_A(field8529_A, field8532_B)));
					field8532_B++;
					field8534_A = Type924_h.Ticks + (ulong)((long)num * 1000L);
				}
			}
		});
	}

	private static void Method7504_A(string P_0, PlaqueListResponse P_1)
	{
		List<Type933_k> field8544_A = new List<Type933_k>();
		foreach (PlaqueInfo field8545_A in P_1.Plaques ?? new List<PlaqueInfo>())
		{
			if (field8545_A != null && PlaqueKinds.IsKnown(field8545_A.Kind) && !field8544_A.Exists((Type933_k type933_k2) => type933_k2.Kind == field8545_A.Kind))
			{
				string text = Method7500_C(field8545_A.Text);
				if (text != null)
				{
					field8544_A.Add(new Type933_k
					{
						Kind = field8545_A.Kind,
						Text = text,
						GrantedAt = field8545_A.GrantedAt
					});
				}
			}
		}
		bool flag = field8530_A.Account != P_0;
		bool flag2 = !flag && field8544_A.Count == field8530_A.Plaques.Count;
		int field8546_A = 0;
		while (flag2 && field8546_A < field8544_A.Count)
		{
			Type933_k type933_k = field8530_A.Plaques.Find((Type933_k type933_k2) => type933_k2.Kind == field8544_A[field8546_A].Kind);
			flag2 = type933_k != null && type933_k.Text == field8544_A[field8546_A].Text && type933_k.GrantedAt == field8544_A[field8546_A].GrantedAt;
			field8546_A++;
		}
		if (!flag2)
		{
			if (flag)
			{
				field8530_A.Account = P_0;
				field8530_A.Seen.Clear();
			}
			field8530_A.Seen.RemoveAll(delegate(string field8548_A)
			{
				Type952_c type952_c = new Type952_c();
				type952_c.field8548_A = field8548_A;
				Type933_k type933_k2 = field8530_A.Plaques.Find(type952_c.Method7519_A);
				Type933_k type933_k3 = field8544_A.Find(type952_c.Method7520_a);
				return type933_k3 == null || type933_k2 == null || type933_k2.GrantedAt != type933_k3.GrantedAt;
			});
			field8530_A.Plaques = field8544_A;
			Method7499_B();
			Method7491_A((field8544_A.Count == 0) ? "the account has no plaque" : $"the account has {field8544_A.Count} plaque(s)");
			Type814_X.Method6304_A(field8538_A, delegate(Action action)
			{
				action();
			});
		}
	}
}
