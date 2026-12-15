using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using ServisJaya;

namespace Recovered_B;

public sealed class Type863_A
{
    public bool PaymentRequired { get; set; }
    public long AdvancePaid { get; set; }
    public string PaymentMethod { get; set; }

    public string EnsurePaymentMethod()
    {
        // Older saves had no payment method until the register collected the money.
        if (PaymentRequired && AdvancePaid == 0 && PaymentMethod is not ("Cash" or "Card"))
            PaymentMethod = (Seed & 1) == 0 ? "Cash" : "Card";
        return PaymentMethod;
    }

	[CompilerGenerated]
	private int field7744_A;

	[CompilerGenerated]
	private string field7745_A;

	[CompilerGenerated]
	private string field7746_a;

	[CompilerGenerated]
	private string field7747_B;

	[CompilerGenerated]
	private Type862_z field7748_A;

	[CompilerGenerated]
	private long field7749_A;

	[CompilerGenerated]
	private PriceTier field7750_A = PriceTier.Wajar;

	[CompilerGenerated]
	private bool field7751_A;

	[CompilerGenerated]
	private int field7752_a;

	[CompilerGenerated]
	private float field7753_A;

	[CompilerGenerated]
	private TicketState field7754_A;

	[CompilerGenerated]
	private bool field7755_a;

	[CompilerGenerated]
	private int field7756_B;

	[CompilerGenerated]
	private List<float> field7757_A = new List<float>();

	[CompilerGenerated]
	private float field7758_a;

	[CompilerGenerated]
	private int field7759_b;

	[CompilerGenerated]
	private int field7760_C = -1;

	[CompilerGenerated]
	private int field7761_c;

	[CompilerGenerated]
	private float field7762_B;

	[CompilerGenerated]
	private bool field7763_B;

	[CompilerGenerated]
	private float field7764_b;

	[CompilerGenerated]
	private float field7765_C;

	[CompilerGenerated]
	private long field7766_a;

	[CompilerGenerated]
	private Type1105_J field7767_A;

	[CompilerGenerated]
	private string field7768_b;

	[CompilerGenerated]
	private string field7769_C;

	[CompilerGenerated]
	private bool field7770_b;

	[CompilerGenerated]
	private int field7771_D;

	[CompilerGenerated]
	private float field7772_c;

	[CompilerGenerated]
	private int field7773_d;

	[CompilerGenerated]
	private float field7774_D;

	[CompilerGenerated]
	private int field7775_E;

	[CompilerGenerated]
	private bool field7776_C;

	[CompilerGenerated]
	private int field7777_e;

	[CompilerGenerated]
	private long field7778_B;

	[CompilerGenerated]
	private float field7779_d;

	[CompilerGenerated]
	private bool field7780_c;

	[CompilerGenerated]
	private bool field7781_D;

	[CompilerGenerated]
	private int field7782_F;

	[CompilerGenerated]
	private string field7783_c;

	[CompilerGenerated]
	private long field7784_b;

	[CompilerGenerated]
	private Type1308_t field7785_A;

	private Type1087_B[] field7786_A;

	private Type1090_c field7787_A;

	[CompilerGenerated]
	private Type1316_w field7788_A;

	[JsonIgnore]
	private Type1087_B[] field7789_a;

	[JsonIgnore]
	private string field7790_D;

	[CompilerGenerated]
	private int field7791_f;

	[CompilerGenerated]
	private bool field7792_d;

	public int No
	{
		[CompilerGenerated]
		get
		{
			return field7744_A;
		}
		[CompilerGenerated]
		set
		{
			field7744_A = value;
		}
	}

	public string DeviceId
	{
		[CompilerGenerated]
		get
		{
			return field7745_A;
		}
		[CompilerGenerated]
		set
		{
			field7745_A = value;
		}
	}

	public string FaultId
	{
		[CompilerGenerated]
		get
		{
			return field7746_a;
		}
		[CompilerGenerated]
		set
		{
			field7746_a = value;
		}
	}

	public string Complaint
	{
		[CompilerGenerated]
		get
		{
			return field7747_B;
		}
		[CompilerGenerated]
		set
		{
			field7747_B = value;
		}
	}

	public Type862_z Customer
	{
		[CompilerGenerated]
		get
		{
			return field7748_A;
		}
		[CompilerGenerated]
		set
		{
			field7748_A = value;
		}
	}

	public long Price
	{
		[CompilerGenerated]
		get
		{
			return field7749_A;
		}
		[CompilerGenerated]
		set
		{
			field7749_A = value;
		}
	}

	public PriceTier Tier
	{
		[CompilerGenerated]
		get
		{
			return field7750_A;
		}
		[CompilerGenerated]
		set
		{
			field7750_A = value;
		}
	}

	public bool WaitInShop
	{
		[CompilerGenerated]
		get
		{
			return field7751_A;
		}
		[CompilerGenerated]
		set
		{
			field7751_A = value;
		}
	}

	public int DueDay
	{
		[CompilerGenerated]
		get
		{
			return field7752_a;
		}
		[CompilerGenerated]
		set
		{
			field7752_a = value;
		}
	}

	public float DueMinute
	{
		[CompilerGenerated]
		get
		{
			return field7753_A;
		}
		[CompilerGenerated]
		set
		{
			field7753_A = value;
		}
	}

	public TicketState State
	{
		[CompilerGenerated]
		get
		{
			return field7754_A;
		}
		[CompilerGenerated]
		set
		{
			field7754_A = value;
		}
	}

	public bool Diagnosed
	{
		[CompilerGenerated]
		get
		{
			return field7755_a;
		}
		[CompilerGenerated]
		set
		{
			field7755_a = value;
		}
	}

	public int StepIndex
	{
		[CompilerGenerated]
		get
		{
			return field7756_B;
		}
		[CompilerGenerated]
		set
		{
			field7756_B = value;
		}
	}

	public List<float> StepScores
	{
		[CompilerGenerated]
		get
		{
			return field7757_A;
		}
		[CompilerGenerated]
		set
		{
			field7757_A = value;
		}
	}

	public float Quality
	{
		[CompilerGenerated]
		get
		{
			return field7758_a;
		}
		[CompilerGenerated]
		set
		{
			field7758_a = value;
		}
	}

	public int Seed
	{
		[CompilerGenerated]
		get
		{
			return field7759_b;
		}
		[CompilerGenerated]
		set
		{
			field7759_b = value;
		}
	}

	public int SlotIndex
	{
		[CompilerGenerated]
		get
		{
			return field7760_C;
		}
		[CompilerGenerated]
		set
		{
			field7760_C = value;
		}
	}

	public int AcceptedDay
	{
		[CompilerGenerated]
		get
		{
			return field7761_c;
		}
		[CompilerGenerated]
		set
		{
			field7761_c = value;
		}
	}

	public float AcceptedMinute
	{
		[CompilerGenerated]
		get
		{
			return field7762_B;
		}
		[CompilerGenerated]
		set
		{
			field7762_B = value;
		}
	}

	public bool ByAssistant
	{
		[CompilerGenerated]
		get
		{
			return field7763_B;
		}
		[CompilerGenerated]
		set
		{
			field7763_B = value;
		}
	}

	public float AssistProgress
	{
		[CompilerGenerated]
		get
		{
			return field7764_b;
		}
		[CompilerGenerated]
		set
		{
			field7764_b = value;
		}
	}

	public float Stars
	{
		[CompilerGenerated]
		get
		{
			return field7765_C;
		}
		[CompilerGenerated]
		set
		{
			field7765_C = value;
		}
	}

	public long Tip
	{
		[CompilerGenerated]
		get
		{
			return field7766_a;
		}
		[CompilerGenerated]
		set
		{
			field7766_a = value;
		}
	}

	[JsonIgnore]
	public Type1089_C Device => Type1082_a.Method10204_a(DeviceId);

	[JsonIgnore]
	public Type1090_c Fault
	{
		get
		{
			if (Resto == null)
			{
				return Type1082_a.Method10205_B(FaultId);
			}
			return Method6642_a();
		}
	}

	[JsonIgnore]
	public Type1087_B[] Steps
	{
		get
		{
			object obj;
			if (Pc == null)
			{
				if (Resto != null)
				{
					return Method6641_A();
				}
				obj = Fault?.Steps;
				if (obj == null)
				{
					return Array.Empty<Type1087_B>();
				}
			}
			else
			{
				obj = Method6646_B();
			}
			return (Type1087_B[])obj;
		}
	}

	[JsonIgnore]
	public bool IsActive
	{
		get
		{
			TicketState state = State;
			if ((uint)(state - 1) <= 3u)
			{
				return true;
			}
			return false;
		}
	}

	[JsonIgnore]
	public string Title => Type870_c.Method6855_b(Device?.Name) + " — " + Type870_c.Method6855_b(Fault?.Name);

	public Type1105_J Free
	{
		[CompilerGenerated]
		get
		{
			return field7767_A;
		}
		[CompilerGenerated]
		set
		{
			field7767_A = value;
		}
	}

	public string Worker
	{
		[CompilerGenerated]
		get
		{
			return field7768_b;
		}
		[CompilerGenerated]
		set
		{
			field7768_b = value;
		}
	}

	public string Assign
	{
		[CompilerGenerated]
		get
		{
			return field7769_C;
		}
		[CompilerGenerated]
		set
		{
			field7769_C = value;
		}
	}

	[JsonIgnore]
	public string WorkerId
	{
		get
		{
			if (!ByAssistant)
			{
				return null;
			}
			return Worker ?? "asisten";
		}
	}

	[JsonIgnore]
	public Type1198_z WorkerDef
	{
		get
		{
			if (!ByAssistant)
			{
				return null;
			}
			return Type1202_b.Method11531_A(Worker) ?? Type1202_b.Yoga;
		}
	}

	[JsonIgnore]
	public string WorkerName => WorkerDef?.Name ?? "Yoga";

	public bool Rush
	{
		[CompilerGenerated]
		get
		{
			return field7770_b;
		}
		[CompilerGenerated]
		set
		{
			field7770_b = value;
		}
	}

	public int RushDay
	{
		[CompilerGenerated]
		get
		{
			return field7771_D;
		}
		[CompilerGenerated]
		set
		{
			field7771_D = value;
		}
	}

	public float RushMinute
	{
		[CompilerGenerated]
		get
		{
			return field7772_c;
		}
		[CompilerGenerated]
		set
		{
			field7772_c = value;
		}
	}

	public int FinishedDay
	{
		[CompilerGenerated]
		get
		{
			return field7773_d;
		}
		[CompilerGenerated]
		set
		{
			field7773_d = value;
		}
	}

	public float FinishedMinute
	{
		[CompilerGenerated]
		get
		{
			return field7774_D;
		}
		[CompilerGenerated]
		set
		{
			field7774_D = value;
		}
	}

	public int KwParts
	{
		[CompilerGenerated]
		get
		{
			return field7775_E;
		}
		[CompilerGenerated]
		set
		{
			field7775_E = value;
		}
	}

	public bool IsWarranty
	{
		[CompilerGenerated]
		get
		{
			return field7776_C;
		}
		[CompilerGenerated]
		set
		{
			field7776_C = value;
		}
	}

	public int OriginNo
	{
		[CompilerGenerated]
		get
		{
			return field7777_e;
		}
		[CompilerGenerated]
		set
		{
			field7777_e = value;
		}
	}

	public long OriginPrice
	{
		[CompilerGenerated]
		get
		{
			return field7778_B;
		}
		[CompilerGenerated]
		set
		{
			field7778_B = value;
		}
	}

	public float OriginQuality
	{
		[CompilerGenerated]
		get
		{
			return field7779_d;
		}
		[CompilerGenerated]
		set
		{
			field7779_d = value;
		}
	}

	public bool FakeClaim
	{
		[CompilerGenerated]
		get
		{
			return field7780_c;
		}
		[CompilerGenerated]
		set
		{
			field7780_c = value;
		}
	}

	public bool ClaimChecked
	{
		[CompilerGenerated]
		get
		{
			return field7781_D;
		}
		[CompilerGenerated]
		set
		{
			field7781_D = value;
		}
	}

	public int Extra
	{
		[CompilerGenerated]
		get
		{
			return field7782_F;
		}
		[CompilerGenerated]
		set
		{
			field7782_F = value;
		}
	}

	public string ExtraText
	{
		[CompilerGenerated]
		get
		{
			return field7783_c;
		}
		[CompilerGenerated]
		set
		{
			field7783_c = value;
		}
	}

	public long ExtraPrice
	{
		[CompilerGenerated]
		get
		{
			return field7784_b;
		}
		[CompilerGenerated]
		set
		{
			field7784_b = value;
		}
	}

	[JsonIgnore]
	public Type1308_t Resto
	{
		[CompilerGenerated]
		get
		{
			return field7785_A;
		}
		[CompilerGenerated]
		set
		{
			field7785_A = value;
		}
	}

	public Type1316_w Pc
	{
		[CompilerGenerated]
		get
		{
			return field7788_A;
		}
		[CompilerGenerated]
		set
		{
			field7788_A = value;
		}
	}

	[JsonIgnore]
	public bool IsPc => Pc != null;

	public int AdRetries
	{
		[CompilerGenerated]
		get
		{
			return field7791_f;
		}
		[CompilerGenerated]
		set
		{
			field7791_f = value;
		}
	}

	public bool AdHint
	{
		[CompilerGenerated]
		get
		{
			return field7792_d;
		}
		[CompilerGenerated]
		set
		{
			field7792_d = value;
		}
	}

	[JsonIgnore]
	public bool Aided
	{
		get
		{
			if (AdRetries <= 0)
			{
				return AdHint;
			}
			return true;
		}
	}

	private Type1087_B[] Method6641_A()
	{
		return field7786_A ?? (field7786_A = Type1082_a.Method10217_A(Resto.Item.Layers));
	}

	private Type1090_c Method6642_a()
	{
		Type1090_c type1090_c = field7787_A;
		if (type1090_c == null)
		{
			Type1090_c type1090_c2 = new Type1090_c
			{
				Id = FaultId,
				DeviceId = DeviceId,
				Name = Type1161_t.Method11169_A(Resto.Item.DefId)?.Name ?? "",
				Complaints = Array.Empty<string>(),
				Diagnosis = "",
				Steps = Method6641_A(),
				Weight = 0f,
				WorkMinutes = 0,
				Difficulty = (DeviceId == "radio" || DeviceId == "kipas") ? 1 : ((DeviceId == "boombox") ? 2 : 3)
			};
			type1090_c = (field7787_A = type1090_c2);
		}
		return type1090_c;
	}

	private Type1087_B[] Method6646_B()
	{
		string text = string.Join("|", from P_0 in Pc.Parts
			orderby P_0.Key
			select P_0.Key + "=" + P_0.Value);
		if (field7789_a == null || text != field7790_D)
		{
			field7789_a = Type1322_y.Method13285_A(Pc.Parts);
			field7790_D = text;
		}
		return field7789_a;
	}
}
