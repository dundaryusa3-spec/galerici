using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using Godot;
using Recovered_B;
using Recovered_H;
using Recovered_I;

namespace Recovered_a;

public static class Type792_W
{
	public enum Phase
	{
		Off,
		Unknown,
		SignedOut,
		Checking,
		Ready,
		Failed
	}

	public sealed class Type794_a
	{
		[CompilerGenerated]
		private string field7368_A;

		[CompilerGenerated]
		private string field7369_a;

		[CompilerGenerated]
		private long field7370_A;

		[CompilerGenerated]
		private int field7371_A;

		public string Rev
		{
			[CompilerGenerated]
			get
			{
				return field7368_A;
			}
			[CompilerGenerated]
			set
			{
				field7368_A = value;
			}
		}

		public string Device
		{
			[CompilerGenerated]
			get
			{
				return field7369_a;
			}
			[CompilerGenerated]
			set
			{
				field7369_a = value;
			}
		}

		public long Time
		{
			[CompilerGenerated]
			get
			{
				return field7370_A;
			}
			[CompilerGenerated]
			set
			{
				field7370_A = value;
			}
		}

		public int Slot
		{
			[CompilerGenerated]
			get
			{
				return field7371_A;
			}
			[CompilerGenerated]
			set
			{
				field7371_A = value;
			}
		}
	}

	public sealed class Type795_B
	{
		public int field7372_A;

		public Type867_b field7373_A;

		public Type867_b field7374_a;

		public Type794_a field7375_A;

		internal string field7376_A;

		internal string field7377_a;

		public bool field7378_A;
	}

	internal sealed class Type796_b
	{
		[CompilerGenerated]
		private string field7379_A;

		[CompilerGenerated]
		private string field7380_a;

		public string Rev
		{
			[CompilerGenerated]
			get
			{
				return field7379_A;
			}
			[CompilerGenerated]
			set
			{
				field7379_A = value;
			}
		}

		public string Hash
		{
			[CompilerGenerated]
			get
			{
				return field7380_a;
			}
			[CompilerGenerated]
			set
			{
				field7380_a = value;
			}
		}
	}

	internal sealed class Type797_C
	{
		[CompilerGenerated]
		private string field7381_A;

		[CompilerGenerated]
		private string field7382_a;

		[CompilerGenerated]
		private List<Type796_b> field7383_A;

		public string Rev
		{
			[CompilerGenerated]
			get
			{
				return field7381_A;
			}
			[CompilerGenerated]
			set
			{
				field7381_A = value;
			}
		}

		public string Hash
		{
			[CompilerGenerated]
			get
			{
				return field7382_a;
			}
			[CompilerGenerated]
			set
			{
				field7382_a = value;
			}
		}

		public List<Type796_b> Sent
		{
			[CompilerGenerated]
			get
			{
				return field7383_A;
			}
			[CompilerGenerated]
			set
			{
				field7383_A = value;
			}
		}
	}

	internal sealed class Type798_c
	{
		[CompilerGenerated]
		private string field7384_A;

		[CompilerGenerated]
		private Dictionary<string, Type797_C> field7385_A = new Dictionary<string, Type797_C>();

		[CompilerGenerated]
		private bool field7386_A;

		public string Player
		{
			[CompilerGenerated]
			get
			{
				return field7384_A;
			}
			[CompilerGenerated]
			set
			{
				field7384_A = value;
			}
		}

		public Dictionary<string, Type797_C> Slots
		{
			[CompilerGenerated]
			get
			{
				return field7385_A;
			}
			[CompilerGenerated]
			set
			{
				field7385_A = value;
			}
		}

		public bool Server
		{
			[CompilerGenerated]
			get
			{
				return field7386_A;
			}
			[CompilerGenerated]
			set
			{
				field7386_A = value;
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Type799_D
	{
		public static readonly Type799_D field7387_A = new Type799_D();

		internal bool Method6109_A(bool P_0)
		{
			return P_0;
		}

		internal void Method6110_A(Action P_0)
		{
			P_0();
		}

		internal void Method6111_A(bool P_0, string P_1)
		{
			if (!P_0)
			{
				Method6032_A(Phase.SignedOut, P_1);
			}
			else
			{
				Method6068_G();
			}
		}

		internal void Method6112_a(bool P_0, string P_1)
		{
			if (!P_0)
			{
				Method6032_A(Phase.SignedOut, P_1 ?? (OnServer ? null : Type870_c.Method6855_b("tidak jadi masuk")));
			}
			else
			{
				Method6068_G();
			}
		}

		internal void Method6113_B(bool P_0, string P_1)
		{
			Method6050_A(P_0);
		}

		internal void Method6114_a(Action P_0)
		{
			P_0();
		}

		internal void Method6115_b(bool P_0, string P_1)
		{
			Method6050_A(P_0);
		}

		internal void Method6116_B(Action P_0)
		{
			P_0();
		}

		internal void Method6117_A(string P_0, string P_1)
		{
			field7359_c = P_0;
			field7356_C = true;
			field7357_c = false;
			Type814_X.Method6304_A(field7346_A, delegate(Action action)
			{
				action();
			});
		}

		internal void Method6118_b(Action P_0)
		{
			P_0();
		}

		internal void Method6119_C(Action P_0)
		{
			P_0();
		}

		internal void Method6120_c(Action P_0)
		{
			P_0();
		}
	}

	[CompilerGenerated]
	private sealed class Type803_F
	{
		public Type782_v field7412_A;

		internal void Method6130_A(string P_0, string P_1)
		{
			Type804_f type804_f = new Type804_f
			{
				field7414_A = this
			};
			if (field7412_A == field7340_A)
			{
				PlayerName = P_1;
				if (P_0 != null && Prop1067_N.Player != null && Prop1067_N.Player != P_0)
				{
					Method6031_A("another player signed in: the slots are compared afresh");
					Prop1067_N.Slots.Clear();
				}
				if (P_0 != null && Prop1067_N.Player != P_0)
				{
					Prop1067_N.Player = P_0;
					Method6056_F();
				}
				type804_f.field7413_A = null;
				field7351_a = 3;
				for (int i = 1; i <= 3; i++)
				{
					Type805_G type805_G = new Type805_G
					{
						field7416_A = type804_f,
						field7415_A = i
					};
					field7412_A.Virtual_A(Method6058_B(type805_G.field7415_A), type805_G.Method6133_A);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type804_f
	{
		public string field7413_A;

		public Type803_F field7414_A;
	}

	[CompilerGenerated]
	private sealed class Type805_G
	{
		public int field7415_A;

		public Type804_f field7416_A;

		internal void Method6133_A(byte[] P_0, string P_1)
		{
			if (field7416_A.field7414_A.field7412_A != field7340_A)
			{
				return;
			}
			if (P_1 != null)
			{
				field7416_A.field7413_A = P_1;
			}
			else
			{
				try
				{
					Method6070_A(field7415_A, P_0);
				}
				catch (Exception ex)
				{
					field7416_A.field7413_A = ex.Message;
				}
			}
			if (--field7351_a <= 0)
			{
				if (field7416_A.field7413_A != null)
				{
					Method6032_A(Phase.Failed, field7416_A.field7413_A);
				}
				else
				{
					Method6032_A(Phase.Ready);
				}
			}
		}
	}

	public const string field7336_A = "user://cloud_sync.json";

	private const string field7337_a = "SJC1";

	private const string field7338_B = "SJC2";

	private const int field7339_A = 4;

	public static Type782_v field7340_A;

	[CompilerGenerated]
	private static Phase field7341_A = Phase.Off;

	[CompilerGenerated]
	private static string field7342_b;

	[CompilerGenerated]
	private static string field7343_C;

	public static readonly List<Type795_B> field7344_A = new List<Type795_B>();

	public static bool field7345_A;

	[CompilerGenerated]
	private static Action field7346_A;

	private static Type798_c field7347_A;

	private static bool field7348_a;

	private static bool field7349_B;

	private static bool field7350_b;

	private static int field7351_a;

	private static readonly bool[] field7352_A = new bool[4];

	private static readonly bool[] field7353_a = new bool[4];

	private static readonly string[] field7354_A = new string[4];

	private static Type782_v field7355_a;

	private static bool field7356_C;

	private static bool field7357_c;

	private static bool field7358_D;

	private static string field7359_c;

	internal static bool field7360_d = false;

	public static Phase State
	{
		[CompilerGenerated]
		get
		{
			return field7341_A;
		}
		[CompilerGenerated]
		private set
		{
			field7341_A = value;
		}
	}

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return field7342_b;
		}
		[CompilerGenerated]
		private set
		{
			field7342_b = value;
		}
	}

	public static string PlayerName
	{
		[CompilerGenerated]
		get
		{
			return field7343_C;
		}
		[CompilerGenerated]
		private set
		{
			field7343_C = value;
		}
	}

	public static string PlayerId
	{
		get
		{
			if (field7340_A != null)
			{
				return Prop1067_N.Player;
			}
			return null;
		}
	}

	public static bool Active => field7340_A != null;

	public static bool SignedIn
	{
		get
		{
			Phase state = State;
			if ((uint)(state - 3) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public static bool Uploading => Array.Exists(field7352_A, (bool P_0) => P_0);

	public static bool OnServer => field7340_A is Type969_r;

	public static Type782_v Games
	{
		get
		{
			object obj = field7355_a;
			if (obj == null)
			{
				if (!OnServer)
				{
					return field7340_A;
				}
				obj = null;
			}
			return (Type782_v)obj;
		}
	}

	public static bool GamesSignedIn
	{
		get
		{
			if (field7355_a == null)
			{
				if (!OnServer)
				{
					return SignedIn;
				}
				return false;
			}
			return field7356_C;
		}
	}

	public static bool GamesChecking
	{
		get
		{
			if (field7355_a == null)
			{
				if (!OnServer)
				{
					return State == Phase.Checking;
				}
				return false;
			}
			return field7357_c;
		}
	}

	public static string GamesPlayerId
	{
		get
		{
			if (field7355_a == null)
			{
				if (!OnServer)
				{
					return PlayerId;
				}
				return null;
			}
			return field7359_c;
		}
	}

	public static bool Looked
	{
		get
		{
			bool flag = State == Phase.Ready;
			if (!flag)
			{
				bool flag2 = field7355_a != null;
				if (flag2)
				{
					Phase state = State;
					bool flag3 = ((state == Phase.SignedOut || state == Phase.Failed) ? true : false);
					flag2 = flag3;
				}
				flag = flag2;
			}
			return flag;
		}
	}

	private static Type798_c Prop1067_N
	{
		get
		{
			if (field7347_A != null)
			{
				return field7347_A;
			}
			try
			{
				if (FileAccess.FileExists("user://cloud_sync.json"))
				{
					using FileAccess fileAccess = FileAccess.Open("user://cloud_sync.json", FileAccess.ModeFlags.Read);
					field7347_A = JsonSerializer.Deserialize(fileAccess.GetAsText(), Type807_w.Default.Notes);
				}
			}
			catch (Exception ex)
			{
				GD.PushWarning("[Cloud] cannot read user://cloud_sync.json: " + ex.Message);
			}
			if (field7347_A == null)
			{
				field7347_A = new Type798_c();
			}
			Type798_c type798_c = field7347_A;
			if (type798_c.Slots == null)
			{
				Dictionary<string, Type797_C> dictionary = (type798_c.Slots = new Dictionary<string, Type797_C>());
			}
			return field7347_A;
		}
	}

	private static bool CanTakeDown
	{
		get
		{
			bool flag = Type841_x.Root == null;
			if (!flag)
			{
				GameRoot.Screen current = Type841_x.Root.Current;
				bool flag2 = (uint)current <= 1u;
				flag = flag2 && !Type841_x.Root.Starting && Type841_x.State == null;
			}
			return flag;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field7346_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field7346_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field7346_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field7346_A, value, action2);
		}
		while ((object)action != action2);
	}

	private static void Method6031_A(string P_0)
	{
		GD.Print("[Cloud] " + P_0);
	}

	private static void Method6032_A(Phase P_0, string P_1 = null)
	{
		State = P_0;
		LastError = P_1;
		if (P_1 != null)
		{
			Method6031_A(P_0.ToString() + ": " + P_1);
		}
		Type814_X.Method6304_A(field7346_A, delegate(Action action)
		{
			action();
		});
	}

	public static void Method6033_A()
	{
		if (field7340_A == null && !Type1045_v.Active)
		{
			field7340_A = Type783_E.Method5983_A();
			if (field7340_A != null)
			{
				State = Phase.Unknown;
				field7349_B = true;
			}
		}
	}

	public static void Method6034_a()
	{
		if (!Type1045_v.Active)
		{
			Method6035_B();
		}
	}

	internal static void Method6035_B()
	{
		if (!(field7340_A is Type969_r))
		{
			if (field7340_A == null)
			{
				field7340_A = new Type969_r();
				State = Phase.Unknown;
			}
			else if (Prop1067_N.Server)
			{
				Method6042_d();
			}
		}
	}

	public static void Method6036_A(Type782_v P_0, bool P_1 = false)
	{
		field7340_A = P_0;
		field7347_A = null;
		field7348_a = false;
		field7349_B = P_1 && P_0 != null;
		field7350_b = false;
		field7351_a = 0;
		field7344_A.Clear();
		field7345_A = false;
		Array.Clear(field7352_A);
		Array.Clear(field7353_a);
		Array.Clear(field7354_A);
		State = ((P_0 != null) ? Phase.Unknown : Phase.Off);
		LastError = null;
		PlayerName = null;
		field7355_a = null;
		field7356_C = (field7357_c = (field7358_D = false));
		field7359_c = null;
	}

	public static void Method6037_b()
	{
		if (field7340_A == null)
		{
			return;
		}
		Method6048_E();
		if (field7348_a)
		{
			if (field7350_b && field7351_a == 0 && State == Phase.Ready)
			{
				Method6068_G();
			}
			return;
		}
		field7348_a = true;
		field7340_A.Virtual_A(delegate(bool P_0, string P_1)
		{
			if (!P_0)
			{
				Method6032_A(Phase.SignedOut, P_1);
			}
			else
			{
				Method6068_G();
			}
		});
	}

	public static void Method6038_C()
	{
		if (field7340_A == null || State == Phase.Checking)
		{
			return;
		}
		field7348_a = true;
		Method6032_A(Phase.Checking);
		field7340_A.Virtual_a(delegate(bool P_0, string P_1)
		{
			if (!P_0)
			{
				Method6032_A(Phase.SignedOut, P_1 ?? (OnServer ? null : Type870_c.Method6855_b("tidak jadi masuk")));
			}
			else
			{
				Method6068_G();
			}
		});
	}

	public static void Method6039_c()
	{
		if (field7340_A == null)
		{
			return;
		}
		field7340_A.Virtual_A();
		field7355_a?.Virtual_A();
		if (!field7348_a || field7351_a > 0 || State == Phase.Checking)
		{
			return;
		}
		if (field7349_B && !OnServer)
		{
			Method6041_D();
			return;
		}
		bool flag = OnServer && Type898_F.Stopped;
		if (flag)
		{
			Phase state = State;
			bool flag2 = (uint)(state - 4) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			field7344_A.Clear();
			Method6032_A(Phase.SignedOut);
		}
		else if (field7340_A.Stale)
		{
			Method6068_G();
		}
	}

	public static void Method6040_A(int P_0)
	{
		if (field7340_A == null || !Uploading)
		{
			return;
		}
		ulong num = Time.GetTicksMsec() + (ulong)P_0;
		while (Uploading && field7340_A.Waiting > 0 && Time.GetTicksMsec() < num)
		{
			field7340_A.Virtual_A(true);
			if (Uploading)
			{
				OS.DelayMsec(40);
			}
		}
	}

	private static void Method6041_D()
	{
		if (Type969_r.Available && !Uploading && field7344_A.Count <= 0 && !field7350_b && CanTakeDown && (State == Phase.Ready || (State == Phase.SignedOut && LastError == null)))
		{
			Method6031_A("the saves of this phone move from Google Play Games to the server");
			Prop1067_N.Server = true;
			Method6056_F();
			Method6042_d();
			Method6037_b();
		}
	}

	private static void Method6042_d()
	{
		field7355_a = field7340_A;
		field7356_C = SignedIn;
		field7358_D = field7348_a;
		field7359_c = (field7348_a ? Prop1067_N.Player : null);
		field7340_A = new Type969_r();
		field7348_a = false;
		field7350_b = false;
		field7351_a = 0;
		field7344_A.Clear();
		Array.Clear(field7352_A);
		Array.Clear(field7353_a);
		Array.Clear(field7354_A);
		PlayerName = null;
		Method6032_A(Phase.Unknown);
	}

	private static void Method6048_E()
	{
		if (field7355_a != null && !field7358_D)
		{
			field7358_D = true;
			field7357_c = true;
			field7355_a.Virtual_A(delegate(bool P_0, string P_1)
			{
				Method6050_A(P_0);
			});
		}
	}

	public static void Method6049_e()
	{
		if (field7355_a == null)
		{
			if (!OnServer)
			{
				Method6038_C();
			}
		}
		else if (!field7357_c)
		{
			field7358_D = true;
			field7357_c = true;
			Type814_X.Method6304_A(field7346_A, delegate(Action P_0)
			{
				P_0();
			});
			field7355_a.Virtual_a(delegate(bool P_0, string P_1)
			{
				Method6050_A(P_0);
			});
		}
	}

	private static void Method6050_A(bool P_0)
	{
		if (field7355_a == null)
		{
			return;
		}
		if (!P_0)
		{
			field7356_C = (field7357_c = false);
			Type814_X.Method6304_A(field7346_A, delegate(Action action)
			{
				action();
			});
			return;
		}
		field7355_a.Virtual_A(delegate(string text, string text2)
		{
			field7359_c = text;
			field7356_C = true;
			field7357_c = false;
			Type814_X.Method6304_A(field7346_A, delegate(Action action)
			{
				action();
			});
		});
	}

	private static Type797_C Method6052_a(int P_0)
	{
		if (!Prop1067_N.Slots.TryGetValue(P_0.ToString(), out var value))
		{
			return null;
		}
		return value;
	}

	private static void Method6053_A(int P_0, string P_1, string P_2)
	{
		Prop1067_N.Slots[P_0.ToString()] = new Type797_C
		{
			Rev = P_1,
			Hash = P_2
		};
		Method6056_F();
	}

	private static void Method6054_a(int P_0, string P_1, string P_2)
	{
		Type797_C type797_C = Method6052_a(P_0);
		if (type797_C == null)
		{
			type797_C = (Prop1067_N.Slots[P_0.ToString()] = new Type797_C());
		}
		Type797_C type797_C3 = type797_C;
		if (type797_C3.Sent == null)
		{
			List<Type796_b> list = (type797_C3.Sent = new List<Type796_b>());
		}
		type797_C.Sent.Add(new Type796_b
		{
			Rev = P_1,
			Hash = P_2
		});
		if (type797_C.Sent.Count > 4)
		{
			type797_C.Sent.RemoveRange(0, type797_C.Sent.Count - 4);
		}
		Method6056_F();
	}

	private static Type796_b Method6055_A(int P_0, string P_1)
	{
		if (P_1 != null)
		{
			return Method6052_a(P_0)?.Sent?.Find((Type796_b type796_b) => type796_b != null && type796_b.Rev == P_1);
		}
		return null;
	}

	private static void Method6056_F()
	{
		try
		{
			Type1041_u.Method9933_a("user://cloud_sync.json", JsonSerializer.Serialize(Prop1067_N, Type807_w.Default.Notes));
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Cloud] cannot write user://cloud_sync.json: " + ex.Message);
		}
	}

	private static string Method6057_a(string P_0)
	{
		return P_0?.Sha256Text();
	}

	public static string Method6058_B(int P_0)
	{
		return "sj_slot" + P_0;
	}

	internal static byte[] Method6059_A(Type794_a P_0, string P_1, string P_2, bool P_3)
	{
		string text = JsonSerializer.Serialize(P_0, Type807_w.Default.Meta);
		if (P_3 && Type1038_t.Method9856_A(P_1.Trim(), out var text2))
		{
			byte[] array = Type1038_t.Method9851_b(text2);
			string text3;
			byte[] array2 = ((!string.IsNullOrWhiteSpace(P_2) && Type1038_t.Method9856_A(P_2.Trim(), out text3)) ? Type1038_t.Method9851_b(text3) : Array.Empty<byte>());
			byte[] bytes = Encoding.UTF8.GetBytes("SJC2\n" + text + "\n");
			byte[] array3 = new byte[bytes.Length + 8 + array.Length + array2.Length];
			Buffer.BlockCopy(bytes, 0, array3, 0, bytes.Length);
			int num = bytes.Length;
			num = Method6060_A(array3, num, array);
			Method6060_A(array3, num, array2);
			return array3;
		}
		return Encoding.UTF8.GetBytes("SJC1\n" + text + "\n" + P_1.Trim() + "\n" + (P_2 ?? "").Trim());
	}

	private static int Method6060_A(byte[] P_0, int P_1, byte[] P_2)
	{
		P_0[P_1] = (byte)P_2.Length;
		P_0[P_1 + 1] = (byte)(P_2.Length >> 8);
		P_0[P_1 + 2] = (byte)(P_2.Length >> 16);
		P_0[P_1 + 3] = (byte)(P_2.Length >> 24);
		Buffer.BlockCopy(P_2, 0, P_0, P_1 + 4, P_2.Length);
		return P_1 + 4 + P_2.Length;
	}

	private static byte[] Method6061_A(byte[] P_0, ref int P_1)
	{
		if (P_1 + 4 > P_0.Length)
		{
			return null;
		}
		int num = P_0[P_1] | (P_0[P_1 + 1] << 8) | (P_0[P_1 + 2] << 16) | (P_0[P_1 + 3] << 24);
		if (num < 0 || P_1 + 4 + num > P_0.Length)
		{
			return null;
		}
		byte[] array = new byte[num];
		Buffer.BlockCopy(P_0, P_1 + 4, array, 0, num);
		P_1 += 4 + num;
		return array;
	}

	public static bool Method6062_A(byte[] P_0, out Type794_a P_1, out string P_2, out string P_3, out Type867_b P_4)
	{
		P_1 = null;
		P_2 = null;
		P_3 = "";
		P_4 = null;
		try
		{
			if (P_0 == null || P_0.Length < 6)
			{
				return false;
			}
			if (P_0[0] == 83 && P_0[1] == 74 && P_0[2] == 67 && P_0[3] == 50 && P_0[4] == 10)
			{
				int num = Array.IndexOf(P_0, (byte)10, 5);
				if (num < 0)
				{
					return false;
				}
				P_1 = JsonSerializer.Deserialize(Encoding.UTF8.GetString(P_0, 5, num - 5), Type807_w.Default.Meta);
				int num2 = num + 1;
				byte[] array = Method6061_A(P_0, ref num2);
				byte[] array2 = Method6061_A(P_0, ref num2);
				if (array == null || array.Length == 0 || array2 == null)
				{
					return false;
				}
				if (!Type1038_t.Method9853_A(array, out var text))
				{
					return false;
				}
				P_2 = Type1038_t.Method9850_B(text);
				P_3 = ((array2.Length != 0 && Type1038_t.Method9853_A(array2, out var text2)) ? Type1038_t.Method9850_B(text2) : "");
			}
			else
			{
				string[] array3 = Encoding.UTF8.GetString(P_0).Split('\n');
				if (array3.Length < 3 || array3[0].Trim() != "SJC1")
				{
					return false;
				}
				P_1 = JsonSerializer.Deserialize(array3[1], Type807_w.Default.Meta);
				P_2 = array3[2].Trim();
				P_3 = ((array3.Length > 3) ? array3[3].Trim() : "");
			}
			P_4 = Type1041_u.Method9941_B(P_2);
			return P_1?.Rev != null && P_4 != null;
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Cloud] a cloud copy does not read: " + ex.Message);
			return false;
		}
	}

	private static Type794_a Method6063_b(int P_0)
	{
		return new Type794_a
		{
			Rev = Guid.NewGuid().ToString("N"),
			Device = Method6064_f(),
			Time = (long)Time.GetUnixTimeFromSystem(),
			Slot = P_0
		};
	}

	private static string Method6064_f()
	{
		try
		{
			string modelName = OS.GetModelName();
			return (string.IsNullOrWhiteSpace(modelName) || modelName == "GenericDevice") ? OS.GetName() : modelName;
		}
		catch
		{
			return "?";
		}
	}

	public static void Method6065_C(int P_0)
	{
		Method6067_A(P_0, false);
	}

	private static bool Method6066_A(Type867_b P_0)
	{
		if (P_0 != null && P_0.Uji)
		{
			if (Type1045_v.Active)
			{
				return field7360_d;
			}
			return true;
		}
		return false;
	}

	private static void Method6067_A(int P_0, bool P_1)
	{
		if (field7340_A == null || !SignedIn || P_0 < 1 || P_0 > 3 || (!P_1 && field7344_A.Exists((Type795_B type795_B) => type795_B.field7372_A == P_0)))
		{
			return;
		}
		if (field7352_A[P_0])
		{
			field7353_a[P_0] = true;
		}
		else
		{
			if (!Type1041_u.Method9940_A(P_0, out var field7407_a, out var field7408_B))
			{
				return;
			}
			Type867_b field7411_A = Type1041_u.Method9941_B(field7407_a);
			if (Method6066_A(field7411_A))
			{
				Method6031_A($"slot {P_0} not sent: a test shop (written by a scenario run) stays on this device");
				return;
			}
			Type794_a field7406_A = Method6063_b(P_0);
			Type782_v field7409_A = field7340_A;
			string field7404_A = Method6052_a(P_0)?.Rev;
			string field7410_b = Method6057_a(field7407_a);
			bool field7405_a = false;
			field7352_A[P_0] = true;
			field7409_A.Virtual_A(Method6058_B(P_0), $"Slot {P_0} · {Type1041_u.Method9947_C(field7411_A)} · {Type1077_y.Method10139_A(field7411_A.Money)} · Level {field7411_A.Level}", (long)(field7411_A.PlaySeconds * 1000.0), delegate(byte[] array)
			{
				if (P_1 || array == null || !Method6062_A(array, out var type794_a, out var _, out var _, out var _) || !(type794_a.Rev != field7404_A) || Method6055_A(P_0, type794_a.Rev) != null)
				{
					byte[] result = Method6059_A(field7406_A, field7407_a, field7408_B, field7409_A.Compact);
					Method6054_a(P_0, field7406_A.Rev, field7410_b);
					return result;
				}
				field7405_a = true;
				return (byte[])null;
			}, delegate(bool flag, byte[] array, string text)
			{
				if (field7409_A == field7340_A)
				{
					field7352_A[P_0] = false;
					if (flag)
					{
						Method6053_A(P_0, field7406_A.Rev, field7410_b);
						field7354_A[P_0] = null;
						Method6031_A($"slot {P_0} sent up ({Type1041_u.Method9947_C(field7411_A)})");
					}
					else if (field7405_a)
					{
						Method6031_A($"slot {P_0} not sent: the cloud holds a copy this phone has not seen");
					}
					else if (text != null)
					{
						Method6031_A($"slot {P_0} not sent: {text}");
					}
					if (field7353_a[P_0])
					{
						field7353_a[P_0] = false;
						Method6067_A(P_0, P_1);
					}
					Type814_X.Method6304_A(field7346_A, Type799_D.field7387_A.Method6119_C);
				}
			});
		}
	}

	public static void Method6068_G()
	{
		if (field7340_A == null || field7351_a > 0)
		{
			return;
		}
		Type782_v field7412_A = field7340_A;
		field7350_b = false;
		Method6032_A(Phase.Checking);
		Type803_F CS_0024_003C_003E8__locals0 = new Type803_F { field7412_A = field7412_A };
		field7412_A.Virtual_A(delegate(string P_0, string P_1)
		{
			Type804_f type804_f = new Type804_f();
			type804_f.field7414_A = CS_0024_003C_003E8__locals0;
			if (field7412_A == field7340_A)
			{
				PlayerName = P_1;
				if (P_0 != null && Prop1067_N.Player != null && Prop1067_N.Player != P_0)
				{
					Method6031_A("another player signed in: the slots are compared afresh");
					Prop1067_N.Slots.Clear();
				}
				if (P_0 != null && Prop1067_N.Player != P_0)
				{
					Prop1067_N.Player = P_0;
					Method6056_F();
				}
				type804_f.field7413_A = null;
				field7351_a = 3;
				for (int i = 1; i <= 3; i++)
				{
					Type805_G type805_G = new Type805_G();
					type805_G.field7416_A = type804_f;
					type805_G.field7415_A = i;
					field7412_A.Virtual_A(Method6058_B(type805_G.field7415_A), type805_G.Method6133_A);
				}
			}
		});
	}

	private static void Method6070_A(int P_0, byte[] P_1)
	{
		field7344_A.RemoveAll((Type795_B type795_B) => type795_B.field7372_A == P_0);
		string text;
		string text2;
		bool flag = Type1041_u.Method9940_A(P_0, out text, out text2);
		if (!Method6062_A(P_1, out var type794_a, out var text3, out var text4, out var type867_b))
		{
			if (P_1 != null)
			{
				Method6031_A($"slot {P_0}: the cloud copy does not read, it is replaced");
			}
			if (flag)
			{
				Method6067_A(P_0, P_1 != null);
			}
			return;
		}
		Type796_b type796_b = Method6055_A(P_0, type794_a.Rev);
		if (type796_b != null && type794_a.Rev != Method6052_a(P_0)?.Rev)
		{
			Method6053_A(P_0, type794_a.Rev, type796_b.Hash);
		}
		Type797_C type797_C = Method6052_a(P_0);
		bool flag2 = flag && Method6057_a(text) != type797_C?.Hash;
		if (type794_a.Rev == type797_C?.Rev)
		{
			if (flag2)
			{
				Method6065_C(P_0);
			}
			else if (!flag)
			{
				Method6072_A(P_0, type794_a, text3, text4, type867_b);
			}
			return;
		}
		if (!flag || (type797_C != null && type797_C.Rev != null && !flag2))
		{
			Method6072_A(P_0, type794_a, text3, text4, type867_b);
			return;
		}
		Type867_b type867_b2 = Type1041_u.Method9941_B(text);
		if (Method6071_A(text, text3))
		{
			Method6053_A(P_0, type794_a.Rev, Method6057_a(text));
			return;
		}
		field7344_A.Add(new Type795_B
		{
			field7372_A = P_0,
			field7373_A = type867_b2,
			field7374_a = type867_b,
			field7375_A = type794_a,
			field7376_A = text3,
			field7377_a = text4
		});
		Method6031_A($"slot {P_0}: the phone ({Type1041_u.Method9947_C(type867_b2)}) and the cloud ({Type1041_u.Method9947_C(type867_b)}) both went on: the player decides");
	}

	private static bool Method6071_A(string P_0, string P_1)
	{
		if (Type1038_t.Method9856_A(P_0, out var text) && Type1038_t.Method9856_A(P_1, out var text2))
		{
			return text == text2;
		}
		return false;
	}

	private static void Method6072_A(int P_0, Type794_a P_1, string P_2, string P_3, Type867_b P_4)
	{
		if (!CanTakeDown)
		{
			field7350_b = true;
			Method6031_A($"slot {P_0}: a newer copy waits in the cloud (a game is running, it comes down at the title screen)");
			return;
		}
		if (!Type1041_u.Method9943_A(P_0, P_2, P_3))
		{
			Method6031_A($"slot {P_0}: the cloud copy could not be written to the phone");
			return;
		}
		Type1041_u.Method9940_A(P_0, out var text, out var _);
		Method6053_A(P_0, P_1.Rev, Method6057_a(text));
		field7345_A = true;
		Method6031_A($"slot {P_0} taken from the cloud ({Type1041_u.Method9947_C(P_4)}, from {P_1.Device})");
	}

	public static void Method6073_A(Type795_B P_0, bool P_1)
	{
		if (P_0 != null && field7344_A.Remove(P_0))
		{
			if (P_1)
			{
				Method6072_A(P_0.field7372_A, P_0.field7375_A, P_0.field7376_A, P_0.field7377_a, P_0.field7374_a);
			}
			else
			{
				Method6067_A(P_0.field7372_A, true);
			}
			Type814_X.Method6304_A(field7346_A, delegate(Action action)
			{
				action();
			});
		}
	}

	public static string Method6074_g()
	{
		return State switch
		{
			Phase.Checking => Type870_c.Method6855_b("Cloud: memeriksa..."), 
			Phase.Ready => (field7344_A.Count > 0) ? Type870_c.Method6855_b("Cloud: perlu dipilih") : Type870_c.Method6855_b("Cloud: aktif"), 
			Phase.Failed => Type870_c.Method6855_b("Cloud: gagal tersambung"), 
			Phase.SignedOut => (OnServer && !Type898_F.Stopped) ? Type870_c.Method6855_b("Cloud: belum tersambung") : Type870_c.Method6855_b("Cloud: belum masuk"), 
			_ => "Cloud", 
		};
	}

	public static string Method6075_H()
	{
		return State switch
		{
			Phase.Checking => Type870_c.Method6855_b("memeriksa..."), 
			Phase.Ready => (field7344_A.Count > 0) ? Type870_c.Method6855_b("perlu dipilih") : "", 
			Phase.Failed => Type870_c.Method6855_b("gagal tersambung"), 
			Phase.SignedOut => (OnServer && !Type898_F.Stopped) ? Type870_c.Method6855_b("belum tersambung") : Type870_c.Method6855_b("belum masuk"), 
			_ => "", 
		};
	}

	public static string Method6076_c(int P_0)
	{
		if (field7344_A.Exists((Type795_B type795_B) => type795_B.field7372_A == P_0))
		{
			return Type870_c.Method6855_b("berbeda dengan cloud, perlu dipilih");
		}
		bool flag = Type1041_u.Method9924_c(P_0);
		if (field7352_A[P_0])
		{
			return Type870_c.Method6855_b("sedang dikirim");
		}
		if (!flag)
		{
			return Type870_c.Method6855_b("kosong");
		}
		if (Method6066_A(Type1041_u.Method9925_D(P_0)))
		{
			return Type870_c.Method6855_b("toko uji, tidak dikirim ke cloud");
		}
		Type797_C type797_C = Method6052_a(P_0);
		if (type797_C == null || type797_C.Rev == null)
		{
			return Type870_c.Method6855_b("belum ada di cloud");
		}
		if (!Type1041_u.Method9940_A(P_0, out var text, out var _) || !(Method6057_a(text) == type797_C.Hash))
		{
			return Type870_c.Method6855_b("ada perubahan yang belum dikirim");
		}
		return Type870_c.Method6855_b("tersimpan di cloud");
	}
}
