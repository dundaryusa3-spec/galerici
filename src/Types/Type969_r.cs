using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_a;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

namespace Recovered_I;

public sealed class Type969_r : Type782_v
{
	private sealed class Type970_A
	{
		public string field8620_A = "";

		public byte[] field8621_A;
	}

	[CompilerGenerated]
	private sealed class Type974_C
	{
		public string field8636_A;

		public string field8637_a;

		public Type969_r field8638_A;

		public int field8639_A;

		public byte[] field8640_A;

		public Action<bool, byte[], string> field8641_A;

		public byte[] field8642_a;

		public Type970_A field8643_A;

		public bool field8644_A;

		public string field8645_B;

		public Func<byte[], byte[]> field8646_A;

		internal void Method7633_A(Type961_O P_0, SlotInfo P_1)
		{
			Type975_c type975_c = new Type975_c
			{
				field8648_A = this,
				field8647_A = P_0
			};
			if (P_1 != null && P_1.Revision == field8636_A && field8637_a == Type898_F.Id)
			{
				field8638_A.field8612_A[field8639_A] = new Type970_A
				{
					field8620_A = field8636_A,
					field8621_A = field8640_A
				};
				Method7620_A(field8639_A, field8640_A);
				field8641_A?.Invoke(arg1: true, field8642_a, null);
				return;
			}
			if (field8638_A.field8612_A[field8639_A] == field8643_A)
			{
				field8638_A.field8612_A[field8639_A] = null;
			}
			if (P_1 != null)
			{
				field8641_A?.Invoke(arg1: false, field8642_a, "the cloud moved on");
			}
			else if (type975_c.field8647_A.field8585_B != "simpanan_bentrok" || !field8644_A || field8637_a != Type898_F.Id)
			{
				field8641_A?.Invoke(arg1: false, field8642_a, type975_c.field8647_A.ToString());
			}
			else
			{
				field8638_A.Virtual_A(field8645_B, type975_c.Method7635_A);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Type975_c
	{
		public Type961_O field8647_A;

		public Type974_C field8648_A;

		internal void Method7635_A(byte[] P_0, string P_1)
		{
			if (P_1 != null || field8648_A.field8638_A.field8612_A[field8648_A.field8639_A] == null)
			{
				field8648_A.field8641_A?.Invoke(arg1: false, field8648_A.field8642_a, P_1 ?? field8647_A.ToString());
			}
			else
			{
				field8648_A.field8638_A.Method7615_A(field8648_A.field8639_A, field8648_A.field8645_B, field8648_A.field8646_A, field8648_A.field8641_A, false);
			}
		}
	}

	public static string field8609_A = "user://cloud_slot";

	private const int field8610_A = 8000;

	private const string field8611_a = "sj_slot";

	private readonly Type970_A[] field8612_A = new Type970_A[4];

	private string field8613_B = "";

	private string field8614_b;

	private bool field8615_A;

	private int field8616_a = 262144;

	private bool field8617_a;

	private readonly List<Action<SlotListResponse, string>> field8618_A = new List<Action<SlotListResponse, string>>();

	private readonly List<(Action<bool, string> Done, ulong Until)> field8619_A = new List<(Action<bool, string>, ulong)>();

	public static bool Available
	{
		get
		{
			if (Type924_h.Method7175_a("simpanan"))
			{
				return Type898_F.Ready;
			}
			return false;
		}
	}

	public bool Compact => true;

	public int Waiting => 0;

	public bool Stale
	{
		get
		{
			bool available = Available;
			bool num = available && (!field8615_A || (field8614_b != null && field8614_b != Type898_F.Id));
			field8615_A = available;
			if (num)
			{
				field8614_b = Type898_F.Id;
			}
			return num;
		}
	}

	private static void Method7599_A(string P_0)
	{
		GD.Print("[Cloud] " + P_0);
	}

	public void Virtual_A(Action<bool, string> P_0)
	{
		if (Available)
		{
			field8615_A = true;
			P_0?.Invoke(arg1: true, null);
		}
		else if (!Type924_h.Active)
		{
			P_0?.Invoke(arg1: false, null);
		}
		else
		{
			field8619_A.Add((P_0, Time.GetTicksMsec() + 8000));
		}
	}

	public void Virtual_a(Action<bool, string> P_0)
	{
		Virtual_A(P_0);
	}

	public void Virtual_A(Action<string, string> P_0)
	{
		Method7609_a();
		field8614_b = Type898_F.Id;
		P_0?.Invoke((Type898_F.Id.Length > 0) ? Type898_F.Id : null, null);
	}

	public void Virtual_A(bool P_0 = false)
	{
		if (field8619_A.Count == 0)
		{
			return;
		}
		bool available = Available;
		ulong ticksMsec = Time.GetTicksMsec();
		for (int num = field8619_A.Count - 1; num >= 0; num--)
		{
			(Action<bool, string>, ulong) tuple = field8619_A[num];
			if (available || ticksMsec >= tuple.Item2)
			{
				field8619_A.RemoveAt(num);
				if (available)
				{
					field8615_A = true;
				}
				try
				{
					tuple.Item1?.Invoke(available, available ? null : Method7608_A());
				}
				catch (Exception ex)
				{
					GD.PushWarning("[Cloud] " + ex);
				}
			}
		}
	}

	private static string Method7608_A()
	{
		if (Type924_h.Ready)
		{
			if (!Type924_h.Method7176_B("simpanan"))
			{
				if (Type924_h.Method7175_a("simpanan"))
				{
					return "the device has no account yet";
				}
				return "the server has saves switched off";
			}
			return "the server wants a newer game for saves";
		}
		return "the server did not answer";
	}

	private void Method7609_a()
	{
		if (!(field8613_B == Type898_F.Id))
		{
			field8613_B = Type898_F.Id;
			Array.Clear(field8612_A);
		}
	}

	private static int Method7610_a(string P_0)
	{
		if (P_0 == null || !P_0.StartsWith("sj_slot", StringComparison.Ordinal) || !int.TryParse(P_0.AsSpan("sj_slot".Length), out var result) || result < 1 || result > 3)
		{
			return 0;
		}
		return result;
	}

	public void Virtual_A(string P_0, Action<byte[], string> P_1)
	{
		int field8624_A = Method7610_a(P_0);
		if (field8624_A == 0)
		{
			P_1?.Invoke(null, "not a slot: " + P_0);
			return;
		}
		if (!Available)
		{
			P_1?.Invoke(null, Method7608_A());
			return;
		}
		Method7609_a();
		string field8623_A = field8613_B;
		Method7613_A(delegate(SlotListResponse slotListResponse, string text)
		{
			if (text != null)
			{
				P_1?.Invoke(null, text);
			}
			else if (field8623_A != Type898_F.Id)
			{
				P_1?.Invoke(null, "the account changed");
			}
			else
			{
				SlotInfo slotInfo = slotListResponse.Slots?.Find((SlotInfo slotInfo2) => slotInfo2 != null && slotInfo2.Number == field8624_A);
				if (slotInfo == null || string.IsNullOrEmpty(slotInfo.Revision))
				{
					field8612_A[field8624_A] = new Type970_A();
					P_1?.Invoke(null, null);
				}
				else
				{
					Type970_A type970_A = field8612_A[field8624_A];
					if (type970_A != null && type970_A.field8620_A == slotInfo.Revision && type970_A.field8621_A != null)
					{
						P_1?.Invoke(type970_A.field8621_A, null);
					}
					else
					{
						byte[] array = Method7619_a(field8624_A);
						if (array != null && Method7617_A(array) == slotInfo.Hash)
						{
							field8612_A[field8624_A] = new Type970_A
							{
								field8620_A = slotInfo.Revision,
								field8621_A = array
							};
							P_1?.Invoke(array, null);
						}
						else
						{
							Method7612_A(field8624_A, field8623_A, P_1);
						}
					}
				}
			}
		});
	}

	private void Method7612_A(int P_0, string P_1, Action<byte[], string> P_2)
	{
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = ApiRoutes.Slot(P_0)
		}, WireJson.Default.SlotContent, delegate(Type961_O type961_O, SlotContent slotContent)
		{
			byte[] bytes;
			if (P_1 != Type898_F.Id)
			{
				P_2?.Invoke(null, "the account changed");
			}
			else if (slotContent == null)
			{
				if (type961_O.field8585_B == "tidak_ditemukan")
				{
					field8612_A[P_0] = new Type970_A();
					P_2?.Invoke(null, null);
				}
				else
				{
					P_2?.Invoke(null, type961_O.ToString());
				}
			}
			else if (!Base64Url.TryDecode(slotContent.Content, out bytes) || bytes.Length == 0 || string.IsNullOrEmpty(slotContent.Revision))
			{
				P_2?.Invoke(null, "slot " + P_0 + ": the content does not read");
			}
			else if (!string.IsNullOrEmpty(slotContent.Hash) && Method7617_A(bytes) != slotContent.Hash)
			{
				P_2?.Invoke(null, "slot " + P_0 + ": the content is not what the server says it sent");
			}
			else
			{
				field8612_A[P_0] = new Type970_A
				{
					field8620_A = slotContent.Revision,
					field8621_A = bytes
				};
				Method7620_A(P_0, bytes);
				Method7599_A($"slot {P_0} downloaded ({bytes.Length} bytes)");
				P_2?.Invoke(bytes, null);
			}
		});
	}

	private void Method7613_A(Action<SlotListResponse, string> P_0)
	{
		field8618_A.Add(P_0);
		if (field8617_a)
		{
			return;
		}
		field8617_a = true;
		Type924_h.Method7181_A(new Type960_n
		{
			field8578_a = "/v1/slot"
		}, WireJson.Default.SlotListResponse, delegate(Type961_O type961_O, SlotListResponse slotListResponse)
		{
			field8617_a = false;
			if (slotListResponse != null && slotListResponse.MaxSize > 0)
			{
				field8616_a = slotListResponse.MaxSize;
			}
			Action<SlotListResponse, string>[] array = field8618_A.ToArray();
			field8618_A.Clear();
			Action<SlotListResponse, string>[] array2 = array;
			foreach (Action<SlotListResponse, string> action in array2)
			{
				try
				{
					action(slotListResponse, (slotListResponse == null) ? type961_O.ToString() : null);
				}
				catch (Exception ex)
				{
					GD.PushWarning("[Cloud] " + ex);
				}
			}
		});
	}

	public void Virtual_A(string P_0, string P_1, long P_2, Func<byte[], byte[]> P_3, Action<bool, byte[], string> P_4)
	{
		int field8632_A = Method7610_a(P_0);
		if (field8632_A == 0)
		{
			P_4?.Invoke(arg1: false, null, "not a slot: " + P_0);
			return;
		}
		if (!Available)
		{
			P_4?.Invoke(arg1: false, null, Method7608_A());
			return;
		}
		Method7609_a();
		if (field8612_A[field8632_A] != null)
		{
			Method7615_A(field8632_A, P_0, P_3, P_4, true);
			return;
		}
		Virtual_A(P_0, delegate(byte[] array, string text)
		{
			if (text != null || field8612_A[field8632_A] == null)
			{
				P_4?.Invoke(arg1: false, null, text ?? "the slot could not be read");
			}
			else
			{
				Method7615_A(field8632_A, P_0, P_3, P_4, true);
			}
		});
	}

	private void Method7615_A(int P_0, string P_1, Func<byte[], byte[]> P_2, Action<bool, byte[], string> P_3, bool P_4)
	{
		Type970_A field8643_A = field8612_A[P_0];
		byte[] field8642_a = field8643_A.field8621_A;
		byte[] field8640_A;
		try
		{
			field8640_A = P_2(field8642_a);
		}
		catch (Exception ex)
		{
			P_3?.Invoke(arg1: false, field8642_a, ex.Message);
			return;
		}
		if (field8640_A == null)
		{
			P_3?.Invoke(arg1: false, field8642_a, null);
			return;
		}
		if (field8640_A.Length > field8616_a)
		{
			P_3?.Invoke(arg1: false, field8642_a, $"the save is larger than the server takes ({field8640_A.Length} > {field8616_a} bytes)");
			return;
		}
		string field8637_a = Type898_F.Id;
		string field8636_A = Method7616_B();
		Type974_C CS_0024_003C_003E8__locals0 = new Type974_C { field8636_A = field8636_A, field8637_a = field8637_a, field8638_A = this, field8639_A = P_0, field8640_A = field8640_A, field8641_A = P_3, field8642_a = field8642_a, field8643_A = field8643_A, field8644_A = P_4, field8645_B = P_1, field8646_A = P_2 };
		Type924_h.Method7181_A(new Type960_n
		{
			field8577_A = "PUT",
			field8578_a = ApiRoutes.Slot(P_0),
			field8579_B = Type966_P.Method7590_A(new SlotWriteRequest
			{
				Revision = field8636_A,
				BaseRevision = field8643_A.field8620_A,
				Content = Base64Url.Encode(field8640_A),
				AccountId = field8637_a
			}, WireJson.Default.SlotWriteRequest)
		}, WireJson.Default.SlotInfo, delegate(Type961_O field8647_A, SlotInfo slotInfo)
		{
			Type975_c type975_c = new Type975_c();
			type975_c.field8648_A = CS_0024_003C_003E8__locals0;
			type975_c.field8647_A = field8647_A;
			if (slotInfo != null && slotInfo.Revision == field8636_A && field8637_a == Type898_F.Id)
			{
				field8612_A[P_0] = new Type970_A
				{
					field8620_A = field8636_A,
					field8621_A = field8640_A
				};
				Method7620_A(P_0, field8640_A);
				P_3?.Invoke(arg1: true, field8642_a, null);
			}
			else
			{
				if (field8612_A[P_0] == field8643_A)
				{
					field8612_A[P_0] = null;
				}
				if (slotInfo != null)
				{
					P_3?.Invoke(arg1: false, field8642_a, "the cloud moved on");
				}
				else if (type975_c.field8647_A.field8585_B != "simpanan_bentrok" || !P_4 || field8637_a != Type898_F.Id)
				{
					P_3?.Invoke(arg1: false, field8642_a, type975_c.field8647_A.ToString());
				}
				else
				{
					Virtual_A(P_1, type975_c.Method7635_A);
				}
			}
		});
	}

	private static string Method7616_B()
	{
		using Crypto crypto = new Crypto();
		return Base64Url.Encode(crypto.GenerateRandomBytes(18));
	}

	private static string Method7617_A(byte[] P_0)
	{
		using HashingContext hashingContext = new HashingContext();
		hashingContext.Start(HashingContext.HashType.Sha256);
		hashingContext.Update(P_0);
		return hashingContext.Finish().HexEncode();
	}

	private static string Method7618_A(int P_0)
	{
		return field8609_A + P_0 + ".bin";
	}

	private static byte[] Method7619_a(int P_0)
	{
		try
		{
			string path = Method7618_A(P_0);
			if (!FileAccess.FileExists(path))
			{
				return null;
			}
			byte[] fileAsBytes = FileAccess.GetFileAsBytes(path);
			return (fileAsBytes == null || fileAsBytes.Length == 0) ? null : fileAsBytes;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void Method7620_A(int P_0, byte[] P_1)
	{
		try
		{
			using FileAccess fileAccess = FileAccess.Open(Method7618_A(P_0), FileAccess.ModeFlags.Write);
			fileAccess?.StoreBuffer(P_1);
		}
		catch (Exception ex)
		{
			Method7599_A("cannot keep the cloud copy of slot " + P_0 + ": " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void Method7623_A(Type961_O P_0, SlotListResponse P_1)
	{
		field8617_a = false;
		if (P_1 != null && P_1.MaxSize > 0)
		{
			field8616_a = P_1.MaxSize;
		}
		Action<SlotListResponse, string>[] array = field8618_A.ToArray();
		field8618_A.Clear();
		Action<SlotListResponse, string>[] array2 = array;
		foreach (Action<SlotListResponse, string> action in array2)
		{
			try
			{
				action(P_1, (P_1 == null) ? P_0.ToString() : null);
			}
			catch (Exception ex)
			{
				GD.PushWarning("[Cloud] " + ex);
			}
		}
	}
}
