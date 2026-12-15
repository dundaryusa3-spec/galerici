using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_C;

public class Type1218_G
{
	public readonly struct Type1219_A : IEquatable<Type1219_A>
	{
		[CompilerGenerated]
		private readonly string field12337_A;

		[CompilerGenerated]
		private readonly int field12338_A;

		[CompilerGenerated]
		private readonly int field12339_a;

		[CompilerGenerated]
		private readonly Type863_A field12340_A;

		public string PartId
		{
			[CompilerGenerated]
			get
			{
				return field12337_A;
			}
			[CompilerGenerated]
			init
			{
				field12337_A = value;
			}
		}

		public int Needed
		{
			[CompilerGenerated]
			get
			{
				return field12338_A;
			}
			[CompilerGenerated]
			init
			{
				field12338_A = value;
			}
		}

		public int Missing
		{
			[CompilerGenerated]
			get
			{
				return field12339_a;
			}
			[CompilerGenerated]
			init
			{
				field12339_a = value;
			}
		}

		public Type863_A First
		{
			[CompilerGenerated]
			get
			{
				return field12340_A;
			}
			[CompilerGenerated]
			init
			{
				field12340_A = value;
			}
		}

		public Type1219_A(string P_0, int P_1, int P_2, Type863_A P_3)
		{
			field12337_A = P_0;
			field12338_A = P_1;
			field12339_a = P_2;
			field12340_A = P_3;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PosOwnerNeed");
			stringBuilder.Append(" { ");
			if (Method12547_A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Method12547_A(StringBuilder P_0)
		{
			P_0.Append("PartId = ");
			P_0.Append((object?)PartId);
			P_0.Append(", Needed = ");
			P_0.Append(Needed.ToString());
			P_0.Append(", Missing = ");
			P_0.Append(Missing.ToString());
			P_0.Append(", First = ");
			P_0.Append(First);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Type1219_A P_0, Type1219_A P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Type1219_A P_0, Type1219_A P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<string>.Default.GetHashCode(field12337_A) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(field12338_A)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(field12339_a)) * -1521134295 + EqualityComparer<Type863_A>.Default.GetHashCode(field12340_A);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Type1219_A)
			{
				return Equals((Type1219_A)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Type1219_A P_0)
		{
			if (EqualityComparer<string>.Default.Equals(field12337_A, P_0.field12337_A) && EqualityComparer<int>.Default.Equals(field12338_A, P_0.field12338_A) && EqualityComparer<int>.Default.Equals(field12339_a, P_0.field12339_a))
			{
				return EqualityComparer<Type863_A>.Default.Equals(field12340_A, P_0.field12340_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void Method12553_A(out string P_0, out int P_1, out int P_2, out Type863_A P_3)
		{
			P_0 = PartId;
			P_1 = Needed;
			P_2 = Missing;
			P_3 = First;
		}
	}

	public readonly struct Type1220_a
	{
		[CompilerGenerated]
		private readonly bool field12341_A;

		[CompilerGenerated]
		private readonly string field12342_A;

		[CompilerGenerated]
		private readonly bool field12343_a;

		[CompilerGenerated]
		private readonly int field12344_A;

		[CompilerGenerated]
		private readonly float field12345_A;

		[CompilerGenerated]
		private readonly float field12346_a;

		[CompilerGenerated]
		private readonly bool field12347_B;

		public bool Can
		{
			[CompilerGenerated]
			get
			{
				return field12341_A;
			}
			[CompilerGenerated]
			init
			{
				field12341_A = value;
			}
		}

		public string Note
		{
			[CompilerGenerated]
			get
			{
				return field12342_A;
			}
			[CompilerGenerated]
			init
			{
				field12342_A = value;
			}
		}

		public bool Specialist
		{
			[CompilerGenerated]
			get
			{
				return field12343_a;
			}
			[CompilerGenerated]
			init
			{
				field12343_a = value;
			}
		}

		public int Over
		{
			[CompilerGenerated]
			get
			{
				return field12344_A;
			}
			[CompilerGenerated]
			init
			{
				field12344_A = value;
			}
		}

		public float Minutes
		{
			[CompilerGenerated]
			get
			{
				return field12345_A;
			}
			[CompilerGenerated]
			init
			{
				field12345_A = value;
			}
		}

		public float Quality
		{
			[CompilerGenerated]
			get
			{
				return field12346_a;
			}
			[CompilerGenerated]
			init
			{
				field12346_a = value;
			}
		}

		public bool WaitsForParts
		{
			[CompilerGenerated]
			get
			{
				return field12347_B;
			}
			[CompilerGenerated]
			init
			{
				field12347_B = value;
			}
		}
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1231_G
	{
		public Type1218_G field12422_A;

		public List<(string id, float w)> field12423_A;
	}

	[CompilerGenerated]
	private sealed class Type1233_H
	{
		public Type1201_B field12426_A;

		public int field12427_A;

		public Type1198_z field12428_A;

		public string field12429_A;

		public bool field12430_A;

		public Type1218_G field12431_A;

		internal string Method12651_A()
		{
			if (field12426_A.Rank <= field12427_A && field12431_A.Method12333_A(field12428_A, out var _))
			{
				return null;
			}
			return field12431_A.Method12493_a(0, Type870_c.Method6859_A("{0} baru mau bicara, lalu tersenyum: pangkatnya sudah kamu urus. Ia kembali ke mejanya.", field12428_A.Name));
		}

		internal string Method12652_a()
		{
			string text = Method12651_A();
			if (text != null)
			{
				return text;
			}
			field12431_A.Method12334_A(field12428_A, true);
			return field12431_A.Method12493_a(0, Type870_c.Method6859_A("{0} tersenyum lebar dan langsung kembali ke mejanya. Pangkatnya kini {1}.", field12428_A.Name, field12429_A));
		}

		internal string Method12653_B()
		{
			string text = Method12651_A();
			if (text != null)
			{
				return text;
			}
			field12431_A.Method11704_A(100000L, Type870_c.Method6859_A("Bonus {0}", field12428_A.Name));
			field12426_A.AskDay = field12431_A.State.Day + 6;
			return field12431_A.Method12493_a(1, field12430_A ? Type870_c.Method6859_A("\"Terima kasih, Nak.\" {0} melipat amplopnya rapi-rapi.", field12428_A.Name) : Type870_c.Method6859_A("\"Wah, makasih, Mas!\" {0} menyimpan amplopnya baik-baik.", field12428_A.Name));
		}

		internal string Method12654_b()
		{
			string text = Method12651_A();
			if (text != null)
			{
				return text;
			}
			field12426_A.SulkUntil = field12431_A.State.Day + 2 - 1;
			field12426_A.AskDay = field12431_A.State.Day + 4;
			return field12431_A.Method12493_a(2, field12430_A ? Type870_c.Method6859_A("\"Ya sudah, Nak.\" {0} kembali ke mejanya tanpa bicara lagi.", field12428_A.Name) : Type870_c.Method6859_A("\"Oh... ya sudah, Mas.\" {0} kembali bekerja tanpa semangat.", field12428_A.Name));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1253_R
	{
		public bool field12463_A;
	}

	public const string field12237_A = "absensi";

	public static readonly string[] field12238_A = new string[5]
	{
		Type870_c.Method6860_d("ada acara keluarga di kampung"),
		Type870_c.Method6860_d("mengantar ibunya periksa ke puskesmas"),
		Type870_c.Method6860_d("mengurus perpanjangan SIM"),
		Type870_c.Method6860_d("anaknya menerima rapor di sekolah"),
		Type870_c.Method6860_d("ada hajatan saudara dekat")
	};

	public const string field12239_a = "absen_leave_seen";

	public const string field12240_B = "Baru pertama kali: jawabanmu berlaku untuk besok dan tercatat di Lapak POS, menu Pengajuan Cuti.";

	private static readonly string field12241_b = Type870_c.Method6860_d("Baru pertama kali: jawabanmu berlaku untuk besok dan tercatat di Lapak POS, menu Pengajuan Cuti.");

	public static Func<bool> field12242_A;

	private const float field12243_A = 1.9f;

	private const float field12244_a = 35f;

	public static bool? field12245_A;

	[CompilerGenerated]
	private string field12246_C = "bangkrut";

	[CompilerGenerated]
	private DebtOutcome field12247_A;

	[CompilerGenerated]
	private long field12248_A;

	[CompilerGenerated]
	private Type1273_J field12249_A;

	private readonly List<Type1276_K> field12250_A = new List<Type1276_K>();

	public const string field12251_c = "staff_kasir";

	public const string field12252_D = "kasir_rules_card";

	public const string field12253_d = "kasir_rules_news";

	public const string field12254_E = "kasir_rules_seen";

	public static Func<long> field12255_A = () => (long)Time.GetUnixTimeFromSystem();

	[CompilerGenerated]
	private bool field12256_A;

	[CompilerGenerated]
	private static bool field12257_a;

	[CompilerGenerated]
	private static bool field12258_B;

	public const string field12259_e = "klub_visit";

	public const string field12260_F = "klub_news";

	public const string field12261_f = "klub_news";

	[CompilerGenerated]
	private Type1303_S field12262_A;

	[CompilerGenerated]
	private (string Key, int Medal, bool NewLine, bool Better) field12263_A;

	[CompilerGenerated]
	private static bool field12264_b;

	public const string field12265_G = "lantai2_build";

	public const string field12266_g = "k_tikar";

	public const string field12267_H = "sisa_renovasi";

	private const string field12268_h = "k_springbed";

	private const string field12269_I = "k_kasur";

	public const string field12270_i = "loft_news";

	public const string field12271_J = "loft_news_seen";

	public const string field12272_j = "loft_news";

	public const string field12273_K = "resto_news";

	public const string field12274_k = "resto_news_seen";

	public const string field12275_L = "resto_news";

	public static bool field12276_C;

	[CompilerGenerated]
	private bool field12277_c;

	private Type863_A field12278_A;

	public const string field12279_l = "resto_";

	public const string field12280_M = "lapakpos_news";

	public const string field12281_m = "lapakpos_news_arrow";

	public const string field12282_N = "lapakpos_news_opened";

	public const string field12283_n = "lapakpos_news";

	public static bool? field12284_a;

	public const string field12285_O = "komputer";

	public const string field12286_o = "pos_low:";

	public const int field12287_A = 1;

	[CompilerGenerated]
	private readonly Type867_b field12288_A;

	[CompilerGenerated]
	private Random field12289_A;

	private readonly List<Type1279_k> field12290_A = new List<Type1279_k>();

	private readonly List<Type1279_k> field12291_a = new List<Type1279_k>();

	private bool[] field12292_A = new bool[6];

	private float field12293_B;

	private float field12294_b;

	private int field12295_a;

	private float field12296_C = 1f;

	private int field12297_B = 1;

	private bool field12298_D;

	[CompilerGenerated]
	private bool field12299_d;

	[CompilerGenerated]
	private bool field12300_E;

	[CompilerGenerated]
	private bool field12301_e = true;

	[CompilerGenerated]
	private bool field12302_F;

	public static bool field12303_f;

	[CompilerGenerated]
	private bool field12304_G;

	public const string field12305_P = "prep_opened";

	public const float field12306_c = 630f;

	private const string field12307_p = "shop_sign";

	[CompilerGenerated]
	private Type863_A field12308_a;

	private Type986_r field12309_A;

	private Type986_r field12310_a;

	private Type986_r field12311_B;

	private Type986_r field12312_b;

	private Type986_r field12313_C;

	private Type986_r field12314_c;

	private Type986_r field12315_D;

	private Type986_r field12316_d;

	private readonly Dictionary<string, int> field12317_A = new Dictionary<string, int>();

	private readonly Dictionary<string, int> field12318_a = new Dictionary<string, int>();

	private readonly List<string> field12319_A = new List<string>();

	public const string field12320_Q = "kasir";

	public static bool field12321_g;

	[CompilerGenerated]
	private bool field12322_H;

	private int field12323_b;

	private int field12324_C;

	private int field12325_c;

	private string[] field12326_a = new string[6];

	private string[] field12327_B = new string[6] { null, null, null, null, "rak2", "rak2" };

	private string[] field12328_b = new string[6];

	private static Dictionary<string, int> field12329_B;

	private readonly List<Type1198_z> field12330_A = new List<Type1198_z>();

	public const string field12331_q = "transaksi";

	public const string field12332_R = "trx_qris";

	public static bool field12333_h;

	private readonly List<(Type1333_E Who, float At)> field12334_A = new List<(Type1333_E, float)>();

	[CompilerGenerated]
	private static bool field12335_I;

	private bool field12336_i;

	private Type1214_e Prop2104_A
	{
		get
		{
			Type867_b state = State;
			Type1214_e obj = state.Absen ?? (state.Absen = new Type1214_e());
			Type1214_e type1214_e2 = obj;
			if (type1214_e2.HiredDay == null)
			{
				Dictionary<string, int> dictionary = (type1214_e2.HiredDay = new Dictionary<string, int>());
			}
			type1214_e2 = obj;
			if (type1214_e2.Leaves == null)
			{
				List<Type1213_E> list = (type1214_e2.Leaves = new List<Type1213_E>());
			}
			type1214_e2 = obj;
			if (type1214_e2.Log == null)
			{
				List<Type1212_d> list3 = (type1214_e2.Log = new List<Type1212_d>());
			}
			return obj;
		}
	}

	public bool HasAbsensi => Method12350_aK("absensi");

	public bool HasStaff
	{
		get
		{
			if (!HasKasir)
			{
				return HiredTechs.Any();
			}
			return true;
		}
	}

	public bool AbsenNotice => Diff.AbsenNotice;

	public Type1213_E LeaveToday
	{
		get
		{
			List<Type1213_E> list = State.Absen?.Leaves;
			if (list == null)
			{
				return null;
			}
			int num = list.Count - 1;
			while (num >= 0 && list[num].AskDay >= State.Day - 1)
			{
				if (list[num].AskDay == State.Day - 1 && list[num].Choice == 0)
				{
					return list[num];
				}
				num--;
			}
			return null;
		}
	}

	public Type1213_E LeaveTomorrow
	{
		get
		{
			List<Type1213_E> list = State.Absen?.Leaves;
			if (list != null && list.Count > 0)
			{
				if (list[list.Count - 1].AskDay == State.Day)
				{
					if (list[list.Count - 1].Choice == 0)
					{
						if (Method11630_b(list[list.Count - 1].Id))
						{
							return list[list.Count - 1];
						}
					}
				}
			}
			return null;
		}
	}

	public string TroubleId
	{
		get
		{
			Type1214_e absen = State.Absen;
			if (absen == null || absen.TroubleDay != State.Day)
			{
				return null;
			}
			return absen.TroubleId;
		}
	}

	public bool TroubleArrived
	{
		get
		{
			Type1214_e absen = State.Absen;
			if (absen != null && absen.Arrived)
			{
				return absen.TroubleDay == State.Day;
			}
			return false;
		}
	}

	public float TroubleUntil
	{
		get
		{
			Type1214_e absen = State.Absen;
			if (absen == null || absen.TroubleDay != State.Day || absen.TroubleAll)
			{
				return 0f;
			}
			return absen.TroubleUntil;
		}
	}

	public bool KasirSlow
	{
		get
		{
			Type1214_e absen = State.Absen;
			if (absen != null)
			{
				return absen.KasirSlowDay == State.Day;
			}
			return false;
		}
	}

	private float KasirDelay => 5f * (KasirSlow ? 2f : 1f);

	public Type1213_E PendingLeave
	{
		get
		{
			List<Type1213_E> list = State.Absen?.Leaves;
			if (list != null && list.Count > 0)
			{
				if (list[list.Count - 1].AskDay == State.Day)
				{
					if (list[list.Count - 1].Choice < 0)
					{
						return list[list.Count - 1];
					}
				}
			}
			return null;
		}
	}

	public long AbsenUnpaid
	{
		get
		{
			Type1213_E leaveToday = LeaveToday;
			if (leaveToday == null || !Method11630_b(leaveToday.Id))
			{
				return 0L;
			}
			return Method12275_ah(leaveToday.Id);
		}
	}

	public IReadOnlyList<Type1212_d> AbsenLog => Prop2104_A.Log;

	public bool KwAvailable
	{
		get
		{
			if (ConflictOn)
			{
				return State.Day >= 2;
			}
			return false;
		}
	}

	public bool ConflictOn => field12245_A ?? (!Type1045_v.Active);

	private Type1269_h Prop2120_C => State.Conflict;

	public string GameOverReason
	{
		[CompilerGenerated]
		get
		{
			return field12246_C;
		}
		[CompilerGenerated]
		private set
		{
			field12246_C = value;
		}
	}

	public DebtOutcome LastDebt
	{
		[CompilerGenerated]
		get
		{
			return field12247_A;
		}
		[CompilerGenerated]
		private set
		{
			field12247_A = value;
		}
	}

	public long LastDebtAmount
	{
		[CompilerGenerated]
		get
		{
			return field12248_A;
		}
		[CompilerGenerated]
		private set
		{
			field12248_A = value;
		}
	}

	public Type1273_J LastRanking
	{
		[CompilerGenerated]
		get
		{
			return field12249_A;
		}
		[CompilerGenerated]
		private set
		{
			field12249_A = value;
		}
	}

	public IReadOnlyList<Type1276_K> PendingCards => field12250_A;

	private static string CoopModel => Type1082_a.Method10209_D("ibu_hijab")?.Model;

	private static string RivalModel => Type1082_a.Method10209_D("bapak_batik")?.Model;

	public bool DebtActive
	{
		get
		{
			if (ConflictOn && Prop2120_C.Started)
			{
				return !Prop2120_C.DebtCleared;
			}
			return false;
		}
	}

	public int DebtDaysLeft => Prop2120_C.DebtDueDay - State.Day;

	public long DebtLeft
	{
		get
		{
			if (!DebtActive)
			{
				return 0L;
			}
			long num = Prop2120_C.DebtDueAmount;
			for (int i = Prop2120_C.DebtStep + 1; i < Type1267_g.field12485_A.Length; i++)
			{
				num += Method12364_H(i);
			}
			return num;
		}
	}

	public long FixedCostToday => RentToday + PowerToday + DailyCosts - AbsenUnpaid + OvertimePay;

	public bool DebtDueToday
	{
		get
		{
			if (DebtActive)
			{
				return DebtDaysLeft <= 0;
			}
			return false;
		}
	}

	public long DebtCashNeeded
	{
		get
		{
			if (!DebtActive)
			{
				return 0L;
			}
			return Prop2120_C.DebtDueAmount + FixedCostToday;
		}
	}

	public long DebtShortToday
	{
		get
		{
			if (!DebtDueToday)
			{
				return 0L;
			}
			return Math.Max(0L, DebtCashNeeded - State.Money);
		}
	}

	public bool DebtUrgent
	{
		get
		{
			if (DebtActive)
			{
				if (!Prop2120_C.DebtOverdue && DebtShortToday <= 0)
				{
					if (DebtDaysLeft <= 1)
					{
						return State.Money < Prop2120_C.DebtDueAmount;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool RivalOpen
	{
		get
		{
			if (ConflictOn && Prop2120_C.Started)
			{
				return State.Day >= Prop2120_C.RivalOpenDay;
			}
			return false;
		}
	}

	public bool RivalPromoActive
	{
		get
		{
			if (RivalOpen && Prop2120_C.RivalPromoFrom > 0 && State.Day >= Prop2120_C.RivalPromoFrom)
			{
				return State.Day <= Prop2120_C.RivalPromoUntil;
			}
			return false;
		}
	}

	public bool MyDiscountActive
	{
		get
		{
			if (ConflictOn)
			{
				return State.Day <= Prop2120_C.MyDiscountUntil;
			}
			return false;
		}
	}

	public bool BannerActive
	{
		get
		{
			if (ConflictOn)
			{
				return State.Day <= Prop2120_C.BannerUntil;
			}
			return false;
		}
	}

	public float RivalStars => Prop2120_C.RivalRep / 20f;

	public float RivalSteal
	{
		get
		{
			if (!RivalOpen)
			{
				return 0f;
			}
			float num = Mathf.Clamp(0.2f + (Prop2120_C.RivalRep - State.Reputation) * 0.006f, 0.06f, 0.42f);
			if (RivalPromoActive && !MyDiscountActive && !BannerActive)
			{
				num += 0.12f;
			}
			return num;
		}
	}

	private float QuoteMul
	{
		get
		{
			if (!MyDiscountActive)
			{
				return 1f;
			}
			return 0.8f;
		}
	}

	public string TodayEvent
	{
		get
		{
			if (!ConflictOn || !Prop2120_C.Started || Prop2120_C.EventDay != State.Day)
			{
				return "";
			}
			return Prop2120_C.EventId ?? "";
		}
	}

	public bool PartPriceUp
	{
		get
		{
			if (ConflictOn && Prop2120_C.PartPriceUpFrom > 0 && State.Day >= Prop2120_C.PartPriceUpFrom)
			{
				return State.Day <= Prop2120_C.PartPriceUpUntil;
			}
			return false;
		}
	}

	public bool OutageNow
	{
		get
		{
			if (TodayEvent == "mati_lampu" && !Prop2120_C.Genset && State.Minute >= Prop2120_C.OutageFrom)
			{
				return State.Minute < Prop2120_C.OutageUntil;
			}
			return false;
		}
	}

	public bool Raining => TodayEvent == "hujan";

	public bool GensetRented
	{
		get
		{
			if (TodayEvent == "mati_lampu")
			{
				return Prop2120_C.Genset;
			}
			return false;
		}
	}

	public bool GensetRunning
	{
		get
		{
			if (GensetRented && State.Minute >= Prop2120_C.OutageFrom)
			{
				return State.Minute < Prop2120_C.OutageUntil;
			}
			return false;
		}
	}

	public bool SignDamaged
	{
		get
		{
			if (TodayEvent == "preman")
			{
				return Prop2120_C.Damage;
			}
			return false;
		}
	}

	public bool BusyStreet
	{
		get
		{
			string todayEvent = TodayEvent;
			if (todayEvent == "gajian" || todayEvent == "viral")
			{
				return true;
			}
			return false;
		}
	}

	public float ConflictCustomerMul
	{
		get
		{
			if (!ConflictOn || !Prop2120_C.Started)
			{
				return 1f;
			}
			float num = 1f - RivalSteal;
			switch (TodayEvent)
			{
			case "hujan":
				num *= (Prop2120_C.Shuttle ? 0.95f : 0.6f);
				break;
			case "gajian":
				num *= 1.35f;
				break;
			case "viral":
				num *= 1.25f;
				break;
			case "preman":
				if (Prop2120_C.Damage)
				{
					num *= 0.8f;
				}
				break;
			}
			return Mathf.Max(0.2f, num);
		}
	}

	private float ConflictPatienceDrain
	{
		get
		{
			if (!OutageNow)
			{
				return 1f;
			}
			return 1.3f;
		}
	}

	private float ConflictPartMul
	{
		get
		{
			if (ConflictOn)
			{
				return (PartPriceUp ? 1.4f : 1f) * (Prop2120_C.DebtCleared ? 0.9f : 1f);
			}
			return 1f;
		}
	}

	private long AsistenExtraSalary
	{
		get
		{
			if (!ConflictOn || !HasAsisten)
			{
				return 0L;
			}
			return (long)Prop2120_C.AsistenRaises * 20000L;
		}
	}

	private float AsistenTimeMul
	{
		get
		{
			if (!ConflictOn || State.Day > Prop2120_C.AsistenSulkUntil)
			{
				return 1f;
			}
			return 1.5f;
		}
	}

	private float AsistenQualityAdd
	{
		get
		{
			if (!ConflictOn)
			{
				return 0f;
			}
			return (float)Math.Min(2, Prop2120_C.AsistenRaises) * 0.03f;
		}
	}

	public bool KasirRulesNew
	{
		get
		{
			if (KasirHired && !Prop2158_K.Home)
			{
				return !State.Method6804_B("kasir_rules_seen");
			}
			return false;
		}
	}

	public Type1292_O Prop2158_K
	{
		get
		{
			Type867_b state = State;
			Type1292_O type1292_O = state.Kasir ?? (state.Kasir = new Type1292_O());
			Type1292_O type1292_O3 = type1292_O;
			if (type1292_O3.Returns == null)
			{
				List<Type1291_n> list = (type1292_O3.Returns = new List<Type1291_n>());
			}
			if (!type1292_O.Init)
			{
				type1292_O.Init = true;
				type1292_O.Accept = 0;
				type1292_O.Haggle = 0;
				type1292_O.Claim = ((!Diff.KasirTeliti) ? 1 : 2);
				type1292_O.Full = (Diff.KasirSmart ? 2 : 0);
				if (Diff.KasirTeliti)
				{
					type1292_O.Teliti = true;
				}
			}
			return type1292_O;
		}
	}

	private Type1293_o KD
	{
		get
		{
			Type866_B today = State.Today;
			return today.Kasir ?? (today.Kasir = new Type1293_o());
		}
	}

	public bool KasirHired => State.Method6803_a("staff_kasir");

	public bool KasirHome
	{
		get
		{
			if (KasirHired)
			{
				Type1292_O kasir = State.Kasir;
				if (kasir != null && kasir.Home)
				{
					return State.Day >= kasir.HomeFrom;
				}
			}
			return false;
		}
	}

	public bool KasirPaidToday
	{
		get
		{
			if (KasirHome)
			{
				return State.Kasir.PaidDay == State.Day;
			}
			return false;
		}
	}

	public bool KasirComingBack
	{
		get
		{
			if (KasirHome)
			{
				return State.Kasir.BackDay > State.Day;
			}
			return false;
		}
	}

	public bool KasirOnCourse
	{
		get
		{
			if (HasKasir)
			{
				Type1292_O kasir = State.Kasir;
				if (kasir != null && kasir.Course != null)
				{
					return State.Day >= kasir.CourseDay;
				}
			}
			return false;
		}
	}

	public bool KasirCourseBooked
	{
		get
		{
			if (HasKasir)
			{
				return State.Kasir?.Course != null;
			}
			return false;
		}
	}

	public KasirAccept KasirAcceptRule => (KasirAccept)Math.Clamp(Prop2158_K.Accept, 0, 2);

	public KasirHaggle KasirHaggleRule => (KasirHaggle)Math.Clamp(Prop2158_K.Haggle, 0, 2);

	public KasirClaimRule KasirClaimOrder
	{
		get
		{
			KasirClaimRule kasirClaimRule = (KasirClaimRule)Math.Clamp(Prop2158_K.Claim, 0, 2);
			if (kasirClaimRule != KasirClaimRule.Periksa || Prop2158_K.Teliti)
			{
				return kasirClaimRule;
			}
			return KasirClaimRule.Tanya;
		}
	}

	public KasirFull KasirFullRule => (KasirFull)Math.Clamp(Prop2158_K.Full, 0, 2);

	public int KasirReserve => Math.Clamp(Prop2158_K.Reserve, 0, Math.Min(2, Math.Max(0, QueueCapacity - 1)));

	private bool KasirRackFull => ActiveJobCount >= QueueCapacity - KasirReserve;

	public int KasirReturnsDue => (State.Kasir?.Returns?.Count).GetValueOrDefault();

	public bool KasirHomeUnlocked
	{
		get
		{
			if (KasirHired)
			{
				if (Prop2158_K.Fails < 3 && Prop2158_K.HomeCount <= 0)
				{
					return Prop2158_K.Home;
				}
				return true;
			}
			return false;
		}
	}

	public bool KasirHomeNew
	{
		get
		{
			if (KasirHomeUnlocked && !Prop2158_K.Home && Prop2158_K.HomeCount == 0)
			{
				return !Prop2158_K.HomeSeen;
			}
			return false;
		}
	}

	private long KasirWage => Type1082_a.Method10208_c("staff_kasir")?.DailyCost ?? 0;

	public bool KasirReportMoney => Diff.KasirReportMoney;

	private bool KasirChildDay
	{
		get
		{
			if (!KasirHome || KasirComingBack)
			{
				return false;
			}
			Type1292_O k = Prop2158_K;
			if (State.Day - k.HomeFrom < 2)
			{
				return false;
			}
			if (k.ChildDay > k.HomeFrom && k.ChildDay != State.Day)
			{
				return State.Day - k.ChildDay >= 3;
			}
			return true;
		}
	}

	public bool KasirChildDue
	{
		get
		{
			if (KasirChildDay)
			{
				return Prop2158_K.ChildDay != State.Day;
			}
			return false;
		}
	}

	private float KasirChildMinute => 780f + (float)(Math.Abs(State.Seed * 31 + State.Day * 37) % 90);

	public string KasirChildStatus => $"day {State.Day} {Type1077_y.Method10143_A(State.Minute)}: her day {KasirChildDay} (home {KasirHome}, since {Prop2158_K.HomeFrom}, coming back {KasirComingBack}), came today {Prop2158_K.ChildDay == State.Day}, shop open {ShopOpen}, due at {Type1077_y.Method10143_A(KasirChildMinute)}, line {field12291_a.Count}/{3}, inside {field12290_A.Count}";

	public bool CanAnswerChildYes
	{
		get
		{
			if (KasirHome)
			{
				return !KasirComingBack;
			}
			return false;
		}
	}

	public Type1296_Q LetterS
	{
		get
		{
			Type867_b state = State;
			return state.Letter ?? (state.Letter = new Type1296_Q());
		}
	}

	public bool LetterActive => !string.IsNullOrEmpty(LetterS.Number);

	public int LetterTriesLeft => Math.Max(0, 3 - LetterS.Tries);

	public bool LetterCourierOnWay => field12290_A.Any((Type1279_k P_0) => P_0.Purpose == VisitPurpose.Letter && P_0.Phase == VisitPhase.ToQueue);

	public bool HasPlaque => LetterS.Owned.Contains("plakat");

	public bool HasSobatPlaque => LetterS.Owned.Contains("plakat_sobat");

	public bool LetterRevealPending
	{
		[CompilerGenerated]
		get
		{
			return field12256_A;
		}
		[CompilerGenerated]
		set
		{
			field12256_A = value;
		}
	}

	public static bool LetterVisitsInScenarios
	{
		[CompilerGenerated]
		get
		{
			return field12257_a;
		}
		[CompilerGenerated]
		set
		{
			field12257_a = value;
		}
	}

	public static bool KlubInScenarios
	{
		[CompilerGenerated]
		get
		{
			return field12258_B;
		}
		[CompilerGenerated]
		set
		{
			field12258_B = value;
		}
	}

	private Type1301_r Kb => Lf?.Klub;

	public bool KlubMember
	{
		get
		{
			if (HasProjectDesk)
			{
				return State.Method6803_a("k_klub");
			}
			return false;
		}
	}

	private bool VisitToday
	{
		get
		{
			if (Kb != null && KlubMember && Kb.VisitDay == State.Day && !Kb.Over && Type1116_l.Method10809_A(Kb.Who) != null)
			{
				return Kb.Want != null;
			}
			return false;
		}
	}

	private bool VisitHours
	{
		get
		{
			if (DayActive && State.Minute < 1020f)
			{
				return !NightActive;
			}
			return false;
		}
	}

	public bool CollectorAsks
	{
		get
		{
			if (VisitToday && VisitHours)
			{
				return Kb.Answer == 0;
			}
			return false;
		}
	}

	public bool CollectorHere
	{
		get
		{
			if (VisitToday && VisitHours)
			{
				return Kb.Answer == 1;
			}
			return false;
		}
	}

	public Type1113_K Collector
	{
		get
		{
			if (Kb == null || Kb.VisitDay != State.Day)
			{
				return null;
			}
			return Type1116_l.Method10809_A(Kb.Who);
		}
	}

	public Type1114_k CollectorWant
	{
		get
		{
			if (Kb == null || Kb.VisitDay != State.Day)
			{
				return null;
			}
			return Kb.Want;
		}
	}

	public bool CollectorForOrder
	{
		get
		{
			if (Kb != null && Kb.VisitDay == State.Day)
			{
				return Kb.ForOrder;
			}
			return false;
		}
	}

	public int KlubNextDay => Kb?.NextDay ?? 0;

	public IReadOnlyList<Type1300_R> CollectorOrders
	{
		get
		{
			IReadOnlyList<Type1300_R> readOnlyList = Kb?.Orders;
			return readOnlyList ?? Array.Empty<Type1300_R>();
		}
	}

	public Type1303_S LastDeal
	{
		[CompilerGenerated]
		get
		{
			return field12262_A;
		}
		[CompilerGenerated]
		private set
		{
			field12262_A = value;
		}
	}

	public bool KlubMarks => Diff.KlubMarks;

	public bool KlubWords => Diff.KlubWords;

	public int KlubOrderDays => Math.Max(1, Diff.KlubOrderDays);

	public long ProjectLoakPrice
	{
		get
		{
			Type1308_t project = Project;
			if (project == null || !project.Done)
			{
				return 0L;
			}
			if (!project.Full)
			{
				return Method11855_A(ProjectValue);
			}
			return ProjectValue;
		}
	}

	public Type1115_L FitOfProject
	{
		get
		{
			Type1308_t project = Project;
			if (project == null || !project.Done)
			{
				return new Type1115_L
				{
					field11598_B = true
				};
			}
			return Method11870_A(CollectorWant, project.Item.DefId, project.Item.Cond, project.Fungsi, project.Asli);
		}
	}

	public double CollectorMul
	{
		get
		{
			if (Collector != null)
			{
				return Math.Min(1.25, 1.0 + 0.03 * (double)Method11849_l(Kb.Who) + (Kb.ForOrder ? 0.1 : 0.0));
			}
			return 1.0;
		}
	}

	public bool CanTakeOrder
	{
		get
		{
			if (CollectorHere && !Kb.ForOrder)
			{
				return Method11848_L(Kb.Who) == null;
			}
			return false;
		}
	}

	public IReadOnlyList<Type1120_M> Book
	{
		get
		{
			IReadOnlyList<Type1120_M> readOnlyList = Lf?.Book;
			return readOnlyList ?? Array.Empty<Type1120_M>();
		}
	}

	public int BookGold => Book.Count((Type1120_M P_0) => P_0.Medal >= 3);

	public bool BookOpen => KlubMember;

	public bool HasBoard
	{
		get
		{
			if (LoftReady)
			{
				return State.Method6803_a("k_papankoleksi");
			}
			return false;
		}
	}

	public int GoldFungsi => Diff.KoleksiGold;

	public int BookHints => Diff.KoleksiHints;

	public (string Key, int Medal, bool NewLine, bool Better) LastBook
	{
		[CompilerGenerated]
		get
		{
			return field12263_A;
		}
		[CompilerGenerated]
		private set
		{
			field12263_A = value;
		}
	}

	public static bool LoakInScenarios
	{
		[CompilerGenerated]
		get
		{
			return field12264_b;
		}
		[CompilerGenerated]
		set
		{
			field12264_b = value;
		}
	}

	private Type1311_V Lk => Lf?.Loak;

	public bool LoakHere
	{
		get
		{
			if (DayActive && Lk != null && Lk.OfferDay == State.Day && State.Minute < 1020f)
			{
				return !NightActive;
			}
			return false;
		}
	}

	public IReadOnlyList<Type1307_T> LoakOffer
	{
		get
		{
			if (!LoakHere)
			{
				return Array.Empty<Type1307_T>();
			}
			return Lk.Offer;
		}
	}

	public IReadOnlyList<string> LoakParts
	{
		get
		{
			if (!LoakHere)
			{
				return Array.Empty<string>();
			}
			return Lk.Parts;
		}
	}

	public int LoakNextDay => Lk?.NextDay ?? 0;

	private Type1304_s Lf => State.Loft;

	public bool LoftBought
	{
		get
		{
			Type1304_s lf = Lf;
			if (lf != null && lf.ReadyDay > 0)
			{
				return State.Method6803_a("lantai2");
			}
			return false;
		}
	}

	public bool LoftReady
	{
		get
		{
			if (LoftBought)
			{
				return State.Day >= Lf.ReadyDay;
			}
			return false;
		}
	}

	public bool LoftBuilding
	{
		get
		{
			if (LoftBought)
			{
				return !LoftReady;
			}
			return false;
		}
	}

	public int LoftDaysLeft
	{
		get
		{
			if (!LoftBought)
			{
				return 0;
			}
			return Math.Max(0, Lf.ReadyDay - State.Day);
		}
	}

	public bool LoftNewsPending
	{
		get
		{
			if (LoftReady)
			{
				return !Lf.Announced;
			}
			return false;
		}
	}

	public bool LoftUnvisited
	{
		get
		{
			if (LoftReady)
			{
				return !Lf.Visited;
			}
			return false;
		}
	}

	public string LoftBedProp
	{
		get
		{
			if (LoftReady)
			{
				if (!State.Method6803_a("k_springbed"))
				{
					if (!State.Method6803_a("k_kasur"))
					{
						return "k_tikar";
					}
					return "k_kasur";
				}
				return "k_springbed";
			}
			return null;
		}
	}

	public float LoftTiredMul
	{
		get
		{
			if (LoftReady)
			{
				return (from P_0 in Owned.Where(Method11928_A)
					select P_0.TiredMul).DefaultIfEmpty(1f).Min();
			}
			return 1f;
		}
	}

	private float LoftPatienceMul
	{
		get
		{
			if (!LoftBuilding)
			{
				return 1f;
			}
			return Diff.LoftNoise;
		}
	}

	public bool LoftArrowPending
	{
		get
		{
			if (State.Method6804_B("loft_news") && !State.Method6804_B("loft_news_seen") && !LoftBought)
			{
				return State.Level >= (Type1082_a.Method10208_c("lantai2")?.UnlockLevel ?? 99);
			}
			return false;
		}
	}

	public bool HasProjectDesk
	{
		get
		{
			if (LoftReady)
			{
				return State.Method6803_a("k_mejaproyek");
			}
			return false;
		}
	}

	public IReadOnlyList<Type1307_T> Junk
	{
		get
		{
			IReadOnlyList<Type1307_T> readOnlyList = Lf?.Junk;
			return readOnlyList ?? Array.Empty<Type1307_T>();
		}
	}

	public Type1308_t Project => Lf?.Project;

	public IReadOnlyList<Type1309_U> Shelf
	{
		get
		{
			IReadOnlyList<Type1309_U> readOnlyList = Lf?.Shelf;
			return readOnlyList ?? Array.Empty<Type1309_U>();
		}
	}

	public bool JunkFull => Junk.Count >= 2;

	public int Racks
	{
		get
		{
			if (!LoftReady)
			{
				return 0;
			}
			return Type1161_t.field11845_A.Count(State.Method6803_a);
		}
	}

	public int DisplayCap => Racks * 3;

	public bool DisplayFull => Shelf.Count >= DisplayCap;

	public int OldPartCap
	{
		get
		{
			if (!State.Method6803_a("k_lemaripart"))
			{
				return 4;
			}
			return 12;
		}
	}

	public int OldPartCount => Lf?.OldParts.Values.Sum() ?? 0;

	public bool OldPartsFull => OldPartCount + (Lf?.Orders.Count ?? 0) >= OldPartCap;

	public float RestoLeniencyAdd
	{
		get
		{
			if (!State.Method6803_a("k_lampuproyek"))
			{
				return 0f;
			}
			return 0.12f;
		}
	}

	public bool OldPartsByCourier => Diff.RestoOrders;

	public bool RestoNamesFaults => Diff.RestoNames;

	public int OldPartDays => Diff.RestoOrderDays;

	public Type1087_B[] ProjectSteps
	{
		get
		{
			if (Project != null)
			{
				return Type1082_a.Method10217_A(Project.Item.Layers);
			}
			return Array.Empty<Type1087_B>();
		}
	}

	public int ProjectLayer
	{
		get
		{
			if (Project == null)
			{
				return -1;
			}
			if (Project.Tear != null)
			{
				return Type1191_Z.Method11431_C(Project);
			}
			Type1087_B[] projectSteps = ProjectSteps;
			for (int i = Project.StepIndex; i < projectSteps.Length; i++)
			{
				int num = Type1082_a.Method10218_A(Project.Item.Layers, i);
				if (num >= 0)
				{
					return num;
				}
			}
			return -1;
		}
	}

	public string ProjectSymptom
	{
		get
		{
			if (Project == null)
			{
				return "";
			}
			int projectLayer = ProjectLayer;
			Type1160_T type1160_T = Type1161_t.Method11169_A(Project.Item.DefId);
			if (projectLayer < 0)
			{
				return Type870_c.Method6855_b("Menyala dan bekerja normal.");
			}
			return Type870_c.Method6855_b(ProjectTorn ? Type1191_Z.Method11433_b(Project, Project.Item.Layers[projectLayer]) : Type1161_t.Method11173_A(type1160_T, Type1161_t.Method11170_a(Project.Item.Layers[projectLayer])));
		}
	}

	public string ProjectPartKind
	{
		get
		{
			int projectLayer = ProjectLayer;
			if (projectLayer < 0 || Project.Parts.ElementAtOrDefault(projectLayer) != 0)
			{
				return null;
			}
			return Type1161_t.Method11170_a(Project.Item.Layers[projectLayer])?.Kind;
		}
	}

	public long ProjectValue
	{
		get
		{
			Type1308_t project = Project;
			if (project == null || !project.Done)
			{
				return 0L;
			}
			return Method11960_A(project.Item.DefId, project.Item.Cond, project.Fungsi, project.Asli);
		}
	}

	public bool RestoArrowPending
	{
		get
		{
			if (State.Method6804_B("resto_news") && !State.Method6804_B("resto_news_seen") && LoftReady)
			{
				return !State.Method6803_a("k_mejaproyek");
			}
			return false;
		}
	}

	public bool NightActive
	{
		get
		{
			if (DayActive && Lf != null)
			{
				return Lf.NightDay == State.Day;
			}
			return false;
		}
	}

	public bool NightWork
	{
		get
		{
			if (HasProjectDesk)
			{
				Type1308_t project = Project;
				if (project == null || project.Done)
				{
					return Junk.Count > 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShouldOfferNight
	{
		get
		{
			if ((!Type1045_v.Active || field12276_C) && DayActive && !NightActive && !Ot.Active && !InBench && NightWork && State.Minute >= 1020f)
			{
				return State.Minute < 1290f;
			}
			return false;
		}
	}

	public bool ProjectOpen
	{
		[CompilerGenerated]
		get
		{
			return field12277_c;
		}
		[CompilerGenerated]
		private set
		{
			field12277_c = value;
		}
	}

	public int TearHints => Diff.TearHints;

	public bool TearForgives => TearHints >= 2;

	public bool ProjectTorn => Type1191_Z.Method11425_a(Project);

	private Type1190_y Tr => Project?.Tear;

	private Type1186_Y TrDef => Type1191_Z.Method11424_A(Project);

	public bool TearCharged
	{
		get
		{
			Type1190_y tr = Tr;
			if (tr != null && tr.Charged)
			{
				return TrDef?.Discharge != null;
			}
			return false;
		}
	}

	public Type1320_x PcS
	{
		get
		{
			Type867_b state = State;
			return state.Pc ?? (state.Pc = new Type1320_x());
		}
	}

	public bool PcShopVisible
	{
		get
		{
			if (State.Rintisan)
			{
				return State.Level >= (Type1082_a.Method10204_a("pc")?.UnlockLevel ?? 99);
			}
			return false;
		}
	}

	public bool PcBlocksRefused
	{
		get
		{
			if (Diff.PcBlockMode >= 2)
			{
				return Method12176_aD("rakit") >= 2;
			}
			return true;
		}
	}

	public bool PcBlocksGreyed => Diff.PcBlockMode == 0;

	public bool PcWarnsShown => Diff.PcWarnShown;

	public IEnumerable<Type863_A> PcJobs => State.Tickets.Where((Type863_A P_0) => P_0.Pc != null && P_0.IsActive);

	public bool NewsOn => field12284_a ?? (!Type1045_v.Active);

	public bool NewsArrowPending
	{
		get
		{
			if (State.Method6804_B("lapakpos_news_arrow"))
			{
				return !State.Method6804_B("lapakpos_news_opened");
			}
			return false;
		}
	}

	private Dictionary<string, int> PosMin
	{
		get
		{
			Type867_b state = State;
			Type1324_z type1324_z = state.Pos ?? (state.Pos = new Type1324_z());
			return type1324_z.MinStock ?? (type1324_z.MinStock = new Dictionary<string, int>());
		}
	}

	public bool HasSmartStock => Method12350_aK("komputer");

	public bool PosBulkOrder => Diff.PosBulkOrder;

	public bool PosHudAlert => Diff.PosHudAlert;

	public bool PosPrefill => Diff.PosPrefill;

	public bool PosAnyMin
	{
		get
		{
			if (HasSmartStock)
			{
				return Type1082_a.field11241_A.Any((Type1091_D P_0) => Method12105_Y(P_0.Id) > 0 && Method12378_aN(P_0.Id));
			}
			return false;
		}
	}

	public int ReturPerDay => Math.Max(0, Diff.ReturPerDay);

	public int ReturLeftToday
	{
		get
		{
			if (ReturPerDay <= 0)
			{
				return int.MaxValue;
			}
			int num = ((State.Pos != null && State.Pos.ReturDay == State.Day) ? State.Pos.ReturCount : 0);
			return Math.Max(0, ReturPerDay - num);
		}
	}

	public Type867_b State
	{
		[CompilerGenerated]
		get
		{
			return field12288_A;
		}
	}

	public Random Rng
	{
		[CompilerGenerated]
		get
		{
			return field12289_A;
		}
		[CompilerGenerated]
		private set
		{
			field12289_A = value;
		}
	}

	public IReadOnlyList<Type1279_k> Visits => field12290_A;

	public IReadOnlyList<Type1279_k> Queue => field12291_a;

	public float Speed
	{
		get
		{
			return field12296_C;
		}
		set
		{
			field12296_C = Mathf.Clamp(value, 0f, 4f);
			Type814_X.Method6290_a(field12296_C);
		}
	}

	public bool InBench
	{
		[CompilerGenerated]
		get
		{
			return field12299_d;
		}
		[CompilerGenerated]
		set
		{
			field12299_d = value;
		}
	}

	public bool DayActive
	{
		[CompilerGenerated]
		get
		{
			return field12300_E;
		}
		[CompilerGenerated]
		private set
		{
			field12300_E = value;
		}
	}

	public bool ShopOpen
	{
		[CompilerGenerated]
		get
		{
			return field12301_e;
		}
		[CompilerGenerated]
		private set
		{
			field12301_e = value;
		}
	}

	public bool ActorsAttached
	{
		[CompilerGenerated]
		get
		{
			return field12302_F;
		}
		[CompilerGenerated]
		set
		{
			field12302_F = value;
		}
	}

	public static bool MorningPrepEnabled
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field12303_f;
			}
			return true;
		}
	}

	public bool Preparing
	{
		[CompilerGenerated]
		get
		{
			return field12304_G;
		}
		[CompilerGenerated]
		private set
		{
			field12304_G = value;
		}
	}

	public bool IsPaused
	{
		get
		{
			if (field12295_a <= 0)
			{
				if (!InBench)
				{
					if (!(field12296_C <= 0f))
					{
						return Preparing;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public bool TourHold
	{
		get
		{
			if (State.Method6804_B("pemula_tour"))
			{
				return !State.Method6804_B("pemula_tour_done");
			}
			return false;
		}
	}

	public float MinutesPerSecond
	{
		get
		{
			if (!DayActive || field12295_a > 0)
			{
				return 0f;
			}
			if (Preparing && !InBench)
			{
				return 0f;
			}
			return (InBench ? (0.35f * (ProjectOpen ? 1f : BenchClockMul)) : field12296_C) / 0.85f;
		}
	}

	public bool ShouldEndDay
	{
		get
		{
			if (!DayActive || InBench)
			{
				return false;
			}
			if (State.Minute >= DayEndMinute)
			{
				return true;
			}
			if (NightActive)
			{
				return false;
			}
			if (OvertimeActive)
			{
				if (field12290_A.Count == 0)
				{
					return OpenJobs == 0;
				}
				return false;
			}
			if (State.Minute >= 1020f)
			{
				return field12290_A.Count == 0;
			}
			return false;
		}
	}

	public bool CanEndDayEarly
	{
		get
		{
			if (DayActive && !InBench && State.Minute >= 900f)
			{
				return field12290_A.Count == 0;
			}
			return false;
		}
	}

	private IEnumerable<Type1095_e> Owned => from P_0 in State.Upgrades.Select(Type1082_a.Method10208_c)
		where P_0 != null
		select P_0;

	public float PatienceMul => Owned.Aggregate(1f, (float P_0, Type1095_e P_1) => P_0 * P_1.PatienceMul) * Diff.PatienceMul * LoftPatienceMul;

	public float CustomerMul => Owned.Aggregate(1f, (float P_0, Type1095_e P_1) => P_0 * P_1.CustomerMul);

	public float RepGainMul => Owned.Aggregate(1f, (float P_0, Type1095_e P_1) => P_0 * P_1.RepGainMul);

	public bool HasKasir
	{
		get
		{
			if (KasirHired)
			{
				return !KasirHome;
			}
			return false;
		}
	}

	public bool HasAsisten => State.Method6803_a("staff_asisten");

	public Type1279_k CounterVisit
	{
		get
		{
			bool flag = field12291_a.Count > 0;
			if (flag)
			{
				VisitPhase phase = field12291_a[0].Phase;
				bool flag2 = (uint)(phase - 2) <= 1u;
				flag = flag2;
			}
			if (!flag)
			{
				return null;
			}
			return field12291_a[0];
		}
	}

	public int ActiveJobCount => State.Tickets.Count(delegate(Type863_A P_0)
	{
		TicketState state = P_0.State;
		return (uint)(state - 1) <= 1u && Method12058_G(P_0);
	});

	public IEnumerable<Type863_A> QueuedTickets => from P_0 in State.Tickets.Where(delegate(Type863_A P_0)
		{
			TicketState state = P_0.State;
			return (uint)(state - 1) <= 1u;
		})
		orderby (!P_0.Rush) ? (P_0.WaitInShop ? 1 : 2) : 0, P_0.DueDay, P_0.DueMinute
		select P_0;

	public IEnumerable<Type863_A> DoneTickets => State.Tickets.Where(delegate(Type863_A P_0)
	{
		TicketState state = P_0.State;
		return (uint)(state - 3) <= 1u;
	});

	public Type863_A PlayerTicket
	{
		[CompilerGenerated]
		get
		{
			return field12308_a;
		}
		[CompilerGenerated]
		private set
		{
			field12308_a = value;
		}
	}

	private static bool GuardLenient => false;

	public static bool OvertimePromptEnabled
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field12321_g;
			}
			return true;
		}
	}

	private Type1329_C Ot
	{
		get
		{
			Type867_b state = State;
			return state.Lembur ?? (state.Lembur = new Type1329_C());
		}
	}

	public bool OvertimeActive
	{
		get
		{
			if (DayActive)
			{
				return Ot.Active;
			}
			return false;
		}
	}

	public float DayEndMinute
	{
		get
		{
			if (!Ot.Active)
			{
				if (!NightActive)
				{
					return 1080f;
				}
				return 1320f;
			}
			return 1260f;
		}
	}

	public bool KasirOnDuty
	{
		get
		{
			if (HasKasir && !NightActive && !Method11636_d("kasir") && !KasirOnCourse)
			{
				if (Ot.Active)
				{
					return Ot.Stay.Contains("kasir");
				}
				return true;
			}
			return false;
		}
	}

	public bool OvertimeEstimates => Diff.OtEstimate;

	public int OpenJobs => State.Tickets.Count(Method12271_s);

	public long OpenJobsValue => State.Tickets.Where(Method12271_s).Sum((Type863_A P_0) => P_0.Price);

	public bool ShouldOfferOvertime
	{
		get
		{
			if (OvertimePromptEnabled && DayActive && !Ot.Active && !InBench && State.Minute >= 1020f && State.Minute < 1230f)
			{
				return OpenJobs > 0;
			}
			return false;
		}
	}

	public int OvertimeHoursLeft => Math.Max(1, Mathf.CeilToInt((1260f - Mathf.Max(State.Minute, 1020f)) / 60f));

	public int OvertimeHours
	{
		get
		{
			if (!Ot.Active)
			{
				return 0;
			}
			return Math.Max(1, Mathf.CeilToInt((Mathf.Min(State.Minute, 1260f) - Ot.Start) / 60f));
		}
	}

	public long OvertimePay
	{
		get
		{
			if (!Ot.Active)
			{
				return 0L;
			}
			return ((IEnumerable<string>)Ot.Stay).Sum((Func<string, long>)Method12276_aI) * OvertimeHours;
		}
	}

	public float TiredPct
	{
		get
		{
			if (Ot.LastDay.GetValueOrDefault("boss") != State.Day - 1)
			{
				return 0f;
			}
			return (float)Math.Min(4, Ot.BossHours) * Diff.OtTired * LoftTiredMul;
		}
	}

	public bool TiredAllDay
	{
		get
		{
			if (TiredPct > 0f)
			{
				return Ot.Streak.GetValueOrDefault("boss") >= 2;
			}
			return false;
		}
	}

	public bool TiredNow
	{
		get
		{
			if (DayActive && TiredPct > 0f)
			{
				if (!TiredAllDay)
				{
					return State.Minute < 720f;
				}
				return true;
			}
			return false;
		}
	}

	public float BenchClockMul
	{
		get
		{
			if (!TiredNow)
			{
				return 1f;
			}
			return 1f + TiredPct;
		}
	}

	public string TiredShort
	{
		get
		{
			if (!TiredAllDay)
			{
				return Type870_c.Method6859_A("CAPEK +{0}% s/d {1}", Mathf.RoundToInt(TiredPct * 100f), Type1077_y.Method10143_A(720f));
			}
			return Type870_c.Method6859_A("CAPEK +{0}% seharian", Mathf.RoundToInt(TiredPct * 100f));
		}
	}

	public string TiredText
	{
		get
		{
			if (!TiredAllDay)
			{
				return Type870_c.Method6859_A("Capek: servis {0}% lebih lama sampai {1}", Mathf.RoundToInt(TiredPct * 100f), Type1077_y.Method10143_A(720f));
			}
			return Type870_c.Method6859_A("Capek: servis {0}% lebih lama seharian", Mathf.RoundToInt(TiredPct * 100f));
		}
	}

	private Type989_s Ledger
	{
		get
		{
			Type867_b state = State;
			return state.Rank ?? (state.Rank = Type989_s.Method7822_B(State));
		}
	}

	public bool IsGameOver
	{
		[CompilerGenerated]
		get
		{
			return field12322_H;
		}
		[CompilerGenerated]
		private set
		{
			field12322_H = value;
		}
	}

	public float SponsorShare => Diff.Id switch
	{
		Difficulty.Mudah => 0.2f, 
		Difficulty.Wni => 0.15f, 
		_ => 0.17f, 
	};

	public long SponsorFloor
	{
		get
		{
			if (!InKios)
			{
				return 60000L;
			}
			return 35000L;
		}
	}

	public long SponsorCap
	{
		get
		{
			if (!InKios)
			{
				return 200000L;
			}
			return 100000L;
		}
	}

	public bool SponsorTaken
	{
		get
		{
			Type866_B today = State.Today;
			if (today != null && today.Day == State.Day)
			{
				if (today.Sponsor == 0L)
				{
					return field12324_C == State.Day;
				}
				return true;
			}
			return false;
		}
	}

	private bool SponsorOpen
	{
		get
		{
			if (!DayActive && !IsGameOver && field12323_b > 0 && field12323_b == State.Day)
			{
				Type866_B today = State.Today;
				if (today != null && today.Day == State.Day)
				{
					return !SponsorTaken;
				}
			}
			return false;
		}
	}

	public bool CanOfferSponsor
	{
		get
		{
			if (SponsorOpen && !Type1072_X.AutoSponsor && Type767_S.Available)
			{
				return Method12309_d(State.Today) > 0;
			}
			return false;
		}
	}

	public long StaffWages => HiredTechs.Sum((Func<Type1198_z, long>)Method12326_D);

	public long DailyCosts => Owned.Where((Type1095_e P_0) => Type1202_b.Method11532_a(P_0.Id) == null).Sum((Type1095_e P_0) => P_0.DailyCost) + StaffWages - ((KasirHome && !KasirPaidToday) ? KasirWage : 0);

	private Type1198_z AskingTech
	{
		get
		{
			Type1198_z[] field12087_A = Type1202_b.field12087_A;
			foreach (Type1198_z type1198_z in field12087_A)
			{
				if (Method12338_G(type1198_z) && Method12333_A(type1198_z, out var _))
				{
					Type1201_B type1201_B = Method12319_b(type1198_z);
					if (type1201_B.ReadyDay > 0 && State.Day - type1201_B.ReadyDay >= 3 && State.Day >= type1201_B.AskDay)
					{
						return type1198_z;
					}
				}
			}
			return null;
		}
	}

	public Type1099_G Diff => Type1100_g.Method10659_A(State);

	public bool InKios => State.Stage == 0;

	public bool LandBought
	{
		get
		{
			if (State.Stage == 0)
			{
				return State.Method6803_a("lahan");
			}
			return true;
		}
	}

	public int QueueCapacity => Method12353_A(field12327_B);

	public int DoneCapacity => Method12353_A(field12328_b);

	public int SeatCapacity => Method12353_A(field12326_a);

	public long RentToday => Method12361_A(InKios ? 35000 : 60000, Diff.CostMul, 5000L);

	public long PowerToday => Method12361_A(15000L, Diff.CostMul, 1000L);

	public bool BuyHints => Diff.BuyHints;

	public bool LateKeyCounts => Diff.LateKeyCounts;

	public bool QuizCheatSheet => Diff.QuizCheatSheet;

	public IEnumerable<Type1198_z> HiredTechs => Type1202_b.field12087_A.Where(Method12380_I);

	public bool AnyTech => Type1202_b.field12087_A.Any(Method12380_I);

	public float TechStartMinute
	{
		get
		{
			if (!OutageNow)
			{
				return State.Minute;
			}
			return Mathf.Max(State.Minute, State.Conflict.OutageUntil);
		}
	}

	private Type1348_L X
	{
		get
		{
			Type867_b state = State;
			Type1348_L obj = state.Trx ?? (state.Trx = new Type1348_L());
			Type1348_L type1348_L2 = obj;
			if (type1348_L2.Log == null)
			{
				List<Type1346_K> list = (type1348_L2.Log = new List<Type1346_K>());
			}
			type1348_L2 = obj;
			if (type1348_L2.Forced == null)
			{
				Dictionary<int, Type1342_i> dictionary = (type1348_L2.Forced = new Dictionary<int, Type1342_i>());
			}
			return obj;
		}
	}

	public bool HasTransaksi => Method12350_aK("transaksi");

	public long TrxSaldo => State.Trx?.Saldo ?? 0;

	public bool TrxAppOn
	{
		get
		{
			if (!field12333_h && HasTransaksi)
			{
				return !OutageNow;
			}
			return false;
		}
	}

	public bool TrxProblemOn
	{
		get
		{
			if (!field12333_h && !HasTransaksi && ConflictOn && State.Level >= 2)
			{
				return State.Day >= 3;
			}
			return false;
		}
	}

	private bool TrxActive
	{
		get
		{
			if (!field12333_h)
			{
				if (!HasTransaksi)
				{
					return TrxProblemOn;
				}
				return true;
			}
			return false;
		}
	}

	public string TrxSaldoLine
	{
		get
		{
			if (!HasTransaksi)
			{
				return null;
			}
			return Type870_c.Method6859_A("Saldo paket data {0}", Type1077_y.Method10139_A(TrxSaldo));
		}
	}

	private string TrxNewsLine
	{
		get
		{
			if (field12333_h || HasTransaksi || !Diff.TrxNotice || State.Today.DataAsked <= 0)
			{
				return null;
			}
			return Type870_c.Method6859_A("Hari ini {0} orang menanyakan paket data", State.Today.DataAsked);
		}
	}

	public bool TrxWalkInsOn
	{
		get
		{
			if (!field12333_h && HasTransaksi)
			{
				Type1348_L trx = State.Trx;
				if (trx != null && trx.Bought)
				{
					return State.Level >= 2;
				}
			}
			return false;
		}
	}

	private bool TrxRoomInLine
	{
		get
		{
			if (field12291_a.Count < 3)
			{
				return field12290_A.Count < 3 + SeatCapacity;
			}
			return false;
		}
	}

	private bool TrxDoorOpen
	{
		get
		{
			if (ShopOpen && !Preparing)
			{
				return State.Minute < 1005f;
			}
			return false;
		}
	}

	public Type1352_M VlogS
	{
		get
		{
			Type867_b state = State;
			return state.Vlog ?? (state.Vlog = new Type1352_M());
		}
	}

	public static bool VlogInScenarios
	{
		[CompilerGenerated]
		get
		{
			return field12335_I;
		}
		[CompilerGenerated]
		set
		{
			field12335_I = value;
		}
	}

	public bool HasVlogCode => !string.IsNullOrEmpty(VlogS.Code);

	public bool HasFakeCode => !string.IsNullOrEmpty(VlogS.FakeCode);

	public VlogKind VlogToday
	{
		get
		{
			if (VlogS.RollDay != State.Day)
			{
				return VlogKind.None;
			}
			return VlogS.Kind;
		}
	}

	public bool VlogHere
	{
		get
		{
			if (DayActive && !IsGameOver && !NightActive && VlogToday == VlogKind.Real && !VlogS.Done && State.Minute >= 840f)
			{
				return State.Minute < 990f;
			}
			return false;
		}
	}

	public Type1279_k Scammer => field12290_A.FirstOrDefault(delegate(Type1279_k P_0)
	{
		bool flag = P_0.Purpose == VisitPurpose.Scammer;
		if (flag)
		{
			VisitPhase phase = P_0.Phase;
			bool flag2 = (uint)(phase - 6) <= 1u;
			flag = !flag2;
		}
		return flag;
	});

	public List<string> Method11626_A()
	{
		List<string> list = new List<string>();
		if (HasKasir)
		{
			list.Add("kasir");
		}
		foreach (Type1198_z hiredTech in HiredTechs)
		{
			list.Add(hiredTech.Id);
		}
		return list;
	}

	public static string Method11627_A(string P_0)
	{
		object obj;
		if (!(P_0 == "kasir"))
		{
			obj = Type1202_b.Method11531_A(P_0)?.Name;
			if (obj == null)
			{
				return "?";
			}
		}
		else
		{
			obj = "Pak Budi";
		}
		return (string)obj;
	}

	public static string Method11628_a(string P_0)
	{
		object obj;
		if (!(P_0 == "kasir"))
		{
			obj = Type1202_b.Method11531_A(P_0)?.Role;
			if (obj == null)
			{
				return "";
			}
		}
		else
		{
			obj = Type870_c.Method6860_d("KASIR");
		}
		return (string)obj;
	}

	public static string Method11629_B(string P_0)
	{
		if (!(P_0 == "kasir"))
		{
			return Type1202_b.Method11531_A(P_0)?.Model;
		}
		return "res://assets/models/chars/char_kasir.glb";
	}

	private bool Method11630_b(string P_0)
	{
		if (!(P_0 == "kasir"))
		{
			return Method12380_I(Type1202_b.Method11531_A(P_0));
		}
		return HasKasir;
	}

	private int Method11631_C(string P_0)
	{
		return Prop2104_A.HiredDay.GetValueOrDefault(P_0, -99);
	}

	public bool Method11633_c(string P_0)
	{
		if (P_0 != null)
		{
			Type1213_E leaveToday = LeaveToday;
			if (leaveToday != null)
			{
				return leaveToday.Id == P_0;
			}
		}
		return false;
	}

	public bool Method11635_D(string P_0)
	{
		if (P_0 != null)
		{
			Type1214_e absen = State.Absen;
			if (absen != null && absen.TroubleDay == State.Day && absen.TroubleId == P_0)
			{
				if (!absen.TroubleAll)
				{
					return !absen.Arrived;
				}
				return true;
			}
		}
		return false;
	}

	public bool Method11636_d(string P_0)
	{
		if (!Method11633_c(P_0))
		{
			return Method11635_D(P_0);
		}
		return true;
	}

	public AbsenNow Method11640_A(string P_0, out int P_1)
	{
		P_1 = 0;
		if (Method11633_c(P_0))
		{
			return AbsenNow.Cuti;
		}
		if ((P_0 == "kasir") ? KasirOnCourse : Method12337_f(Type1202_b.Method11531_A(P_0)))
		{
			return AbsenNow.Kursus;
		}
		if (Method11635_D(P_0))
		{
			return AbsenNow.BelumDatang;
		}
		if (TroubleId == P_0)
		{
			P_1 = Mathf.RoundToInt(Prop2104_A.TroubleUntil - 480f);
			return AbsenNow.DatangTelat;
		}
		return AbsenNow.Hadir;
	}

	private void Method11643_a()
	{
		Type1214_e a = Prop2104_A;
		bool flag = a.RolledDay != State.Day;
		a.RolledDay = State.Day;
		if (flag)
		{
			Method11645_B();
			Type1213_E field12433_A = LeaveToday;
			if (field12433_A != null && Method11630_b(field12433_A.Id))
			{
				int num = State.Tickets.Count((Type863_A P_0) => P_0.Assign == field12433_A.Id && P_0.State == TicketState.Queued);
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} cuti hari ini (kamu setujui kemarin).", Method11627_A(field12433_A.Id)) + " " + ((field12433_A.Id == "kasir") ? Type870_c.Method6855_b("Konter kamu yang layani.") : ((num > 0) ? Type870_c.Method6859_A("{0} nota miliknya jadi Otomatis sampai besok.", num) : Type870_c.Method6855_b("Besok ia masuk lagi."))));
			}
			if (HasAbsensi && Diff.AbsenNotice && State.Day > 1 && (State.Day - 1) % 7 == 0 && Method11664_b(Method11662_a(State.Day) - 1).Count > 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b("Slip gaji minggu lalu siap. Buka Lapak POS, menu Penggajian."), ToastKind.Info, "absen_slip");
			}
		}
		else if (ConflictOn)
		{
			Type1213_E pendingLeave = PendingLeave;
			if (pendingLeave != null)
			{
				Method11699_A(Method11657_A(pendingLeave));
			}
		}
	}

	private Random Method11644_A(int P_0)
	{
		int num = (State.Seed * -1640531535) ^ (State.Day * -2048144789) ^ (P_0 * -1028477387);
		int num2 = (num ^ (num >>> 16)) * 2146121005;
		int num3 = (num2 ^ (num2 >>> 15)) * -2073254261;
		return new Random(num3 ^ (num3 >>> 16));
	}

	private void Method11645_B()
	{
		Type1214_e a = Prop2104_A;
		if (!ConflictOn || HasAbsensi || State.Day < 3 || State.Minute > 480f || a.TroubleDay == State.Day - 1)
		{
			return;
		}
		Random random = Method11644_A(31);
		if (!(random.NextDouble() >= (double)Diff.AbsenTrouble))
		{
			List<string> list = Method11646_b();
			if (list.Count != 0)
			{
				string text = list[random.Next(list.Count)];
				bool flag = random.NextDouble() < 0.30000001192092896;
				Method11647_A(text, (!flag) ? (600 + random.Next(7) * 15) : 0);
			}
		}
	}

	private List<string> Method11646_b()
	{
		List<string> list = new List<string>();
		foreach (string item in Method11626_A())
		{
			if (!Method11636_d(item) && Method11631_C(item) <= State.Day - 2 && (!(item == "kasir") || (!KasirOnCourse && !KasirCourseBooked)) && (!(item != "kasir") || Method12338_G(Type1202_b.Method11531_A(item))))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void Method11647_A(string P_0, float P_1)
	{
		Type1214_e a = Prop2104_A;
		a.TroubleDay = State.Day;
		a.TroubleId = P_0;
		a.TroubleAll = P_1 <= 0f;
		a.TroubleUntil = P_1;
		a.Arrived = false;
		if (Diff.AbsenNotice)
		{
			int num = State.Tickets.Count((Type863_A type863_A) => type863_A.Assign == P_0 && type863_A.State == TicketState.Queued);
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} belum datang, tanpa kabar.", Method11627_A(P_0)) + " " + ((P_0 == "kasir") ? Type870_c.Method6855_b("Konter kamu yang layani dulu.") : ((num > 0) ? Type870_c.Method6859_A("{0} nota miliknya jadi Otomatis dulu.", num) : Type870_c.Method6855_b("Servisan dikerjakan yang ada dulu."))), ToastKind.Bad, "absen_trouble");
		}
		if (P_0 != "kasir")
		{
			Type814_X.Method6337_c(P_0);
		}
		Type814_X.Method6307_a();
	}

	public void Method11648_a(string P_0, float P_1 = 0f)
	{
		if (Method11630_b(P_0))
		{
			Method11647_A(P_0, P_1);
		}
	}

	private void Method11649_C()
	{
		Type1214_e absen = State.Absen;
		if (absen == null)
		{
			return;
		}
		if (absen.TroubleDay == State.Day && !absen.TroubleAll && !absen.Arrived && State.Minute >= absen.TroubleUntil)
		{
			absen.Arrived = true;
			string troubleId = absen.TroubleId;
			if (Diff.AbsenNotice)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} baru datang, jam {1}. Gajinya hari ini tetap penuh.", Method11627_A(troubleId), Type1077_y.Method10143_A(absen.TroubleUntil)), ToastKind.Info, "absen_trouble");
			}
			if (troubleId != "kasir")
			{
				Type814_X.Method6337_c(troubleId);
			}
			Type814_X.Method6307_a();
		}
		if (absen.LeaveRolledDay != State.Day && State.Minute >= 900f)
		{
			absen.LeaveRolledDay = State.Day;
			if (State.Minute < 1020f)
			{
				Method11652_D();
			}
		}
	}

	public IEnumerable<Type1213_E> Method11651_c()
	{
		return Enumerable.Reverse(Prop2104_A.Leaves);
	}

	private void Method11652_D()
	{
		Type1214_e a = Prop2104_A;
		if (!ConflictOn || !HasAbsensi || State.Day < 3)
		{
			return;
		}
		if (a.Leaves.Count > 0)
		{
			int day = State.Day;
			List<Type1213_E> leaves = a.Leaves;
			if (day - leaves[leaves.Count - 1].AskDay < 4)
			{
				return;
			}
		}
		if (HiredTechs.Any(delegate(Type1198_z P_0)
		{
			Type1201_B type1201_B = Method12319_b(P_0);
			return type1201_B != null && type1201_B.Course != null && type1201_B.CourseDay == State.Day + 1;
		}))
		{
			return;
		}
		Random random = Method11644_A(32);
		if (!(random.NextDouble() >= (double)Diff.AbsenLeave))
		{
			List<string> list = Method11646_b();
			if (list.Count != 0)
			{
				Method11653_A(list[random.Next(list.Count)], random.Next(field12238_A.Length));
			}
		}
	}

	private void Method11653_A(string P_0, int P_1)
	{
		Type1214_e a = Prop2104_A;
		Type1213_E type1213_E = new Type1213_E
		{
			AskDay = State.Day,
			Id = P_0,
			Reason = Math.Clamp(P_1, 0, field12238_A.Length - 1)
		};
		a.Leaves.RemoveAll((Type1213_E type1213_E2) => type1213_E2.AskDay == State.Day);
		a.Leaves.Add(type1213_E);
		while (a.Leaves.Count > 12)
		{
			a.Leaves.RemoveAt(0);
		}
		Method11699_A(Method11657_A(type1213_E));
		Type814_X.Method6307_a();
	}

	public void Method11654_a(string P_0, int P_1 = 0)
	{
		if (Method11630_b(P_0))
		{
			Prop2104_A.LeaveRolledDay = State.Day;
			Method11653_A(P_0, P_1);
		}
	}

	public long Method11655_E(string P_0)
	{
		if (!Method11630_b(P_0))
		{
			return 0L;
		}
		return Method12275_ah(P_0);
	}

	private static string Method11656_e(string P_0)
	{
		if (!(P_0 == "kasir"))
		{
			return Type870_c.Method6855_b("menutup pekerjaannya");
		}
		return Type870_c.Method6855_b("melayani konter sendiri");
	}

	private Type1276_K Method11657_A(Type1213_E P_0)
	{
		string field12445_A = P_0.Id;
		string field12448_a = Method11627_A(field12445_A);
		Type1198_z field12449_A = Type1202_b.Method11531_A(field12445_A);
		long num = Method12275_ah(field12445_A);
		int num2 = State.Tickets.Count(delegate(Type863_A type863_A)
		{
			TicketState state = type863_A.State;
			return (uint)(state - 1) <= 1u;
		});
		int num3 = ((field12449_A != null) ? State.Tickets.Count(delegate(Type863_A type863_A)
		{
			bool flag = type863_A.Assign == field12445_A;
			if (flag)
			{
				TicketState state = type863_A.State;
				bool flag2 = (uint)(state - 1) <= 1u;
				flag = flag2;
			}
			return flag;
		}) : 0);
		string text = Type870_c.Method6859_A("{0} mengajukan cuti lewat Lapak POS untuk besok ({1}): {2}.", field12448_a, Type870_c.Method6855_b(Type1207_C.Method11551_A(State.Day + 1)), Type870_c.Method6855_b(field12238_A[Math.Clamp(P_0.Reason, 0, field12238_A.Length - 1)]));
		if (Diff.AbsenAdvice >= 1)
		{
			text = text + "\n\n" + ((num3 > 0) ? Type870_c.Method6859_A("Di rak antrian sekarang ada [b]{0} servisan[/b], {1} di antaranya dipegang {2}.", num2, num3, field12448_a) : Type870_c.Method6859_A("Di rak antrian sekarang ada [b]{0} servisan[/b].", num2));
		}
		if (Diff.AbsenAdvice >= 2)
		{
			text = text + "\n\n" + ((num2 <= 2) ? Type870_c.Method6855_b("[b]Saran:[/b] rak antrian ringan, aman disetujui.") : Type870_c.Method6859_A("[b]Saran:[/b] rak antrian sedang penuh. Kalau disetujui, besok kamu {0}.", Method11656_e(field12445_A)));
		}
		if (Diff.AbsenAdvice >= 1 && !State.Method6804_B("absen_leave_seen"))
		{
			Func<bool> func = field12242_A;
			if (func != null && func())
			{
				text = text + "\n\n" + Type870_c.Method6855_b(field12241_b);
			}
		}
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "cuti";
		type1276_K.field12663_a = Type870_c.Method6855_b("PENGAJUAN CUTI");
		type1276_K.field12664_B = Type870_c.Method6859_A("{0} minta izin besok", field12448_a);
		type1276_K.field12665_b = text;
		type1276_K.field12666_A = Type1472_V.Kind.Info;
		type1276_K.field12671_c = Method11629_B(field12445_A);
		type1276_K.field12672_D = field12448_a;
		Type1276_K type1276_K2 = type1276_K;
		type1276_K2.Method12850_A(Type870_c.Method6855_b("Setujui"), Type870_c.Method6859_A("Besok {0} tidak masuk dan tidak digaji ({1}). Kamu {2}.", field12448_a, Type1077_y.Method10139_A(num), Method11656_e(field12445_A)), ChoiceTone.Good, delegate
		{
			P_0.Choice = 0;
			State.Method6805_A("absen_leave_seen");
			Type814_X.Method6307_a();
			return Type870_c.Method6859_A("\"Terima kasih banyak.\" Besok {0} cuti. Lusa ia masuk seperti biasa.", field12448_a);
		});
		type1276_K2.Method12850_A(Type870_c.Method6855_b("Tolak"), (field12449_A != null) ? Type870_c.Method6859_A("{0} tetap masuk dan digaji, tapi kecewa: {1} hari kerjanya lambat.", field12448_a, 2) : Type870_c.Method6859_A("{0} tetap masuk dan digaji, tapi kecewa: besok pelanggan menunggu lebih lama di konter.", field12448_a), ChoiceTone.Risky, delegate
		{
			P_0.Choice = 1;
			State.Method6805_A("absen_leave_seen");
			if (field12449_A != null)
			{
				Type1201_B type1201_B = Method12319_b(field12449_A);
				type1201_B.SulkUntil = Math.Max(type1201_B.SulkUntil, State.Day + 2 - 1);
				Type814_X.Method6337_c(field12449_A.Id);
			}
			else
			{
				Prop2104_A.KasirSlowDay = State.Day + 1;
			}
			Type814_X.Method6307_a();
			return Type870_c.Method6859_A("\"Ya sudah...\" {0} mengangguk pelan. Besok ia tetap masuk.", field12448_a);
		});
		return type1276_K2;
	}

	private void Method11659_F(string P_0)
	{
		string text = ((P_0 == "staff_kasir") ? "kasir" : Type1202_b.Method11532_a(P_0)?.Id);
		if (text != null)
		{
			Prop2104_A.HiredDay[text] = State.Day;
		}
	}

	private void Method11660_A(Type866_B P_0)
	{
		Type1214_e a = Prop2104_A;
		foreach (Type1213_E leaf in a.Leaves)
		{
			if (leaf.AskDay == State.Day && leaf.Choice < 0)
			{
				leaf.Choice = 2;
			}
		}
		field12250_A.RemoveAll((Type1276_K type1276_K) => type1276_K.field12662_A == "cuti");
		P_0.Unpaid = AbsenUnpaid;
		List<string> list = Method11626_A();
		if (list.Count == 0)
		{
			return;
		}
		Type1212_d type1212_d = new Type1212_d
		{
			Day = State.Day
		};
		foreach (string item in list)
		{
			long num = Method12275_ah(item);
			Type1211_D type1211_D = new Type1211_D
			{
				Id = item,
				Wage = num
			};
			if (Method11633_c(item))
			{
				type1211_D.Status = 3;
				type1211_D.Wage = 0L;
			}
			else if ((item == "kasir") ? KasirOnCourse : Method12337_f(Type1202_b.Method11531_A(item)))
			{
				type1211_D.Status = 4;
			}
			else if (a.TroubleDay == State.Day && a.TroubleId == item)
			{
				if (a.TroubleAll || !a.Arrived)
				{
					type1211_D.Status = 2;
					type1211_D.Lost = num;
				}
				else
				{
					type1211_D.Status = 1;
					type1211_D.LateMin = Mathf.RoundToInt(a.TroubleUntil - 480f);
					type1211_D.Lost = Method12192_a((long)((float)num * ((float)type1211_D.LateMin / 540f)), 1000L);
				}
			}
			if (Ot.Active && Ot.Stay.Contains(item))
			{
				type1211_D.OtHours = OvertimeHours;
				type1211_D.OtPay = Method12276_aI(item) * type1211_D.OtHours;
			}
			type1212_d.Rows.Add(type1211_D);
		}
		a.Log.RemoveAll((Type1212_d type1212_d2) => type1212_d2.Day == State.Day);
		a.Log.Add(type1212_d);
		while (a.Log.Count > 28)
		{
			a.Log.RemoveAt(0);
		}
		Type814_X.Method6307_a();
	}

	public static int Method11662_a(int P_0)
	{
		return Math.Max(0, (P_0 - 1) / 7);
	}

	public static int Method11663_B(int P_0)
	{
		return P_0 * 7 + 1;
	}

	public List<Type1217_f> Method11664_b(int P_0)
	{
		List<Type1217_f> list = new List<Type1217_f>();
		if (P_0 < 0)
		{
			return list;
		}
		int num = Method11663_B(P_0);
		int num2 = num + 6;
		Dictionary<string, Type1217_f> dictionary = new Dictionary<string, Type1217_f>();
		foreach (Type1212_d item in Prop2104_A.Log)
		{
			if (item.Day < num || item.Day > num2 || item.Rows == null)
			{
				continue;
			}
			foreach (Type1211_D row in item.Rows)
			{
				if (row != null && row.Id != null)
				{
					if (!dictionary.TryGetValue(row.Id, out var value))
					{
						string id = row.Id;
						Type1217_f obj = new Type1217_f
						{
							field12223_A = row.Id,
							field12224_a = Method11627_A(row.Id),
							field12225_B = Method11628_a(row.Id)
						};
						value = obj;
						dictionary[id] = obj;
					}
					AbsenStatus absenStatus = (AbsenStatus)Math.Clamp(row.Status, 0, 4);
					switch (absenStatus)
					{
					case AbsenStatus.Hadir:
						value.field12226_A++;
						break;
					case AbsenStatus.Telat:
						value.field12227_a++;
						value.field12231_c += row.LateMin;
						break;
					case AbsenStatus.Bolos:
						value.field12228_B++;
						break;
					case AbsenStatus.Cuti:
						value.field12229_b++;
						break;
					case AbsenStatus.Kursus:
						value.field12230_C++;
						break;
					}
					value.field12233_A += row.Wage;
					value.field12235_B += row.Lost;
					value.field12232_D += row.OtHours;
					value.field12234_a += row.OtPay;
					value.field12236_A.Add((item.Day, absenStatus));
				}
			}
		}
		foreach (string item2 in Method11626_A())
		{
			if (dictionary.Remove(item2, out var value2))
			{
				list.Add(value2);
			}
		}
		list.AddRange(dictionary.Values);
		return list;
	}

	public long Method11665_C(int P_0 = 7)
	{
		long num = 0L;
		foreach (Type1212_d item in Prop2104_A.Log)
		{
			if (item.Day <= State.Day - 1 - P_0 || item.Rows == null)
			{
				continue;
			}
			foreach (Type1211_D row in item.Rows)
			{
				num += row?.Lost ?? 0;
			}
		}
		return num;
	}

	private void Method11666_A(Type863_A P_0)
	{
		if (!ConflictOn || P_0.IsWarranty || P_0.IsPc)
		{
			return;
		}
		float num = 0f;
		if (P_0.Quality < 0.78f)
		{
			num = Mathf.Clamp((0.8f - P_0.Quality) * 1.5f, 0.05f, 0.75f);
		}
		if (P_0.KwParts > 0)
		{
			num += 0.3f;
		}
		if (P_0.Extra == 4)
		{
			num += 0.35f;
		}
		if (num > 0f && State.Method6803_a("garansi"))
		{
			num *= 1.2f;
		}
		num = Mathf.Min(num, 0.9f);
		int num2;
		if (num > 0f)
		{
			num2 = (Rng.Method10158_A(num) ? 1 : 0);
			if (num2 != 0)
			{
				goto IL_00e0;
			}
		}
		else
		{
			num2 = 0;
		}
		if (!(num <= 0f) || State.Day < 2)
		{
			goto IL_00e0;
		}
		int num3 = (Rng.Method10158_A(0.07f) ? 1 : 0);
		goto IL_00e1;
		IL_00e0:
		num3 = 0;
		goto IL_00e1;
		IL_00e1:
		bool flag = (byte)num3 != 0;
		if (num2 != 0 || flag)
		{
			Prop2120_C.Claims.Add(new Type1268_H
			{
				OriginNo = P_0.No,
				DeviceId = P_0.DeviceId,
				FaultId = P_0.FaultId,
				Customer = P_0.Customer,
				OriginPrice = P_0.Price,
				OriginQuality = P_0.Quality,
				Day = State.Day + Rng.Next(2, 5),
				Minute = Rng.Method10157_A(540f, 900f),
				Fake = flag
			});
		}
	}

	private void Method11667_d()
	{
		if (!ConflictOn || Prop2120_C.Claims.Count == 0 || !ShopOpen || State.Minute >= 980f || field12291_a.Count >= 3)
		{
			return;
		}
		for (int i = 0; i < Prop2120_C.Claims.Count; i++)
		{
			Type1268_H type1268_H = Prop2120_C.Claims[i];
			if (type1268_H.Day < State.Day || (type1268_H.Day == State.Day && type1268_H.Minute <= State.Minute))
			{
				Prop2120_C.Claims.RemoveAt(i);
				if (Type1082_a.Method10204_a(type1268_H.DeviceId) != null && Type1082_a.Method10205_B(type1268_H.FaultId) != null && type1268_H.Customer != null)
				{
					Method11668_A(type1268_H);
					break;
				}
				i--;
			}
		}
	}

	public Type1279_k Method11668_A(Type1268_H P_0)
	{
		bool waitInShop = Type1082_a.Method10205_B(P_0.FaultId).WorkMinutes <= 60 && State.Minute < 900f && Rng.Method10158_A(0.5f);
		Type863_A ticket = new Type863_A
		{
			No = 0,
			DeviceId = P_0.DeviceId,
			FaultId = P_0.FaultId,
			Complaint = Rng.Method10159_A(Type1270_I.field12620_a),
			Customer = P_0.Customer,
			State = TicketState.Offered,
			WaitInShop = waitInShop,
			Seed = Rng.Next(1, int.MaxValue),
			IsWarranty = true,
			OriginNo = P_0.OriginNo,
			OriginPrice = P_0.OriginPrice,
			OriginQuality = P_0.OriginQuality,
			FakeClaim = P_0.Fake
		};
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = P_0.Customer,
			Purpose = VisitPurpose.DropOff,
			Ticket = ticket,
			SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s"),
			CarryingDevice = true,
			field12713_b = 0f
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	private Type1271_i Method11669_A(Type1279_k P_0)
	{
		Type863_A ticket = P_0.Ticket;
		return new Type1271_i
		{
			field12632_A = P_0,
			field12633_A = ticket,
			field12634_A = ticket.OriginNo,
			field12635_A = ticket.OriginPrice,
			field12636_A = ticket.ClaimChecked,
			field12637_a = !ticket.FakeClaim,
			field12638_B = State.Method6803_a("garansi"),
			field12639_b = (ActiveJobCount >= QueueCapacity),
			field12640_A = (P_0.LastLine ?? Type1207_C.Method11543_A(Rng, Type1270_I.field12619_A)),
			field12641_a = ticket.Complaint
		};
	}

	public Type1271_i Method11670_a(Type1279_k P_0)
	{
		if (P_0 != null && P_0 == CounterVisit && P_0.Purpose == VisitPurpose.DropOff)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				if (P_0.Phase == VisitPhase.AtCounter)
				{
					Method12206_A(P_0, VisitPhase.BeingServed);
				}
				return Method11669_A(P_0);
			}
		}
		return null;
	}

	public Type1271_i Method11671_B(Type1279_k P_0)
	{
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				if (!P_0.Ticket.ClaimChecked)
				{
					P_0.Ticket.ClaimChecked = true;
					Method11672_A(20f);
				}
				return Method11669_A(P_0);
			}
		}
		return null;
	}

	private void Method11672_A(float P_0)
	{
		State.Minute = Mathf.Min(State.Minute + P_0, 1079f);
		Type814_X.Method6289_A(State.Minute);
		foreach (Type1279_k item in field12290_A)
		{
			bool flag = item.Phase == VisitPhase.InQueue;
			if (!flag)
			{
				bool flag2 = item.Phase == VisitPhase.Seated;
				if (flag2)
				{
					bool flag3 = item.Ticket != null;
					if (flag3)
					{
						TicketState state = item.Ticket.State;
						bool flag4 = (uint)(state - 3) <= 1u;
						flag3 = flag4;
					}
					flag2 = !flag3;
				}
				flag = flag2;
			}
			if (flag)
			{
				item.Patience = Mathf.Max(item.Patience - P_0, Mathf.Min(item.Patience, 3f));
			}
		}
	}

	public bool Method11673_b(Type1279_k P_0)
	{
		if (P_0?.Ticket != null)
		{
			if (State.Method6803_a("garansi"))
			{
				if (P_0.Ticket.ClaimChecked)
				{
					return P_0.Ticket.FakeClaim;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public Type1282_l Method11674_C(Type1279_k P_0)
	{
		Type1282_l type1282_l = new Type1282_l
		{
			field12749_A = QuoteOutcome.Refused
		};
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				if (ActiveJobCount >= QueueCapacity)
				{
					type1282_l.field12749_A = QuoteOutcome.QueueFull;
					type1282_l.field12750_A = Type870_c.Method6855_b("Rak antrian penuh!");
					return type1282_l;
				}
				Type863_A ticket2 = P_0.Ticket;
				ticket2.No = State.NextTicketNo++;
				ticket2.Tier = PriceTier.Wajar;
				ticket2.Price = 0L;
				ticket2.State = TicketState.Queued;
				ticket2.AcceptedDay = State.Day;
				ticket2.AcceptedMinute = State.Minute;
				Method12221_A(ticket2, out var num, out var num2);
				ticket2.DueDay = num;
				ticket2.DueMinute = num2;
				State.Tickets.Add(ticket2);
				Method12241_aV();
				State.Today.Accepted++;
				Prop2120_C.ClaimsHonored++;
				P_0.CarryingDevice = false;
				type1282_l.field12749_A = QuoteOutcome.Accepted;
				type1282_l.field12751_A = ticket2;
				type1282_l.field12750_A = Method12217_A(P_0, Type1270_I.field12621_B);
				Type841_x.Audio?.Method561_A("pen_scribble");
				Type814_X.Method6297_A(ticket2);
				Method12210_M(P_0);
				if (ticket2.WaitInShop)
				{
					Method12213_n(P_0);
				}
				else
				{
					Method12203_a(ticket2, num, num2);
					Method12214_A(P_0);
				}
				return type1282_l;
			}
		}
		return type1282_l;
	}

	public string Method11675_c(Type1279_k P_0)
	{
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				Type863_A ticket2 = P_0.Ticket;
				Prop2120_C.ClaimsRefused++;
				P_0.CarryingDevice = true;
				if (ticket2.FakeClaim && ticket2.ClaimChecked)
				{
					Prop2120_C.ScamsCaught++;
					Method12190_B(1f);
					string result = Method12217_A(P_0, Type1270_I.field12623_C);
					Method12214_A(P_0);
					return result;
				}
				State.Today.Lost++;
				Method12190_B(0f - (ticket2.FakeClaim ? 2f : 6f));
				string result2 = Method12217_A(P_0, Type1270_I.field12622_b);
				Method12214_A(P_0, true);
				return result2;
			}
		}
		return null;
	}

	public string Method11676_D(Type1279_k P_0)
	{
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				Type863_A ticket2 = P_0.Ticket;
				Method11704_A(ticket2.OriginPrice, Type870_c.Method6859_A("Uang kembali {0}", Type1077_y.Method10145_A(ticket2.OriginNo)));
				if (!ticket2.FakeClaim)
				{
					Method12190_B(1f);
				}
				P_0.CarryingDevice = true;
				string result = Method12217_A(P_0, Type1270_I.field12624_c);
				Method12214_A(P_0);
				return result;
			}
		}
		return null;
	}

	public string Method11677_d(Type1279_k P_0)
	{
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				Type863_A ticket2 = P_0.Ticket;
				Prop2120_C.Claims.Add(new Type1268_H
				{
					OriginNo = ticket2.OriginNo,
					DeviceId = ticket2.DeviceId,
					FaultId = ticket2.FaultId,
					Customer = ticket2.Customer,
					OriginPrice = ticket2.OriginPrice,
					OriginQuality = ticket2.OriginQuality,
					Day = State.Day + 1,
					Minute = Rng.Method10157_A(540f, 660f),
					Fake = ticket2.FakeClaim
				});
				P_0.CarryingDevice = true;
				string result = Method12217_A(P_0, Type1270_I.field12625_D);
				Method12214_A(P_0);
				return result;
			}
		}
		return null;
	}

	private float Method11678_a(Type863_A P_0)
	{
		return Mathf.Ceil((State.Minute + (float)P_0.Fault.WorkMinutes * 1.9f + 35f) / 15f) * 15f;
	}

	private void Method11679_A(Type1279_k P_0, Type1096_F P_1, Type1090_c P_2, bool P_3)
	{
		if (!(!ConflictOn || P_3) && State.Day >= 2 && !(State.Minute + (float)P_2.WorkMinutes * 1.9f + 35f > 990f) && Rng.Method10158_A(0.22f * ((P_1.PatienceMul < 1f) ? 1.3f : 0.8f)))
		{
			P_0.RushWanted = true;
			P_0.Ticket.WaitInShop = true;
		}
	}

	public static bool Method11680_B(Type863_A P_0)
	{
		if (P_0.FinishedDay > 0)
		{
			if (P_0.FinishedDay >= P_0.RushDay)
			{
				if (P_0.FinishedDay == P_0.RushDay)
				{
					return P_0.FinishedMinute <= P_0.RushMinute + 0.5f;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool Method11681_b(Type863_A P_0)
	{
		bool flag = P_0?.Rush ?? false;
		if (flag)
		{
			TicketState state = P_0.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			if (State.Day <= P_0.RushDay)
			{
				if (State.Day == P_0.RushDay)
				{
					return State.Minute > P_0.RushMinute;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public int Method11683_f(string P_0)
	{
		if (!ConflictOn || P_0 == null || !Prop2120_C.KwStock.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return Math.Min(value, State.Method6802_A(P_0));
	}

	private void Method11684_A(Type863_A P_0, int P_1)
	{
		if (ConflictOn && State.Day >= 2 && P_0 == PlayerTicket && !P_0.IsWarranty && !P_0.IsPc && P_0.Extra == 0 && P_1 == 0 && P_0.Steps.Length >= 4)
		{
			Random random = new Random(P_0.Seed ^ 0x5EED5);
			if (!(random.NextDouble() >= 0.20000000298023224))
			{
				P_0.Extra = 1;
				P_0.ExtraText = Type1270_I.field12631_G[random.Next(Type1270_I.field12631_G.Length)];
				P_0.ExtraPrice = Math.Max(10000L, Method12192_a((long)((float)Method12194_A(P_0.Device, P_0.Fault) * 0.35f), 5000L));
				Method11699_A(Method11687_c(P_0));
			}
		}
	}

	public void Method11685_C(Type863_A P_0)
	{
		if (ConflictOn && P_0 != null && P_0.Extra == 0)
		{
			P_0.Extra = 1;
			P_0.ExtraText = Type1270_I.field12631_G[Math.Abs(P_0.Seed) % Type1270_I.field12631_G.Length];
			P_0.ExtraPrice = Math.Max(10000L, Method12192_a((long)((float)Method12194_A(P_0.Device, P_0.Fault) * 0.35f), 5000L));
			Method11699_A(Method11687_c(P_0));
		}
	}

	private void Method11686_E()
	{
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.Extra == 1 && ticket.IsActive)
			{
				Method11699_A(Method11687_c(ticket));
			}
		}
	}

	private Type1276_K Method11687_c(Type863_A P_0)
	{
		long field12482_A = Math.Max(2000L, Method12192_a((long)((float)Method12194_A(P_0.Device, P_0.Fault) * 0.08f), 1000L));
		string field12481_A = P_0.Customer?.Name ?? Type870_c.Method6855_b("pemiliknya");
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "extra_" + P_0.No;
		type1276_K.field12663_a = Type870_c.Method6855_b("MEJA KERJA");
		type1276_K.field12666_A = Type1472_V.Kind.Wrench;
		type1276_K.field12664_B = Type870_c.Method6859_A("Temuan di Dalam {0} {1}", (P_0.Device != null) ? Type870_c.Method6855_b(P_0.Device.Short) : Type870_c.Method6855_b("Barang"), Type1077_y.Method10145_A(P_0.No));
		type1276_K.field12665_b = Type870_c.Method6859_A("Waktu casingnya dibuka, kamu melihat masalah lain: [b]{0}[/b]. Itu bukan yang dikeluhkan {1}, dan sekarang masih jalan, tapi tidak akan lama.", Type870_c.Method6855_b(P_0.ExtraText), field12481_A);
		return type1276_K.Method12850_A(Type870_c.Method6859_A("Kabari, tawarkan {0}", Type1077_y.Method10139_A(P_0.ExtraPrice)), Type870_c.Method6855_b("Jujur. Kalau pemiliknya setuju, harga nota naik."), ChoiceTone.Good, delegate
		{
			float num = P_0.Customer?.Arch?.BudgetMul ?? 1f;
			float num2 = Mathf.Clamp(0.62f + (num - 1f) * 0.6f, 0.3f, 0.9f);
			if (new Random(P_0.Seed ^ 0xFFE4).NextDouble() < (double)num2)
			{
				P_0.Extra = 2;
				P_0.Price += P_0.ExtraPrice;
				Method12190_B(0.8f);
				Type814_X.Method6298_a(P_0);
				return Type870_c.Method6859_A("{0} setuju lewat telepon: \"Sekalian saja, Mas.\" Harga nota {1} jadi {2}.", field12481_A, Type1077_y.Method10145_A(P_0.No), Type1077_y.Method10139_A(P_0.Price));
			}
			P_0.Extra = 5;
			Method12190_B(0.5f);
			return Type870_c.Method6859_A("{0} belum ada dana untuk itu, tapi berterima kasih sudah dikabari.", field12481_A);
		}).Method12850_A(Type870_c.Method6855_b("Kerjakan sekalian, gratis"), Type870_c.Method6859_A("Keluar {0} untuk bahan. Pemiliknya bakal senang.", Type1077_y.Method10139_A(field12482_A)), ChoiceTone.Pay, delegate
		{
			P_0.Extra = 3;
			Method11704_A(field12482_A, Type870_c.Method6859_A("Bahan tambahan {0}", Type1077_y.Method10145_A(P_0.No)));
			return Type870_c.Method6859_A("Sekalian dibereskan. {0} baru akan tahu waktu barangnya diambil.", field12481_A);
		}).Method12850_A(Type870_c.Method6855_b("Diamkan saja"), Type870_c.Method6855_b("Tidak repot. Tapi barang ini bisa balik lagi sebagai komplain."), ChoiceTone.Risky, delegate
		{
			P_0.Extra = 4;
			return Type870_c.Method6855_b("Casing ditutup lagi. Semoga awet.");
		});
	}

	public void Method11699_A(Type1276_K P_0)
	{
		if (P_0 != null)
		{
			field12250_A.RemoveAll((Type1276_K type1276_K) => type1276_K.field12662_A == P_0.field12662_A);
			field12250_A.Add(P_0);
		}
	}

	public string Method11700_A(Type1276_K P_0, int P_1)
	{
		if (P_0 == null || !field12250_A.Remove(P_0))
		{
			return null;
		}
		if (P_1 < 0 || P_1 >= P_0.field12674_A.Count || !P_0.field12674_A[P_1].field12659_A)
		{
			return null;
		}
		return P_0.field12674_A[P_1].field12660_A?.Invoke();
	}

	private Random Method11701_c(int P_0)
	{
		return new Random(State.Seed * 31 + State.Day * 1009 + P_0 * 7919);
	}

	private bool Method11702_G(string P_0)
	{
		return Prop2120_C.Seen.Contains(P_0);
	}

	private void Method11703_g(string P_0)
	{
		if (!Prop2120_C.Seen.Contains(P_0))
		{
			Prop2120_C.Seen.Add(P_0);
		}
	}

	private void Method11704_A(long P_0, string P_1)
	{
		State.Today.EventCost += P_0;
		Method12189_b(-P_0, P_1);
	}

	private void Method11707_e()
	{
		field12250_A.Clear();
		GameOverReason = "bangkrut";
		LastDebt = DebtOutcome.None;
		LastRanking = null;
		Method11643_a();
		Method12427_Bi();
		Method12094_aL();
		Method11760_j();
		Method11941_aB();
		Method11990_ae();
		Method11883_v();
		Method12480_BM();
		Method11864_S();
		if (!ConflictOn)
		{
			return;
		}
		Type867_b state = State;
		if (state.Conflict == null)
		{
			Type1269_h type1269_h = (state.Conflict = new Type1269_h());
		}
		if (!Prop2120_C.Started)
		{
			Prop2120_C.Started = true;
			Prop2120_C.DebtBaseDay = State.Day;
			Prop2120_C.DebtStep = 0;
			Prop2120_C.DebtDueDay = Method11709_D(0);
			Prop2120_C.DebtDueAmount = Method12364_H(0);
			Prop2120_C.RivalOpenDay = ((State.Day <= 1) ? 5 : Math.Max(5, State.Day + 3));
			Prop2120_C.RivalRep = 56f;
			if (HasAsisten)
			{
				Prop2120_C.AsistenHiredDay = State.Day;
			}
		}
		bool flag = Prop2120_C.DayPrepared != State.Day;
		Prop2120_C.DayPrepared = State.Day;
		Method11719_A(flag);
		Method11732_a(flag);
		Method11754_B(flag);
		Method11686_E();
	}

	private bool Method11708_a(Type866_B P_0)
	{
		if (!ConflictOn)
		{
			return false;
		}
		Method11736_b(P_0);
		return Method11723_B(P_0);
	}

	private int Method11709_D(int P_0)
	{
		return Prop2120_C.DebtBaseDay + 7 * (P_0 + 1) - 1;
	}

	public string Method11717_F()
	{
		if (!DebtActive)
		{
			return null;
		}
		int debtDaysLeft = DebtDaysLeft;
		if (debtDaysLeft <= 0)
		{
			if (DebtShortToday <= 0)
			{
				if (!Prop2120_C.DebtOverdue)
				{
					return Type870_c.Method6855_b("Cicilan HARI INI · kas cukup");
				}
				return Type870_c.Method6855_b("MENUNGGAK HARI INI · kas cukup");
			}
			return Type870_c.Method6859_A("HARI INI · kurang {0}", Type1077_y.Method10139_A(DebtShortToday));
		}
		string text = Type1077_y.Method10139_A(Prop2120_C.DebtDueAmount);
		if (debtDaysLeft == 1)
		{
			if (!Prop2120_C.DebtOverdue)
			{
				return Type870_c.Method6859_A("Cicilan {0} · besok", text);
			}
			return Type870_c.Method6859_A("MENUNGGAK {0} · besok", text);
		}
		if (!Prop2120_C.DebtOverdue)
		{
			return Type870_c.Method6859_A("Cicilan {0} · {1} hari", text, debtDaysLeft);
		}
		return Type870_c.Method6859_A("MENUNGGAK {0} · {1} hari", text, debtDaysLeft);
	}

	private void Method11719_A(bool P_0)
	{
		if (Prop2120_C.DebtCleared)
		{
			if (!Method11702_G("debt_cleared"))
			{
				Method11699_A(Method11721_G());
			}
			return;
		}
		if (!Method11702_G("debt_letter") && (State.Day >= 2 || Prop2120_C.DebtBaseDay > 1))
		{
			Method11699_A(Method11720_f());
		}
		if (P_0)
		{
			string text = Type1077_y.Method10139_A(DebtCashNeeded);
			if (Prop2120_C.DebtOverdue && DebtDaysLeft <= 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Tunggakan ditagih hari ini! Siapkan kas {0} saat tutup (cicilan + biaya harian).", text), ToastKind.Bad);
			}
			else if (Prop2120_C.DebtOverdue)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Cicilan menunggak! Lunasi {0} saat tutup hari ke-{1}.", Type1077_y.Method10139_A(Prop2120_C.DebtDueAmount), Prop2120_C.DebtDueDay), ToastKind.Bad);
			}
			else if (DebtDaysLeft <= 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Cicilan jatuh tempo hari ini. Siapkan kas {0} saat tutup (cicilan + biaya harian).", text), ToastKind.Money);
			}
		}
	}

	private Type1276_K Method11720_f()
	{
		List<string> list = new List<string>();
		for (int i = Prop2120_C.DebtStep; i < Type1267_g.field12485_A.Length; i++)
		{
			list.Add(Type870_c.Method6859_A("Cicilan {0}: hari ke-{1}, [b]{2}[/b]", i + 1, (i == Prop2120_C.DebtStep) ? Prop2120_C.DebtDueDay : Method11709_D(i), Type1077_y.Method10139_A((i == Prop2120_C.DebtStep) ? Prop2120_C.DebtDueAmount : Method12364_H(i))));
		}
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "debt_letter";
		type1276_K.field12663_a = Type870_c.Method6855_b("KOPERASI");
		type1276_K.field12666_A = Type1472_V.Kind.Coin;
		type1276_K.field12671_c = CoopModel;
		type1276_K.field12672_D = "Bu Ratna";
		type1276_K.field12664_B = Type870_c.Method6855_b("Surat dari Koperasi");
		type1276_K.field12665_b = Type870_c.Method6859_A("Modal membuka kembali {0} dipinjam dari {1}. Sekarang cicilannya mulai berjalan:\n\n{2}\n\nCicilan dipotong sendiri dari kas saat toko tutup di hari jatuh tempo, setelah sewa, listrik, dan gaji hari itu. Kalau sisa kas kurang, cicilan itu kena denda {3}% dan harus lunas dalam {4} hari. Gagal lagi, [b]toko disita[/b].", "Sosy's Workbench", Type870_c.Method6855_b(Type1270_I.field12616_A), string.Join("\n", list), Mathf.RoundToInt(15.000001f), 3);
		return type1276_K.Method12849_A(Type870_c.Method6855_b("Siap, Bu"), delegate
		{
			Method11703_g("debt_letter");
			return (string)null;
		});
	}

	private Type1276_K Method11721_G()
	{
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "debt_cleared";
		type1276_K.field12663_a = Type870_c.Method6855_b("KOPERASI");
		type1276_K.field12666_A = Type1472_V.Kind.Check;
		type1276_K.field12673_d = Type870_c.Method6855_b("LUNAS");
		type1276_K.field12671_c = CoopModel;
		type1276_K.field12672_D = "Bu Ratna";
		type1276_K.field12664_B = Type870_c.Method6855_b("Utang Lunas!");
		type1276_K.field12665_b = Type870_c.Method6859_A("Cicilan terakhir sudah masuk. {0} sekarang berdiri di atas kaki sendiri, dan kabar itu cepat menyebar di kampung.\n\nSebagai anggota teladan {1}, harga semua part di Lapak POS turun [b]{2}%[/b] untuk seterusnya.", "Sosy's Workbench", Type870_c.Method6855_b(Type1270_I.field12616_A), Mathf.RoundToInt(10.000002f));
		return type1276_K.Method12849_A(Type870_c.Method6855_b("Alhamdulillah!"), delegate
		{
			Method11703_g("debt_cleared");
			return (string)null;
		});
	}

	public Type1276_K Method11722_H(string P_0)
	{
		if (!ConflictOn)
		{
			return null;
		}
		switch (P_0)
		{
		case "debt_letter":
			Method11699_A(Method11720_f());
			break;
		case "debt_cleared":
			Method11699_A(Method11721_G());
			break;
		case "rival_banner":
			Method11699_A(Method11733_g());
			break;
		case "rival_open":
			Method11699_A(Method11734_H());
			break;
		case "rival_promo":
		{
			Prop2120_C.RivalOpenDay = Math.Min(Prop2120_C.RivalOpenDay, State.Day - 1);
			Prop2120_C.RivalPromoFrom = State.Day;
			Prop2120_C.RivalPromoUntil = State.Day + 2 - 1;
			Prop2120_C.PromoAnswered = false;
			Type1269_h c = Prop2120_C;
			int myDiscountUntil = (Prop2120_C.BannerUntil = 0);
			c.MyDiscountUntil = myDiscountUntil;
			Method11699_A(Method11735_h());
			break;
		}
		default:
			Method11756_h(P_0);
			break;
		}
		if (field12250_A.Count <= 0)
		{
			return null;
		}
		List<Type1276_K> list = field12250_A;
		return list[list.Count - 1];
	}

	private bool Method11723_B(Type866_B P_0)
	{
		if (Prop2120_C.DebtCleared || State.Day < Prop2120_C.DebtDueDay)
		{
			return false;
		}
		long num = (LastDebtAmount = Prop2120_C.DebtDueAmount);
		if (State.Money >= num)
		{
			Method12297_C(-num, Type870_c.Method6861_a("kas", "Cicilan koperasi"));
			P_0.Installment += num;
			Prop2120_C.DebtPaidTotal += num;
			Type814_X.Method6280_A(State.Money, -num, Type870_c.Method6861_a("kas", "Cicilan koperasi"));
			Prop2120_C.DebtOverdue = false;
			Prop2120_C.DebtStep++;
			if (Prop2120_C.DebtStep >= Type1267_g.field12485_A.Length)
			{
				Prop2120_C.DebtCleared = true;
				Prop2120_C.DebtDueAmount = 0L;
				LastDebt = DebtOutcome.Cleared;
				Method12190_B(6f);
			}
			else
			{
				Prop2120_C.DebtDueDay = Math.Max(State.Day + 1, Method11709_D(Prop2120_C.DebtStep));
				Prop2120_C.DebtDueAmount = Method12364_H(Prop2120_C.DebtStep);
				LastDebt = DebtOutcome.Paid;
			}
			return false;
		}
		if (!Prop2120_C.DebtOverdue)
		{
			Prop2120_C.DebtOverdue = true;
			Prop2120_C.DebtDueAmount = Method12192_a((long)((float)num * 1.15f), 5000L);
			Prop2120_C.DebtDueDay = State.Day + 3;
			LastDebt = DebtOutcome.Missed;
			LastDebtAmount = Prop2120_C.DebtDueAmount;
			Method12190_B(-5f);
			return false;
		}
		LastDebt = DebtOutcome.Seized;
		GameOverReason = "sita";
		return true;
	}

	private float Method11730_A(PriceTier P_0)
	{
		if (!RivalOpen || P_0 == PriceTier.Murah || MyDiscountActive)
		{
			return 0f;
		}
		bool rivalPromoActive = RivalPromoActive;
		if (P_0 != PriceTier.Wajar)
		{
			if (!rivalPromoActive)
			{
				return 0.1f;
			}
			return 0.25f;
		}
		if (!rivalPromoActive)
		{
			return 0.06f;
		}
		return 0.22f;
	}

	private void Method11732_a(bool P_0)
	{
		if (P_0 && State.Day > Prop2120_C.RivalOpenDay)
		{
			Prop2120_C.RivalRep = Mathf.Min(88f, Prop2120_C.RivalRep + 1.4f);
		}
		if (State.Day == Prop2120_C.RivalOpenDay - 1 && !Method11702_G("rival_banner"))
		{
			Method11699_A(Method11733_g());
		}
		if (State.Day == Prop2120_C.RivalOpenDay && !Method11702_G("rival_open"))
		{
			if (P_0)
			{
				Prop2120_C.RivalNextPromoDay = State.Day + 2 + Method11701_c(11).Next(3);
			}
			Method11699_A(Method11734_H());
		}
		if (P_0 && State.Day > Prop2120_C.RivalOpenDay && Prop2120_C.RivalNextPromoDay > 0 && State.Day >= Prop2120_C.RivalNextPromoDay)
		{
			Random random = Method11701_c(12);
			Prop2120_C.RivalPromoFrom = State.Day;
			Prop2120_C.RivalPromoUntil = State.Day + 2 - 1;
			Prop2120_C.RivalNextPromoDay = Prop2120_C.RivalPromoUntil + random.Next(5, 8);
			Prop2120_C.PromoAnswered = false;
		}
		if (RivalPromoActive && State.Day == Prop2120_C.RivalPromoFrom && !Prop2120_C.PromoAnswered)
		{
			Method11699_A(Method11735_h());
		}
	}

	private Type1276_K Method11733_g()
	{
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "rival_banner";
		type1276_K.field12663_a = Type870_c.Method6855_b("TOKO SAINGAN");
		type1276_K.field12666_A = Type1472_V.Kind.Bell;
		type1276_K.field12667_A = true;
		type1276_K.field12664_B = Type870_c.Method6855_b("Spanduk di Seberang Jalan");
		type1276_K.field12665_b = Type870_c.Method6859_A("Ruko kosong di seberang ramai tukang sejak subuh. Siang ini spanduknya terpasang: [b]{0} · GRAND OPENING BESOK[/b].\n\nMulai besok sebagian pelanggan akan mampir ke sana dulu. Makin tinggi reputasi tokomu dibanding mereka, makin sedikit yang pindah.", Type870_c.Method6855_b(Type1270_I.field12618_B).ToUpperInvariant());
		return type1276_K.Method12849_A(Type870_c.Method6855_b("Waduh..."), delegate
		{
			Method11703_g("rival_banner");
			return (string)null;
		});
	}

	private Type1276_K Method11734_H()
	{
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "rival_open";
		type1276_K.field12663_a = Type870_c.Method6855_b("TOKO SAINGAN");
		type1276_K.field12666_A = Type1472_V.Kind.Warning;
		type1276_K.field12667_A = true;
		type1276_K.field12671_c = RivalModel;
		type1276_K.field12672_D = "Pak Gunawan";
		type1276_K.field12664_B = Type870_c.Method6859_A("{0} Resmi Buka", Type870_c.Method6855_b(Type1270_I.field12618_B));
		type1276_K.field12665_b = Type870_c.Method6859_A("Pak Gunawan, pemilik {0}, mampir memperkenalkan diri sambil tersenyum lebar. \"Kita bersaing sehat ya, Mas Raka.\"\n\nPelanggan sekarang punya pembanding: harga [b]Wajar[/b] dan [b]Mahal[/b] lebih sering ditawar, dan sesekali toko sebelah banting harga. Tiap 7 hari warga membandingkan bintang kedua toko. Yang menang makin ramai.", Type870_c.Method6855_b(Type1270_I.field12618_B));
		return type1276_K.Method12849_A(Type870_c.Method6855_b("Kita lihat saja"), delegate
		{
			Method11703_g("rival_open");
			return (string)null;
		});
	}

	private Type1276_K Method11735_h()
	{
		int field12419_A = Prop2120_C.RivalPromoUntil;
		int field12420_a = ((field12419_A > State.Day) ? ((field12419_A == State.Day + 1) ? 1 : 2) : 0);
		int field12421_B = Mathf.RoundToInt(19.999998f);
		string text = Type870_c.Method6855_b(Type1270_I.field12618_B);
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "rival_promo";
		type1276_K.field12663_a = Type870_c.Method6855_b("TOKO SAINGAN");
		type1276_K.field12666_A = Type1472_V.Kind.Warning;
		type1276_K.field12667_A = true;
		type1276_K.field12671_c = RivalModel;
		type1276_K.field12672_D = "Pak Gunawan";
		type1276_K.field12664_B = Type870_c.Method6859_A("{0} Banting Harga", text);
		type1276_K.field12665_b = ((field12420_a == 0) ? Type870_c.Method6859_A("Selebaran {0} beredar dari pagi: [b]SERVIS APA SAJA DISKON 30%[/b], hari ini saja. Dua langganan sudah terlihat belok ke seberang.\n\nMau bagaimana, Mas Raka?", text) : ((field12420_a == 1) ? Type870_c.Method6859_A("Selebaran {0} beredar dari pagi: [b]SERVIS APA SAJA DISKON 30%[/b], sampai besok. Dua langganan sudah terlihat belok ke seberang.\n\nMau bagaimana, Mas Raka?", text) : Type870_c.Method6859_A("Selebaran {0} beredar dari pagi: [b]SERVIS APA SAJA DISKON 30%[/b], sampai hari ke-{1}. Dua langganan sudah terlihat belok ke seberang.\n\nMau bagaimana, Mas Raka?", text, field12419_A)));
		return type1276_K.Method12850_A(Type870_c.Method6855_b("Ikut banting harga"), (field12420_a == 0) ? Type870_c.Method6859_A("Semua hargamu turun {0}% hari ini saja. Pelanggan tidak lari, untung menipis.", field12421_B) : ((field12420_a == 1) ? Type870_c.Method6859_A("Semua hargamu turun {0}% sampai besok. Pelanggan tidak lari, untung menipis.", field12421_B) : Type870_c.Method6859_A("Semua hargamu turun {0}% sampai hari ke-{1}. Pelanggan tidak lari, untung menipis.", field12421_B, field12419_A)), ChoiceTone.Risky, delegate
		{
			Prop2120_C.PromoAnswered = true;
			Prop2120_C.MyDiscountUntil = field12419_A;
			return (field12420_a != 0) ? ((field12420_a != 1) ? Type870_c.Method6859_A("Papan harga diganti. Sampai hari ke-{2} semua tarif {0} turun {1}%.", "Sosy's Workbench", field12421_B, field12419_A) : Type870_c.Method6859_A("Papan harga diganti. Sampai besok semua tarif {0} turun {1}%.", "Sosy's Workbench", field12421_B)) : Type870_c.Method6859_A("Papan harga diganti. Hari ini saja semua tarif {0} turun {1}%.", "Sosy's Workbench", field12421_B);
		}).Method12850_A(Type870_c.Method6859_A("Pasang spanduk ({0})", Type1077_y.Method10139_A(90000L)), Type870_c.Method6855_b("Pelanggan tidak ikut lari dan harga tetap. Bayar sekarang."), ChoiceTone.Pay, delegate
		{
			Prop2120_C.PromoAnswered = true;
			Prop2120_C.BannerUntil = field12419_A;
			Method11704_A(90000L, Type870_c.Method6855_b("Spanduk tandingan"));
			return Type870_c.Method6855_b("Spanduk \"SERVIS BERGARANSI, BUKAN ASAL MURAH\" terpasang di depan toko. Orang yang lewat tetap menoleh ke sini.");
		}, State.Money >= 90000).Method12850_A(Type870_c.Method6855_b("Tahan harga"), Type870_c.Method6855_b("Sebagian pelanggan pindah, dan harga Wajar / Mahal lebih sering ditolak."), ChoiceTone.Neutral, delegate
		{
			Prop2120_C.PromoAnswered = true;
			return Type870_c.Method6855_b("Kamu memilih bertahan. Semoga kualitas servis yang bicara.");
		});
	}

	private void Method11736_b(Type866_B P_0)
	{
		if (!RivalOpen)
		{
			return;
		}
		int num = State.Day - Prop2120_C.RivalOpenDay + 1;
		if (num <= 0 || num % 7 != 0)
		{
			return;
		}
		float num2 = P_0.StarsSum;
		int num3 = P_0.StarsCount;
		foreach (Type866_B item in State.History.Skip(Math.Max(0, State.History.Count - 6)))
		{
			num2 += item.StarsSum;
			num3 += item.StarsCount;
		}
		float num4 = ((num3 > 0) ? (num2 / (float)num3) : 0f);
		float num5 = Mathf.Clamp(RivalStars + (float)(Method11701_c(13).NextDouble() - 0.5) * 0.4f, 1f, 5f);
		num4 = Mathf.Round(num4 * 10f) / 10f;
		num5 = Mathf.Round(num5 * 10f) / 10f;
		bool flag = num4 >= num5;
		LastRanking = new Type1273_J
		{
			field12648_A = num4,
			field12649_a = num5,
			field12650_A = flag
		};
		if (flag)
		{
			Prop2120_C.WeekWins++;
			Prop2120_C.RivalRep = Mathf.Max(20f, Prop2120_C.RivalRep - 4f);
			Method12190_B(3f);
		}
		else
		{
			Prop2120_C.WeekLosses++;
			Prop2120_C.RivalRep = Mathf.Min(94f, Prop2120_C.RivalRep + 3f);
			Method12190_B(-2f);
		}
	}

	public List<string> Method11737_I()
	{
		List<string> list = new List<string>();
		if (!ConflictOn || !Prop2120_C.Started)
		{
			return list;
		}
		switch (TodayEvent)
		{
		case "hujan":
			list.Add(Prop2120_C.Shuttle ? Type870_c.Method6855_b("Hujan deras · antar-jemput jalan") : Type870_c.Method6855_b("Hujan deras · toko sepi"));
			break;
		case "mati_lampu":
			list.Add(Prop2120_C.Genset ? Type870_c.Method6855_b("Listrik padam · genset menyala") : Type870_c.Method6859_A("Listrik padam {0}-{1}", Type1077_y.Method10143_A(Prop2120_C.OutageFrom), Type1077_y.Method10143_A(Prop2120_C.OutageUntil)));
			break;
		case "gajian":
			list.Add(Type870_c.Method6855_b("Tanggal muda · toko ramai"));
			break;
		case "viral":
			list.Add(Type870_c.Method6855_b("Viral di grup warga"));
			break;
		case "preman":
			if (Prop2120_C.Damage)
			{
				list.Add(Type870_c.Method6855_b("Papan nama dirusak"));
			}
			break;
		}
		if (PartPriceUp)
		{
			list.Add(Type870_c.Method6859_A("Harga part naik {0}%", Mathf.RoundToInt(39.999996f)));
		}
		else if (Prop2120_C.PartPriceUpFrom == State.Day + 1)
		{
			list.Add(Type870_c.Method6855_b("Besok harga part naik"));
		}
		if (RivalPromoActive)
		{
			list.Add(MyDiscountActive ? Type870_c.Method6855_b("Perang harga · kamu ikut diskon") : (BannerActive ? Type870_c.Method6855_b("Perang harga · spanduk terpasang") : Type870_c.Method6859_A("{0} banting harga", Type870_c.Method6855_b(Type1270_I.field12618_B))));
		}
		if (HasAsisten && State.Day <= Prop2120_C.AsistenSulkUntil && !Method12344_H(Type1202_b.Yoga))
		{
			list.Add(Type870_c.Method6859_A("{0} lagi murung", "Yoga"));
		}
		if (HasKasir && Method11633_c("kasir"))
		{
			list.Add(Type870_c.Method6859_A("{0} cuti", "Pak Budi"));
		}
		else if (HasKasir && Method11635_D("kasir") && Diff.AbsenNotice)
		{
			list.Add(Type870_c.Method6859_A("{0} belum datang", "Pak Budi"));
		}
		foreach (Type1198_z hiredTech in HiredTechs)
		{
			if (Method12337_f(hiredTech))
			{
				list.Add(Type870_c.Method6859_A("{0} kursus", hiredTech.Name));
			}
			else if (Method11633_c(hiredTech.Id))
			{
				list.Add(Type870_c.Method6859_A("{0} cuti", hiredTech.Name));
			}
			else if (Method11635_D(hiredTech.Id))
			{
				if (Diff.AbsenNotice)
				{
					list.Add(Type870_c.Method6859_A("{0} belum datang", hiredTech.Name));
				}
			}
			else if (Method12344_H(hiredTech))
			{
				list.Add(Type870_c.Method6859_A("{0} lagi murung", hiredTech.Name));
			}
		}
		string trxNewsLine = TrxNewsLine;
		if (trxNewsLine != null)
		{
			list.Add(trxNewsLine);
		}
		return list;
	}

	public bool Method11752_D(Type863_A P_0)
	{
		if (P_0 != null && OutageNow && !Type1106_j.Method10747_A(P_0))
		{
			return Method11753_d(P_0);
		}
		return false;
	}

	private static bool Method11753_d(Type863_A P_0)
	{
		Type1087_B[] steps = P_0.Steps;
		for (int i = P_0.StepIndex; i < steps.Length; i++)
		{
			StepKind kind = steps[i].Kind;
			if ((kind == StepKind.Heat || kind == StepKind.Solder) ? true : false)
			{
				return true;
			}
		}
		return false;
	}

	private void Method11754_B(bool P_0)
	{
		if (P_0)
		{
			Prop2120_C.LastEventId = ((Prop2120_C.EventDay == State.Day - 1) ? (Prop2120_C.EventId ?? "") : "");
			Prop2120_C.EventDay = State.Day;
			Prop2120_C.EventChoice = -1;
			Type1269_h c = Prop2120_C;
			Type1269_h c2 = Prop2120_C;
			bool flag = (Prop2120_C.Damage = false);
			bool genset = (c2.Shuttle = flag);
			c.Genset = genset;
			Type1269_h c3 = Prop2120_C;
			float outageFrom = (Prop2120_C.OutageUntil = 0f);
			c3.OutageFrom = outageFrom;
			Prop2120_C.EventId = Method11755_i();
			switch (Prop2120_C.EventId)
			{
			case "harga_part":
				Prop2120_C.PartPriceUpFrom = State.Day + 1;
				Prop2120_C.PartPriceUpUntil = State.Day + 2;
				break;
			case "mati_lampu":
				Prop2120_C.OutageFrom = (new float[3] { 10f, 11f, 13f })[Method11701_c(4).Next(3)] * 60f;
				Prop2120_C.OutageUntil = Prop2120_C.OutageFrom + 120f;
				break;
			case "viral":
				Method12190_B(1f);
				break;
			}
		}
		if (!string.IsNullOrEmpty(Prop2120_C.EventId) && Prop2120_C.EventChoice < 0)
		{
			Type1276_K type1276_K = Method11757_I(Prop2120_C.EventId);
			if (type1276_K == null)
			{
				Prop2120_C.EventId = "";
			}
			else
			{
				Method11699_A(type1276_K);
			}
		}
	}

	private string Method11755_i()
	{
		Type1231_G type1231_G = default(Type1231_G);
		type1231_G.field12422_A = this;
		if (State.Day < 3 || field12250_A.Count > 0)
		{
			return "";
		}
		Random random = Method11701_c(3);
		if (random.NextDouble() < 0.3499999940395355)
		{
			return "";
		}
		type1231_G.field12423_A = new List<(string, float)>();
		Method12492_A("hujan", 1f, true, ref type1231_G);
		Method12492_A("mati_lampu", 0.9f, true, ref type1231_G);
		Method12492_A("harga_part", 0.7f, State.Day > Prop2120_C.PartPriceUpUntil, ref type1231_G);
		Method12492_A("preman", 0.8f, !Prop2120_C.PremanGone && State.Day >= Math.Max(4, Prop2120_C.PremanNextDay), ref type1231_G);
		Method12492_A("yoga_gaji", 1.2f, AskingTech != null, ref type1231_G);
		Method12492_A("gajian", 0.6f, true, ref type1231_G);
		object obj;
		if (State.History.Count <= 0)
		{
			obj = null;
		}
		else
		{
			List<Type866_B> history = State.History;
			obj = history[history.Count - 1];
		}
		Type866_B type866_B = (Type866_B)obj;
		Method12492_A("viral", 0.8f, type866_B != null && type866_B.Day == State.Day - 1 && type866_B.StarsCount >= 3 && type866_B.AvgStars >= 4.5f, ref type1231_G);
		if (type1231_G.field12423_A.Count == 0)
		{
			return "";
		}
		float num = 0f;
		foreach (var item in type1231_G.field12423_A)
		{
			num += item.w;
		}
		float num2 = (float)random.NextDouble() * num;
		foreach (var item2 in type1231_G.field12423_A)
		{
			num2 -= item2.w;
			if (num2 <= 0f)
			{
				return item2.id;
			}
		}
		List<(string id, float w)> list = type1231_G.field12423_A;
		return list[list.Count - 1].id;
	}

	public void Method11756_h(string P_0)
	{
		if (ConflictOn)
		{
			field12250_A.RemoveAll((Type1276_K type1276_K) => type1276_K.field12662_A == "event");
			Prop2120_C.EventDay = State.Day;
			Prop2120_C.EventId = P_0 ?? "";
			Prop2120_C.EventChoice = -1;
			Type1269_h c = Prop2120_C;
			Type1269_h c2 = Prop2120_C;
			bool flag = (Prop2120_C.Damage = false);
			bool genset = (c2.Shuttle = flag);
			c.Genset = genset;
			if (P_0 == "harga_part")
			{
				Prop2120_C.PartPriceUpFrom = State.Day + 1;
				Prop2120_C.PartPriceUpUntil = State.Day + 2;
			}
			if (P_0 == "mati_lampu")
			{
				Prop2120_C.OutageFrom = 660f;
				Prop2120_C.OutageUntil = Prop2120_C.OutageFrom + 120f;
			}
			if (!string.IsNullOrEmpty(P_0))
			{
				Method11699_A(Method11757_I(P_0));
			}
		}
	}

	private Type1276_K Method11757_I(string P_0)
	{
		Type1276_K type1276_K = new Type1276_K
		{
			field12662_A = "event",
			field12663_a = Type870_c.Method6855_b("KABAR HARI INI")
		};
		switch (P_0)
		{
		case "hujan":
			type1276_K.field12666_A = Type1472_V.Kind.Warning;
			type1276_K.field12664_B = Type870_c.Method6855_b("Hujan Deras Sejak Subuh");
			type1276_K.field12665_b = Type870_c.Method6855_b("Langit gelap dan jalan depan toko tergenang. Hari seperti ini orang malas keluar rumah membawa barang rusak: pelanggan bakal [b]jauh lebih sedikit[/b].");
			type1276_K.Method12850_A(Type870_c.Method6859_A("Antar-jemput ({0})", Type1077_y.Method10139_A(50000L)), Type870_c.Method6855_b("Sewa ojek langganan: pelanggan hampir senormal biasanya."), ChoiceTone.Pay, delegate
			{
				Prop2120_C.Shuttle = true;
				Method11704_A(50000L, Type870_c.Method6855_b("Ojek antar-jemput"));
				return Method12493_a(0, Type870_c.Method6855_b("Kang ojek siap di depan. Barang rusak dijemput ke rumah, hujan bukan halangan."));
			}, State.Money >= 50000);
			type1276_K.Method12850_A(Type870_c.Method6855_b("Biarkan saja"), Type870_c.Method6855_b("Toko sepi seharian. Waktu luang untuk menghabiskan antrian."), ChoiceTone.Neutral, () => Method12493_a(1, Type870_c.Method6855_b("Kamu menyeduh kopi dan menunggu. Siapa tahu ada yang nekat datang.")));
			break;
		case "mati_lampu":
			type1276_K.field12666_A = Type1472_V.Kind.Bolt;
			type1276_K.field12667_A = true;
			type1276_K.field12664_B = Type870_c.Method6855_b("Pemadaman Bergilir");
			type1276_K.field12665_b = Type870_c.Method6859_A("Pengumuman PLN ditempel di tiang listrik: aliran padam jam [b]{0} sampai {1}[/b].\n\nTanpa listrik, solder dan heat gun tidak bisa dipakai, teknisi berhenti bekerja, dan pelanggan yang menunggu cepat gerah. Komputer konter ikut mati: selama padam Lapak POS tidak bisa dibuka, jadi pesan part sebelum jam itu.", Type1077_y.Method10143_A(Prop2120_C.OutageFrom), Type1077_y.Method10143_A(Prop2120_C.OutageUntil));
			type1276_K.Method12850_A(Type870_c.Method6859_A("Sewa genset ({0})", Type1077_y.Method10139_A(75000L)), Type870_c.Method6855_b("Toko berjalan seperti biasa."), ChoiceTone.Pay, delegate
			{
				Prop2120_C.Genset = true;
				Method11704_A(75000L, Type870_c.Method6855_b("Sewa genset"));
				return Method12493_a(0, Type870_c.Method6855_b("Genset pinjaman menderu di teras. Berisik, tapi solder tetap panas."));
			}, State.Money >= 75000);
			type1276_K.Method12850_A(Type870_c.Method6855_b("Tahan saja"), Type870_c.Method6855_b("Selama padam, servisan yang butuh solder / heat gun tidak bisa dimulai dan Lapak POS mati."), ChoiceTone.Neutral, () => Method12493_a(1, Type870_c.Method6855_b("Kamu menyiapkan servisan yang tidak butuh listrik untuk jam padam nanti.")));
			break;
		case "harga_part":
			type1276_K.field12666_A = Type1472_V.Kind.Cart;
			type1276_K.field12667_A = true;
			type1276_K.field12664_B = Type870_c.Method6855_b("Harga Part Mau Naik");
			type1276_K.field12665_b = Type870_c.Method6859_A("Kabar dari grosir: kiriman tersendat, dan mulai [b]besok[/b] harga semua part naik {0}% selama dua hari.\n\nKalau mau menyetok, hari ini kesempatannya.", Mathf.RoundToInt(39.999996f));
			type1276_K.Method12849_A(Type870_c.Method6855_b("Mengerti"), () => Method12493_a(0, null));
			break;
		case "preman":
		{
			long field12424_A = Prop2120_C.PremanAsk;
			bool flag = State.Reputation >= 45f;
			type1276_K.field12666_A = Type1472_V.Kind.Warning;
			type1276_K.field12667_A = true;
			type1276_K.field12664_B = Type870_c.Method6855_b("Tamu Tak Diundang");
			type1276_K.field12668_A = 300f;
			type1276_K.field12669_a = 300f;
			type1276_K.field12670_C = "preman_hei";
			type1276_K.field12665_b = Type870_c.Method6859_A("Seorang pria berbadan besar bersandar di konter sambil memainkan korek. Orang kampung memanggilnya Bang Jago.\n\n\"Toko baru ramai ya, Mas. Biar aman, ada iuran keamanan: [b]{0}[/b].\"", Type1077_y.Method10139_A(field12424_A));
			type1276_K.Method12850_A(Type870_c.Method6859_A("Bayar {0}", Type1077_y.Method10139_A(field12424_A)), Type870_c.Method6855_b("Dia pergi. Tapi orang seperti ini biasanya datang lagi, dan minta lebih."), ChoiceTone.Pay, delegate
			{
				Method11704_A(field12424_A, Type870_c.Method6855_b("Uang keamanan"));
				Prop2120_C.PremanAsk = field12424_A + 30000;
				Prop2120_C.PremanNextDay = State.Day + 4 + Method11701_c(21).Next(3);
				return Method12493_a(0, Type870_c.Method6855_b("Dia menghitung uangnya pelan-pelan. \"Nah, gitu dong. Sampai ketemu lagi, Mas.\""));
			}, State.Money >= field12424_A);
			type1276_K.Method12850_A(Type870_c.Method6861_a("preman", "Tolak"), Type870_c.Method6855_b("Bisa saja dia cuma menggertak. Bisa juga tidak."), ChoiceTone.Risky, delegate
			{
				Prop2120_C.PremanNextDay = State.Day + 6;
				if (Method11701_c(22).NextDouble() < 0.44999998807907104)
				{
					Prop2120_C.Damage = true;
					Method11704_A(120000L, Type870_c.Method6855_b("Perbaikan papan nama"));
					return Method12493_a(1, Type870_c.Method6859_A("Dia pergi sambil menendang papan nama sampai penyok. Memperbaikinya {0}, dan seharian orang ragu mampir.", Type1077_y.Method10139_A(120000L)));
				}
				Method12190_B(1f);
				return Method12493_a(1, Type870_c.Method6855_b("Dia menatapmu lama, lalu pergi sambil menggerutu. Tetangga yang melihat mengacungkan jempol."));
			});
			type1276_K.Method12850_A(Type870_c.Method6855_b("Lapor Pak RT"), flag ? Type870_c.Method6855_b("Warga sudah kenal tokomu: Pak RT pasti turun tangan.") : Type870_c.Method6855_b("Warga belum cukup kenal tokomu (butuh reputasi \"Dipercaya\")."), ChoiceTone.Good, delegate
			{
				Prop2120_C.PremanGone = true;
				Method12190_B(1f);
				return Method12493_a(2, Type870_c.Method6855_b("Pak RT datang bersama dua hansip. \"Sudah, Jago. Bubar! Jangan ganggu warga saya lagi.\" Sejak hari itu Bang Jago tidak pernah muncul lagi."));
			}, flag);
			List<Type1275_j> field12674_A = type1276_K.field12674_A;
			field12674_A[field12674_A.Count - 1].field12661_B = "pakrt_bubar";
			break;
		}
		case "yoga_gaji":
		{
			Type1233_H CS_0024_003C_003E8__locals48 = new Type1233_H();
			CS_0024_003C_003E8__locals48.field12431_A = this;
			CS_0024_003C_003E8__locals48.field12428_A = AskingTech ?? Type1202_b.field12087_A.FirstOrDefault((Type1198_z type1198_z) => Method12338_G(type1198_z) && Method12333_A(type1198_z, out var text));
			if (CS_0024_003C_003E8__locals48.field12428_A == null)
			{
				return null;
			}
			CS_0024_003C_003E8__locals48.field12426_A = Method12319_b(CS_0024_003C_003E8__locals48.field12428_A);
			CS_0024_003C_003E8__locals48.field12429_A = Type870_c.Method6855_b(Type1200_a.Method11506_A(CS_0024_003C_003E8__locals48.field12426_A.Rank + 1).Name);
			long num = Method12326_D(CS_0024_003C_003E8__locals48.field12428_A);
			long num2 = Method12332_e(CS_0024_003C_003E8__locals48.field12428_A);
			CS_0024_003C_003E8__locals48.field12430_A = CS_0024_003C_003E8__locals48.field12428_A.Id == "slamet";
			type1276_K.field12666_A = Type1472_V.Kind.Person;
			type1276_K.field12671_c = CS_0024_003C_003E8__locals48.field12428_A.Model;
			type1276_K.field12672_D = CS_0024_003C_003E8__locals48.field12428_A.Name;
			type1276_K.field12664_B = Type870_c.Method6859_A("{0} Menagih Pangkatnya", CS_0024_003C_003E8__locals48.field12428_A.Name);
			type1276_K.field12665_b = (CS_0024_003C_003E8__locals48.field12430_A ? Type870_c.Method6859_A("\"Nak, jam terbang Bapak sudah penuh dari kemarin-kemarin. Bapak rasa sudah pantas jadi {0}.\" {1} menunggu jawabanmu.\n\nNaik pangkat berarti gajinya naik dari [b]{2}[/b] jadi [b]{3}[/b] per hari, seterusnya.", CS_0024_003C_003E8__locals48.field12429_A, CS_0024_003C_003E8__locals48.field12428_A.Name, Type1077_y.Method10139_A(num), Type1077_y.Method10139_A(num2)) : Type870_c.Method6859_A("\"Mas, jam terbang saya sudah penuh dari kemarin-kemarin. Kalau boleh, saya naik jadi {0}?\" {1} menunggu jawabanmu.\n\nNaik pangkat berarti gajinya naik dari [b]{2}[/b] jadi [b]{3}[/b] per hari, seterusnya.", CS_0024_003C_003E8__locals48.field12429_A, CS_0024_003C_003E8__locals48.field12428_A.Name, Type1077_y.Method10139_A(num), Type1077_y.Method10139_A(num2)));
			CS_0024_003C_003E8__locals48.field12427_A = CS_0024_003C_003E8__locals48.field12426_A.Rank;
			type1276_K.Method12850_A(Type870_c.Method6855_b("Naikkan pangkatnya"), Type870_c.Method6859_A("Jadi {0}: {1}. Gaji {2} per hari seterusnya.", CS_0024_003C_003E8__locals48.field12429_A, Method12346_h(CS_0024_003C_003E8__locals48.field12428_A), Type1077_y.Method10139_A(num2)), ChoiceTone.Pay, delegate
			{
				string text = CS_0024_003C_003E8__locals48.Method12651_A();
				if (text != null)
				{
					return text;
				}
				CS_0024_003C_003E8__locals48.field12431_A.Method12334_A(CS_0024_003C_003E8__locals48.field12428_A, true);
				return CS_0024_003C_003E8__locals48.field12431_A.Method12493_a(0, Type870_c.Method6859_A("{0} tersenyum lebar dan langsung kembali ke mejanya. Pangkatnya kini {1}.", CS_0024_003C_003E8__locals48.field12428_A.Name, CS_0024_003C_003E8__locals48.field12429_A));
			});
			type1276_K.Method12850_A(Type870_c.Method6859_A("Bonus sekali {0}", Type1077_y.Method10139_A(100000L)), Type870_c.Method6855_b("Ia senang, untuk sementara. Pangkat dan gajinya tetap."), ChoiceTone.Pay, delegate
			{
				string text = CS_0024_003C_003E8__locals48.Method12651_A();
				if (text != null)
				{
					return text;
				}
				CS_0024_003C_003E8__locals48.field12431_A.Method11704_A(100000L, Type870_c.Method6859_A("Bonus {0}", CS_0024_003C_003E8__locals48.field12428_A.Name));
				CS_0024_003C_003E8__locals48.field12426_A.AskDay = CS_0024_003C_003E8__locals48.field12431_A.State.Day + 6;
				return CS_0024_003C_003E8__locals48.field12431_A.Method12493_a(1, CS_0024_003C_003E8__locals48.field12430_A ? Type870_c.Method6859_A("\"Terima kasih, Nak.\" {0} melipat amplopnya rapi-rapi.", CS_0024_003C_003E8__locals48.field12428_A.Name) : Type870_c.Method6859_A("\"Wah, makasih, Mas!\" {0} menyimpan amplopnya baik-baik.", CS_0024_003C_003E8__locals48.field12428_A.Name));
			}, State.Money >= 100000);
			type1276_K.Method12850_A(Type870_c.Method6861_a("kartu", "Belum bisa"), Type870_c.Method6859_A("{0} kecewa: {1} hari kerjanya lambat.", CS_0024_003C_003E8__locals48.field12428_A.Name, 2), ChoiceTone.Risky, delegate
			{
				string text = CS_0024_003C_003E8__locals48.Method12651_A();
				if (text != null)
				{
					return text;
				}
				CS_0024_003C_003E8__locals48.field12426_A.SulkUntil = CS_0024_003C_003E8__locals48.field12431_A.State.Day + 2 - 1;
				CS_0024_003C_003E8__locals48.field12426_A.AskDay = CS_0024_003C_003E8__locals48.field12431_A.State.Day + 4;
				return CS_0024_003C_003E8__locals48.field12431_A.Method12493_a(2, CS_0024_003C_003E8__locals48.field12430_A ? Type870_c.Method6859_A("\"Ya sudah, Nak.\" {0} kembali ke mejanya tanpa bicara lagi.", CS_0024_003C_003E8__locals48.field12428_A.Name) : Type870_c.Method6859_A("\"Oh... ya sudah, Mas.\" {0} kembali bekerja tanpa semangat.", CS_0024_003C_003E8__locals48.field12428_A.Name));
			});
			break;
		}
		case "gajian":
			type1276_K.field12666_A = Type1472_V.Kind.Coin;
			type1276_K.field12664_B = Type870_c.Method6855_b("Tanggal Muda");
			type1276_K.field12665_b = Type870_c.Method6855_b("Warga baru terima gaji. Barang rusak yang lama ditunda-tunda akhirnya dibawa servis: hari ini toko bakal [b]lebih ramai[/b] dari biasanya.");
			type1276_K.Method12849_A(Type870_c.Method6855_b("Siap!"), () => Method12493_a(0, null));
			break;
		default:
			type1276_K.field12666_A = Type1472_V.Kind.Star;
			type1276_K.field12664_B = Type870_c.Method6855_b("Disebut-sebut di Grup Warga");
			type1276_K.field12665_b = Type870_c.Method6855_b("Ada yang memuji hasil servismu kemarin di grup WhatsApp RT, lengkap dengan foto. Reputasi naik sedikit, dan hari ini [b]lebih banyak[/b] yang mampir.");
			type1276_K.Method12849_A(Type870_c.Method6855_b("Mantap!"), () => Method12493_a(0, null));
			break;
		}
		return type1276_K;
	}

	public void Method11759_J()
	{
		if (!State.Method6804_B("kasir_rules_seen"))
		{
			State.Method6805_A("kasir_rules_seen");
			Type814_X.Method6337_c("kasir");
		}
	}

	private void Method11760_j()
	{
		if (NewsOn && KasirHired && !Prop2158_K.Home && !State.Method6804_B("kasir_rules_card"))
		{
			Method11699_A(Method11761_K());
		}
	}

	public Type1276_K Method11761_K()
	{
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "kasir_rules_news";
		type1276_K.field12663_a = Type870_c.Method6855_b("ADA YANG BARU");
		type1276_K.field12664_B = Type870_c.Method6859_A("{0} kini bisa diatur", "Pak Budi");
		type1276_K.field12666_A = Type1472_V.Kind.List;
		type1276_K.field12665_b = Type870_c.Method6859_A("{0} sekarang mengikuti perintahmu: servis mana yang ia terima, apa yang ia lakukan kalau ditawar, klaim garansi, dan rak yang penuh.\n\nCaranya: buka [b]Upgrade[/b], tab [b]Staf[/b], lalu tekan tombol kuning [b]Atur[/b] di kartu {0}. Tombol Upgrade bertanda [b]![/b] sampai aturannya kamu buka.", "Pak Budi");
		return type1276_K.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
		{
			State.Method6805_A("kasir_rules_card");
			return (string)null;
		});
	}

	public bool Method11775_A(KasirHaggle P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == KasirHaggle.Bertahan && Diff.KasirHoldNeedsCourse && !Prop2158_K.Tawar)
		{
			P_1 = Type870_c.Method6855_b("Butuh kursus Pandai Menawar");
			return false;
		}
		return true;
	}

	public bool Method11776_A(KasirClaimRule P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == KasirClaimRule.Periksa && !Prop2158_K.Teliti)
		{
			P_1 = Type870_c.Method6855_b("Butuh kursus Teliti");
			return false;
		}
		return true;
	}

	public void Method11777_A(KasirAccept P_0, KasirHaggle P_1, KasirClaimRule P_2, KasirFull P_3, int P_4)
	{
		Type1292_O k = Prop2158_K;
		if (!Method11775_A(P_1, out var text))
		{
			P_1 = KasirHaggleRule;
		}
		if (!Method11776_A(P_2, out text))
		{
			P_2 = (KasirClaimRule)Math.Clamp(k.Claim, 0, 2);
		}
		k.Accept = (int)P_0;
		k.Haggle = (int)P_1;
		k.Claim = (int)P_2;
		k.Full = (int)P_3;
		k.Reserve = Math.Clamp(P_4, 0, 2);
		field12294_b = 0f;
		Type814_X.Method6337_c("kasir");
	}

	private bool Method11779_E(Type863_A P_0)
	{
		if (P_0 == null || P_0.Fault == null || P_0.IsPc || Type1106_j.Method10747_A(P_0))
		{
			return false;
		}
		foreach (Type1198_z hiredTech in HiredTechs)
		{
			if (Method12338_G(hiredTech) && Method12323_a(hiredTech, P_0.DeviceId) >= P_0.Fault.Difficulty)
			{
				return true;
			}
		}
		return false;
	}

	private bool Method11780_k()
	{
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.State == TicketState.InRepair && Method12058_G(ticket) && (ticket.ByAssistant ? ticket.AssistProgress : ((ticket.Steps.Length == 0) ? 0f : ((float)ticket.StepIndex / (float)ticket.Steps.Length))) >= 0.6f)
			{
				return true;
			}
		}
		return false;
	}

	public string Method11781_E(Type1279_k P_0)
	{
		if (P_0 == null || P_0.KasirCall == KasirCall.None)
		{
			return null;
		}
		string nameText = P_0.NameText;
		string text = P_0.Ticket?.Device?.Short;
		string text2 = ((text != null) ? Type870_c.Method6855_b(text) : "");
		return P_0.KasirCall switch
		{
			KasirCall.Klaim => Type870_c.Method6859_A("{0} memanggil: {1} klaim garansi {2}.", "Pak Budi", nameText, text2), 
			KasirCall.Tawar => Type870_c.Method6859_A("{0} memanggil: {1} menawar harga servis {2}.", "Pak Budi", nameText, text2), 
			KasirCall.Berat => Type870_c.Method6859_A("{0} memanggil: servis {2} dari {1} bukan untuk teknisi.", "Pak Budi", nameText, text2), 
			_ => Type870_c.Method6859_A("{0} memanggil: {1} mau servis {2}.", "Pak Budi", nameText, text2), 
		};
	}

	private void Method11782_A(Type1279_k P_0, KasirCall P_1)
	{
		P_0.KasirCall = P_1;
		if (P_0.Phase == VisitPhase.BeingServed)
		{
			Method12206_A(P_0, VisitPhase.AtCounter);
		}
		if (Diff.KasirCallPatience < 1f)
		{
			P_0.Patience *= Diff.KasirCallPatience;
		}
		KD.Calls++;
		Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1295_p.field12873_A));
		Type814_X.Method6302_A(Method11781_E(P_0), ToastKind.Info, "kasir_call");
		Type841_x.Audio?.Method561_A("desk_bell", -3f);
	}

	private void Method11783_a(float P_0)
	{
		if (!KasirOnDuty)
		{
			return;
		}
		Type1279_k counterVisit = CounterVisit;
		if (counterVisit == null || counterVisit.Phase != VisitPhase.AtCounter)
		{
			field12294_b = 0f;
			return;
		}
		bool flag = counterVisit.KasirCall != KasirCall.None;
		if (!flag)
		{
			VisitPurpose purpose = counterVisit.Purpose;
			bool flag2 = ((purpose == VisitPurpose.Child || purpose == VisitPurpose.Scammer) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		field12294_b += P_0;
		if (field12294_b < KasirDelay)
		{
			return;
		}
		field12294_b = 0f;
		if (counterVisit.Purpose == VisitPurpose.Courier)
		{
			counterVisit.ServedByKasir = true;
			if (Method12087_i(counterVisit))
			{
				Type814_X.Method6296_A("kasir", Type870_c.Method6860_d("Paketnya saya terima, Mas."));
			}
			return;
		}
		if (counterVisit.Purpose == VisitPurpose.DataBuyer)
		{
			counterVisit.ServedByKasir = true;
			Method12454_s(counterVisit);
			return;
		}
		if (counterVisit.Purpose == VisitPurpose.DropOff)
		{
			Type863_A ticket = counterVisit.Ticket;
			if (ticket != null && ticket.IsWarranty)
			{
				Method11784_e(counterVisit);
			}
			else
			{
				Method11785_F(counterVisit);
			}
			return;
		}
		counterVisit.ServedByKasir = true;
		Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1207_C.field12126_P));
		Type1283_M type1283_M = Method12227_Q(counterVisit);
		if (type1283_M != null && Method12229_A(counterVisit, Method12433_a(type1283_M)).field12774_A > 0)
		{
			Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1207_C.field12127_p));
		}
	}

	private void Method11784_e(Type1279_k P_0)
	{
		KasirClaimRule kasirClaimOrder = KasirClaimOrder;
		if (kasirClaimOrder == KasirClaimRule.Tanya)
		{
			Method11782_A(P_0, KasirCall.Klaim);
			return;
		}
		P_0.ServedByKasir = true;
		Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1207_C.field12126_P));
		if (Method11670_a(P_0) == null)
		{
			return;
		}
		Type863_A ticket = P_0.Ticket;
		if (kasirClaimOrder == KasirClaimRule.Periksa && ticket.FakeClaim && Rng.Method10158_A(Diff.KasirCatch))
		{
			ticket.ClaimChecked = true;
			string text = Type870_c.Method6855_b(ticket.Device.Short);
			Method11675_c(P_0);
			KD.Caught++;
			Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1295_p.field12877_C));
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} menolak klaim garansi palsu: {1}.", "Pak Budi", text), ToastKind.Good);
			return;
		}
		Type1282_l type1282_l = Method11674_C(P_0);
		if (type1282_l.field12749_A == QuoteOutcome.QueueFull)
		{
			Method11677_d(P_0);
		}
		else if (type1282_l.field12749_A == QuoteOutcome.Accepted)
		{
			KD.Claims++;
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} menerima klaim garansi {1}: {2}", "Pak Budi", Type1077_y.Method10145_A(type1282_l.field12751_A.No), Type870_c.Method6855_b(type1282_l.field12751_A.Device.Short)));
		}
	}

	private void Method11785_F(Type1279_k P_0)
	{
		Type863_A ticket = P_0.Ticket;
		if (ticket == null)
		{
			return;
		}
		bool flag = Method12179_A(ticket.Fault) != null;
		if (!ticket.IsPc && !flag && KasirRackFull)
		{
			Method11786_f(P_0);
			return;
		}
		KasirAccept kasirAcceptRule = KasirAcceptRule;
		if (!flag && (kasirAcceptRule == KasirAccept.Tanya || (kasirAcceptRule == KasirAccept.Sanggup && !Method11779_E(ticket))))
		{
			Method11782_A(P_0, (kasirAcceptRule == KasirAccept.Tanya) ? KasirCall.Servis : KasirCall.Berat);
			return;
		}
		P_0.ServedByKasir = true;
		P_0.KasirWaits = false;
		Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1207_C.field12126_P));
		Type1280_L type1280_L = Method12220_o(P_0);
		if (type1280_L == null)
		{
			return;
		}
		if (type1280_L.field12733_B)
		{
			KD.Turned++;
			Method12225_P(P_0);
			Method11798_M();
			return;
		}
		if (type1280_L.field12739_A != null)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} menolak servis {1}: toko belum punya {2}.", "Pak Budi", Type870_c.Method6855_b(ticket.Device.Short), Method12180_A(type1280_L.field12739_A)));
			Method12225_P(P_0);
			return;
		}
		Type1282_l type1282_l = Method12224_A(P_0, PriceTier.Wajar);
		if (type1282_l.field12749_A == QuoteOutcome.Haggle)
		{
			string text;
			switch (Method11775_A(KasirHaggleRule, out text) ? KasirHaggleRule : KasirHaggle.Turun)
			{
			case KasirHaggle.Tanya:
				Method11782_A(P_0, KasirCall.Tawar);
				return;
			case KasirHaggle.Bertahan:
				Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1295_p.field12874_a));
				if (Prop2158_K.Tawar && Rng.Method10158_A(0.6f))
				{
					P_0.field12713_b = 0f;
				}
				type1282_l = Method12224_A(P_0, PriceTier.Wajar);
				if (type1282_l.field12749_A == QuoteOutcome.Accepted)
				{
					KD.Held++;
					break;
				}
				KD.Walked++;
				Method11798_M();
				break;
			default:
				type1282_l = Method12224_A(P_0, PriceTier.Murah);
				if (type1282_l.field12749_A == QuoteOutcome.Accepted)
				{
					KD.Discounts++;
					KD.Discount += Math.Max(0L, type1280_L.field12724_A[1] - type1282_l.field12751_A.Price);
				}
				break;
			}
		}
		if (type1282_l.field12749_A == QuoteOutcome.Accepted)
		{
			KD.Taken++;
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} menerima servis {1}: {2}", "Pak Budi", Type1077_y.Method10145_A(type1282_l.field12751_A.No), Type870_c.Method6855_b(type1282_l.field12751_A.Device.Short)));
		}
	}

	private void Method11786_f(Type1279_k P_0)
	{
		KasirFull kasirFullRule = KasirFullRule;
		if (kasirFullRule == KasirFull.Tunggu && Method11780_k() && P_0.Patience > 6f)
		{
			if (!P_0.KasirWaits)
			{
				P_0.KasirWaits = true;
				Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1295_p.field12875_B));
			}
			return;
		}
		P_0.ServedByKasir = true;
		P_0.KasirWaits = false;
		Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1207_C.field12126_P));
		if (Method12220_o(P_0) != null)
		{
			bool flag = !P_0.Ticket.WaitInShop && !P_0.RushWanted;
			if (kasirFullRule == KasirFull.Tolak || !flag)
			{
				KD.Turned++;
				Method12225_P(P_0);
				Method11798_M();
				return;
			}
			Type863_A ticket = P_0.Ticket;
			Prop2158_K.Returns.Add(new Type1291_n
			{
				DeviceId = ticket.DeviceId,
				FaultId = ticket.FaultId,
				Complaint = ticket.Complaint,
				Customer = ticket.Customer,
				Seed = ticket.Seed,
				Day = State.Day + 1,
				Minute = Rng.Method10157_A(500f, 600f)
			});
			KD.Tomorrow++;
			Type814_X.Method6296_A("kasir", Type1207_C.Method11543_A(Rng, Type1295_p.field12876_b));
			Method12217_A(P_0, Type1295_p.field12879_D);
			Type814_X.Method6302_A(Type870_c.Method6859_A("Rak penuh: {0} minta {1} datang lagi besok.", "Pak Budi", P_0.NameText));
			P_0.CarryingDevice = true;
			Method12214_A(P_0);
		}
	}

	private void Method11787_L()
	{
		List<Type1291_n> list = State.Kasir?.Returns;
		if (list == null || list.Count == 0 || !ShopOpen || State.Minute >= 980f || field12291_a.Count >= 3)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Type1291_n type1291_n = list[i];
			if (type1291_n == null || type1291_n.Day < State.Day - 2 || Type1082_a.Method10204_a(type1291_n.DeviceId) == null || Type1082_a.Method10205_B(type1291_n.FaultId) == null || type1291_n.Customer == null)
			{
				list.RemoveAt(i--);
			}
			else if (type1291_n.Day < State.Day || (type1291_n.Day == State.Day && type1291_n.Minute <= State.Minute))
			{
				list.RemoveAt(i);
				Method11788_A(type1291_n);
				break;
			}
		}
	}

	public Type1279_k Method11788_A(Type1291_n P_0)
	{
		Type1090_c type1090_c = Type1082_a.Method10205_B(P_0.FaultId);
		Type863_A ticket = new Type863_A
		{
			No = 0,
			DeviceId = P_0.DeviceId,
			FaultId = P_0.FaultId,
			Complaint = (P_0.Complaint ?? Rng.Method10159_A(type1090_c.Complaints)),
			Customer = P_0.Customer,
			State = TicketState.Offered,
			WaitInShop = false,
			Seed = ((P_0.Seed != 0) ? P_0.Seed : Rng.Next(1, int.MaxValue))
		};
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = P_0.Customer,
			Purpose = VisitPurpose.DropOff,
			Ticket = ticket,
			SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s"),
			CarryingDevice = true,
			field12713_b = (float)Rng.NextDouble() * 0.8f,
			Returning = true
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	public long Method11790_i(string P_0)
	{
		return Method12361_A((P_0 == "tawar") ? 450000 : 300000, Diff.PriceMul, 5000L);
	}

	public bool Method11791_J(string P_0)
	{
		if (!(P_0 == "tawar"))
		{
			return Prop2158_K.Teliti;
		}
		return Prop2158_K.Tawar;
	}

	public static string Method11792_j(string P_0)
	{
		if (!(P_0 == "tawar"))
		{
			return Type870_c.Method6860_d("Teliti");
		}
		return Type870_c.Method6860_d("Pandai Menawar");
	}

	public bool Method11793_A(string P_0, out string P_1)
	{
		P_1 = null;
		if (!KasirHired)
		{
			P_1 = Type870_c.Method6855_b("Belum direkrut");
			return false;
		}
		Type1292_O k = Prop2158_K;
		if (Method11791_J(P_0))
		{
			P_1 = Type870_c.Method6855_b("Sudah dikuasai");
			return false;
		}
		if (k.Home)
		{
			P_1 = Type870_c.Method6855_b("Sedang dirumahkan");
			return false;
		}
		if (k.Course != null)
		{
			P_1 = Type870_c.Method6859_A("Sudah terdaftar kursus {0}", Type870_c.Method6855_b(Method11792_j(k.Course)));
			return false;
		}
		Type1213_E leaveTomorrow = LeaveTomorrow;
		if (leaveTomorrow != null)
		{
			P_1 = Type870_c.Method6859_A("Besok {0} cuti", Method11627_A(leaveTomorrow.Id));
			return false;
		}
		if (PendingLeave != null)
		{
			P_1 = Type870_c.Method6855_b("Jawab pengajuan cuti dulu");
			return false;
		}
		Type1198_z type1198_z = HiredTechs.FirstOrDefault(delegate(Type1198_z type1198_z2)
		{
			Type1201_B type1201_B = Method12319_b(type1198_z2);
			return type1201_B != null && type1201_B.Course != null && type1201_B.CourseDay == State.Day + 1;
		});
		if (type1198_z != null)
		{
			P_1 = Type870_c.Method6859_A("Besok {0} kursus", type1198_z.Name);
			return false;
		}
		if (State.Money < Method11790_i(P_0))
		{
			P_1 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method11794_K(string P_0)
	{
		if (!Method11793_A(P_0, out var text))
		{
			Type814_X.Method6302_A(text ?? Type870_c.Method6855_b("Kursus tidak bisa dipesan"), ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		long num = Method11790_i(P_0);
		Prop2158_K.Course = P_0;
		Prop2158_K.CourseDay = State.Day + 1;
		State.Today.UpgradeCost += num;
		Method12189_b(-num, Type870_c.Method6859_A("Kursus {0}", "Pak Budi"));
		Type814_X.Method6337_c("kasir");
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0} ikut kursus {1} besok, lusa masuk lagi. Besok konter kamu yang layani.", "Pak Budi", Type870_c.Method6855_b(Method11792_j(P_0))), ToastKind.Good);
		Type841_x.Audio?.Method561_A("purchase");
		return true;
	}

	public void Method11797_l()
	{
		if (KasirHomeNew)
		{
			Prop2158_K.HomeSeen = true;
			Type814_X.Method6337_c("kasir");
		}
	}

	private void Method11798_M()
	{
		Type1292_O k = Prop2158_K;
		k.Fails++;
		if (!k.HomeTold && KasirHomeUnlocked)
		{
			k.HomeTold = true;
			if (!k.Home && k.HomeCount <= 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} sudah {1} kali gagal mengambil pelanggan. Kini ia bisa dirumahkan: buka Upgrade, tab Staf.", "Pak Budi", k.Fails), ToastKind.Info, "kasir_home_open");
				Type814_X.Method6337_c("kasir");
			}
		}
	}

	public bool Method11799_A(out string P_0)
	{
		P_0 = null;
		if (!KasirHired)
		{
			P_0 = Type870_c.Method6855_b("Belum direkrut");
			return false;
		}
		if (Prop2158_K.Home)
		{
			P_0 = Type870_c.Method6855_b("Sudah dirumahkan");
			return false;
		}
		if (!KasirHomeUnlocked)
		{
			P_0 = Type870_c.Method6859_A("{0} belum cukup sering gagal mengambil pelanggan", "Pak Budi");
			return false;
		}
		if (Prop2158_K.Course != null)
		{
			P_0 = Type870_c.Method6855_b("Sedang terdaftar kursus");
			return false;
		}
		return true;
	}

	public bool Method11800_b(bool P_0 = false)
	{
		if (!Method11799_A(out var text))
		{
			Type814_X.Method6302_A(text ?? "?", ToastKind.Bad);
			return false;
		}
		Type1292_O k = Prop2158_K;
		k.Home = true;
		k.HomeFrom = State.Day;
		k.PaidDay = State.Day;
		k.BackDay = 0;
		k.HomeCount++;
		field12294_b = 0f;
		foreach (Type1279_k item in field12290_A)
		{
			item.KasirWaits = false;
			item.KasirCall = KasirCall.None;
		}
		Type814_X.Method6337_c("kasir");
		Type814_X.Method6307_a();
		if (!P_0)
		{
			Method11801_m();
		}
		return true;
	}

	public void Method11801_m()
	{
		if (KasirHome)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} dirumahkan. Gaji hari ini tetap dibayar; mulai besok ia tidak digaji.", "Pak Budi"), ToastKind.Info, "kasir_home");
		}
	}

	public bool Method11802_N()
	{
		if (!KasirHired || !Prop2158_K.Home)
		{
			return false;
		}
		Type1292_O k = Prop2158_K;
		if (k.BackDay > State.Day)
		{
			return false;
		}
		k.BackDay = State.Day + 1;
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0} dikabari. Besok pagi ia sudah di konter lagi.", "Pak Budi"), ToastKind.Good);
		Type841_x.Audio?.Method561_A("purchase");
		Type814_X.Method6337_c("kasir");
		return true;
	}

	private void Method11804_n()
	{
		if (!KasirHired)
		{
			return;
		}
		Type1292_O k = Prop2158_K;
		if (k.Home && k.BackDay > 0 && State.Day >= k.BackDay)
		{
			k.Home = false;
			k.HomeFrom = 0;
			k.BackDay = 0;
			Method11659_F("staff_kasir");
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} kembali bekerja: \"{1}\"", "Pak Budi", Type870_c.Method6855_b(Type1295_p.field12881_A)), ToastKind.Good);
		}
		else if (KasirHome)
		{
			int num = State.Day - k.HomeFrom;
			if (num == 1)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} dirumahkan. Konter kamu yang layani.", "Pak Budi"));
			}
			else if (num > 0 && num % 3 == 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b(Type1295_p.field12887_g[(num / 3 - 1) % Type1295_p.field12887_g.Length]));
			}
			if (KasirChildDue)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Hari ini {0}, anak {1}, mau mampir sepulang sekolah (sekitar jam 13:00).", "Naila", "Pak Budi"), ToastKind.Info, "kasir_child_today");
			}
		}
		if (k.Course != null && !k.Home)
		{
			if (State.Day > k.CourseDay)
			{
				string course = k.Course;
				if (course == "tawar")
				{
					k.Tawar = true;
				}
				else
				{
					k.Teliti = true;
				}
				k.Course = null;
				k.CourseDay = 0;
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} pulang kursus: kini {1}. Atur perintahnya di Upgrade, tab Staf.", "Pak Budi", Type870_c.Method6855_b(Method11792_j(course))), ToastKind.Good);
			}
			else if (State.Day == k.CourseDay)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} kursus {1} hari ini. Konter kamu yang layani.", "Pak Budi", Type870_c.Method6855_b(Method11792_j(k.Course))));
			}
		}
		Type814_X.Method6337_c("kasir");
	}

	private void Method11805_C(Type866_B P_0)
	{
		if (KasirHired)
		{
			if (KasirPaidToday)
			{
				Type866_B type866_B = P_0;
				(type866_B.Kasir ?? (type866_B.Kasir = new Type1293_o())).LastDay = true;
			}
			else if (KasirHome)
			{
				Type866_B type866_B = P_0;
				(type866_B.Kasir ?? (type866_B.Kasir = new Type1293_o())).Home = true;
			}
		}
	}

	public void Method11807_k(string P_0)
	{
		if (P_0 == "tawar")
		{
			Prop2158_K.Tawar = true;
		}
		else
		{
			Prop2158_K.Teliti = true;
		}
		Type814_X.Method6337_c("kasir");
	}

	private void Method11811_O()
	{
		if (KasirChildDay && Prop2158_K.ChildDay != State.Day && ShopOpen && !(State.Minute < KasirChildMinute) && !(State.Minute >= 980f) && field12291_a.Count < 3)
		{
			Method11813_o();
		}
	}

	public Type1279_k Method11813_o()
	{
		Prop2158_K.ChildDay = State.Day;
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0}, anak {1}, datang ke toko dan ikut mengantre.", "Naila", "Pak Budi"), ToastKind.Info, "kasir_child");
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = new Type862_z
			{
				Id = 0,
				Name = "Naila",
				ArchetypeId = Type1082_a.field11269_a.Id
			},
			Purpose = VisitPurpose.Child,
			CarryingDevice = false,
			SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s")
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	public string Method11814_G(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.Child)
		{
			return null;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		return P_0.ChildAsked ?? (P_0.ChildAsked = Method12217_A(P_0, Type1295_p.field12883_e));
	}

	public string Method11816_A(Type1279_k P_0, bool P_1)
	{
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.Child)
		{
			return null;
		}
		string result;
		if (P_1 && CanAnswerChildYes && Method11802_N())
		{
			result = Method12217_A(P_0, Type1295_p.field12884_F);
			Method12214_A(P_0, false, true);
		}
		else
		{
			result = Method12217_A(P_0, Type1295_p.field12885_f);
			Method12214_A(P_0);
		}
		return result;
	}

	private void Method11817_g(Type1279_k P_0)
	{
		Method12217_A(P_0, Type1295_p.field12886_G);
		Method12214_A(P_0);
	}

	private void Method11828_P()
	{
		if ((!Type1045_v.Active || LetterVisitsInScenarios) && DayActive && !IsGameOver && !TourHold && !Preparing && !HasSobatPlaque)
		{
			Type1296_Q letterS = LetterS;
			if (letterS.NextDay <= 0)
			{
				Method11829_C(true);
			}
			else if (State.Day >= letterS.NextDay && (State.Day != letterS.NextDay || !(State.Minute < letterS.NextMinute)) && !(State.Minute < 540f) && !(State.Minute >= 1000f) && !LetterActive && !LetterCourierOnWay)
			{
				Method11830_p();
			}
		}
	}

	private void Method11829_C(bool P_0)
	{
		Type1296_Q letterS = LetterS;
		Random random = new Random(State.Seed * 31 + letterS.Count * 7919 + State.Day * 104729 + 5501);
		letterS.NextDay = (P_0 ? (Math.Max(State.Day + 1, 4) + random.Next(0, 4)) : (State.Day + random.Next(3, 8)));
		letterS.NextMinute = 540 + random.Next(0, 13) * 30;
	}

	public LetterCall Method11830_p()
	{
		if (LetterActive)
		{
			return LetterCall.Active;
		}
		if (LetterCourierOnWay)
		{
			return LetterCall.OnWay;
		}
		if (!DayActive || IsGameOver)
		{
			Method11832_Q();
			return LetterCall.Delivered;
		}
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = new Type862_z
			{
				Id = 0,
				Name = Type870_c.Method6860_d("Kurir"),
				ArchetypeId = Type1082_a.field11268_A.Id
			},
			Purpose = VisitPurpose.Letter,
			CarryingDevice = false,
			SpawnMarker = (((State.Seed + LetterS.Count) % 2 == 0) ? "spawn_n" : "spawn_s"),
			Phase = VisitPhase.ToQueue,
			QueueIndex = Math.Min(field12291_a.Count, 2)
		};
		float patienceMax = (type1279_k.Patience = 1f);
		type1279_k.PatienceMax = patienceMax;
		Method12204_K(type1279_k);
		return LetterCall.Coming;
	}

	private void Method11831_H(Type1279_k P_0)
	{
		Method11832_Q();
		Method11829_C(false);
		P_0.LastLine = Type870_c.Method6855_b(Type1207_C.field12121_n[2]);
		Type814_X.Method6295_A(P_0, P_0.LastLine);
		Type841_x.Audio?.Method585_A(P_0.Profile.Voice, "parcel_" + 3);
		Method12214_A(P_0);
	}

	private void Method11832_Q()
	{
		Type1296_Q letterS = LetterS;
		long num = field12255_A();
		letterS.Count++;
		letterS.Number = Type872_D.Method6869_A(State.Seed, letterS.Count, State.TotalServed, num);
		letterS.IssuedAt = num;
		letterS.Tries = 0;
		Type841_x.Audio?.Method561_A("paper_rustle", -4f);
		Type814_X.Method6302_A(Type870_c.Method6855_b("Ada surat untuk pemilik toko. Buka lewat menu Jeda."), ToastKind.Info, "surat");
		Type814_X.Method6312_B();
	}

	public void Method11833_q()
	{
		Method11832_Q();
	}

	public LetterResult Method11834_a(string P_0, out string P_1)
	{
		P_1 = null;
		Type1296_Q letterS = LetterS;
		if (!LetterActive)
		{
			letterS.Number = "";
			return LetterResult.Expired;
		}
		string text = Type872_D.Method6871_a(P_0);
		if (text.Length != 6)
		{
			return LetterResult.Short;
		}
		Type1352_M vlogS = VlogS;
		if (string.IsNullOrEmpty(vlogS.Code) || text != vlogS.Code)
		{
			letterS.Tries++;
			if (letterS.Tries < 3)
			{
				return LetterResult.Wrong;
			}
			letterS.Number = "";
			return LetterResult.Burned;
		}
		P_1 = "plakat_sobat";
		letterS.Number = "";
		vlogS.Code = "";
		if (!letterS.Owned.Contains(P_1))
		{
			letterS.Owned.Add(P_1);
		}
		LetterRevealPending = true;
		Type814_X.Method6313_C(P_1);
		return LetterResult.Ok;
	}

	public Type1300_R Method11848_L(string P_0)
	{
		return Kb?.Orders.FirstOrDefault((Type1300_R type1300_R) => type1300_R.Who == P_0);
	}

	public int Method11849_l(string P_0)
	{
		if (Kb == null || P_0 == null)
		{
			return 0;
		}
		return Math.Clamp(Kb.Trust.GetValueOrDefault(P_0), 0, 5);
	}

	public static long Method11855_A(long P_0)
	{
		return (long)Math.Floor((double)P_0 * 0.5 / 5000.0 + 0.5) * 5000;
	}

	public long Method11856_A(Type1309_U P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.Full)
			{
				return Method11855_A(Method11984_C(P_0));
			}
			return Method11984_C(P_0);
		}
		return 0L;
	}

	private Random Method11858_d(int P_0)
	{
		int num = State.Seed * 37 + (Kb?.Count ?? 0) * 6151 + State.Day * 92821 + P_0;
		int num2 = (num ^ (num >>> 16)) * 2146121005;
		int num3 = (num2 ^ (num2 >>> 15)) * -2073254261;
		return new Random(num3 ^ (num3 >>> 16));
	}

	private void Method11859_c(bool P_0)
	{
		Random random = Method11858_d(7307);
		Kb.NextDay = State.Day + (P_0 ? 1 : random.Next(Diff.KlubGapMin, Diff.KlubGapMax + 1));
		Kb.NextMinute = 600 + random.Next(0, 9) * 30;
		Kb.NextWho = null;
		if (P_0 || !Method11895_O("keluarga"))
		{
			return;
		}
		List<Type1113_K> list = Type1116_l.field11614_A.Where((Type1113_K type1113_K) => Method11848_L(type1113_K.Id) == null).ToList();
		if (list.Count > 1)
		{
			list.RemoveAll((Type1113_K type1113_K) => type1113_K.Id == Kb.LastWho);
		}
		if (list.Count > 0)
		{
			Kb.NextWho = list[Method11858_d(6599).Next(list.Count)].Id;
		}
		if (Kb.NextWho == "lastri" && Kb.NextDay > State.Day + 1)
		{
			Kb.NextDay--;
		}
	}

	private void Method11860_R()
	{
		if (Kb == null)
		{
			return;
		}
		if (Kb.VisitDay == State.Day && !Kb.Over && DayActive && (State.Minute >= 1020f || NightActive))
		{
			Method11867_t();
		}
		if ((Type1045_v.Active && !KlubInScenarios) || !KlubMember || !DayActive || IsGameOver || TourHold || Preparing)
		{
			return;
		}
		if (Kb.NextDay <= 0)
		{
			Method11859_c(true);
		}
		else
		{
			if (Kb.VisitDay == State.Day || State.Minute >= 960f || NightActive)
			{
				return;
			}
			Type1300_R type1300_R = (from P_0 in Kb.Orders
				where P_0.DueDay <= State.Day
				orderby P_0.DueDay
				select P_0).FirstOrDefault();
			if (type1300_R != null)
			{
				if (type1300_R.DueDay < State.Day || State.Minute >= type1300_R.Minute)
				{
					Method11861_M(type1300_R.Who);
				}
			}
			else if (State.Day >= Kb.NextDay && (State.Day != Kb.NextDay || !(State.Minute < Kb.NextMinute)))
			{
				Method11861_M();
			}
		}
	}

	public bool Method11861_M(string P_0 = null)
	{
		if (!KlubMember || !DayActive || Kb.VisitDay == State.Day)
		{
			return false;
		}
		Random random = Method11858_d(5113);
		Kb.Count++;
		if (P_0 == null)
		{
			List<Type1113_K> list = Type1116_l.field11614_A.Where((Type1113_K type1113_K2) => Method11848_L(type1113_K2.Id) == null).ToList();
			if (list.Count == 0)
			{
				Method11859_c(false);
				return false;
			}
			if (list.Count > 1)
			{
				list.RemoveAll((Type1113_K type1113_K2) => type1113_K2.Id == Kb.LastWho);
			}
			int index = random.Next(list.Count);
			P_0 = ((Kb.NextWho != null && list.Any((Type1113_K type1113_K2) => type1113_K2.Id == Kb.NextWho)) ? Kb.NextWho : list[index].Id);
		}
		Type1113_K type1113_K = Type1116_l.Method10809_A(P_0);
		if (type1113_K == null)
		{
			return false;
		}
		Type1300_R type1300_R = Method11848_L(P_0);
		Kb.VisitDay = State.Day;
		Kb.Who = P_0;
		Kb.LastWho = P_0;
		Kb.ForOrder = type1300_R != null;
		Kb.Want = type1300_R?.Want ?? Method11862_A(type1113_K, random);
		Kb.Answer = 0;
		Kb.Over = false;
		if (type1300_R == null)
		{
			Method11859_c(false);
		}
		Method11699_A(Method11863_r());
		Type841_x.Audio?.Method561_A("door_bell", -8f);
		Type814_X.Method6322_c();
		return true;
	}

	private Type1114_k Method11862_A(Type1113_K P_0, Random P_1)
	{
		List<string> list = (from result in (from type1309_U in Shelf
				select type1309_U.DefId into value
				where ((ReadOnlySpan<string>)P_0.Taste).Contains(value)
				select value).Distinct()
			orderby result
			select result).ToList();
		bool num = P_1.Next(2) == 0;
		int num2 = P_1.Next(1000);
		int num3 = P_1.Next(1000);
		int num4 = P_1.Next(2);
		string text = ((num && list.Count > 0) ? list[num2 % list.Count] : P_0.Taste[num3 % P_0.Taste.Length]);
		Type1114_k type1114_k = new Type1114_k
		{
			DefId = text
		};
		string focus = P_0.Focus;
		if (!(focus == "asli"))
		{
			if (focus == "fungsi")
			{
				type1114_k.MinFungsi = ((num4 == 1) ? 90 : 85);
				type1114_k.MinCond = 1;
			}
			else
			{
				type1114_k.MinCond = 2;
			}
		}
		else
		{
			type1114_k.MinAsli = ((num4 == 1 || Type1116_l.Method10810_A(Type1161_t.Method11169_A(text)) >= 85) ? 100 : 85);
		}
		return type1114_k;
	}

	private Type1276_K Method11863_r()
	{
		Type1113_K type1113_K = Type1116_l.Method10809_A(Kb.Who);
		string text = Type1161_t.Method11169_A(Kb.Want.DefId)?.Name ?? "";
		Type1276_K type1276_K = new Type1276_K();
		type1276_K.field12662_A = "klub_visit";
		type1276_K.field12663_a = "Klub Antika".ToUpperInvariant();
		type1276_K.field12664_B = (Kb.ForOrder ? Type870_c.Method6859_A("{0} datang untuk pesanannya", type1113_K.Name) : Type870_c.Method6859_A("{0} mampir", type1113_K.Name));
		type1276_K.field12666_A = Type1472_V.Kind.Star;
		type1276_K.field12671_c = type1113_K.Model;
		type1276_K.field12672_D = type1113_K.Name;
		type1276_K.field12665_b = (Kb.ForOrder ? Type870_c.Method6859_A("{0} kembali untuk [b]{1}[/b] yang ia pesan.\n\n\"Boleh saya naik, Mas? Saya mau lihat barangnya.\"", type1113_K.Name, text) : Type870_c.Method6859_A("{0}, {1}, dari {2}.\n\n\"Boleh saya naik melihat pajangannya?\"", type1113_K.Name, Type870_c.Method6855_b(type1113_K.Role), "Klub Antika"));
		Type1276_K type1276_K2 = type1276_K;
		type1276_K2.Method12850_A(Type870_c.Method6855_b("Silakan Naik"), Type870_c.Method6859_A("Ia menunggu di lantai atas sampai jam {0}.", Type1077_y.Method10143_A(1020f)), ChoiceTone.Good, delegate
		{
			Method11865_s();
			return (string)null;
		});
		string text2 = ((Diff.KlubMiss >= 2) ? Type870_c.Method6855_b("Pesanannya batal dan Kepercayaannya turun satu.") : Type870_c.Method6855_b("Pesanannya batal. Tanpa akibat lain."));
		type1276_K2.Method12850_A(Type870_c.Method6855_b("Lain Kali"), Kb.ForOrder ? text2 : Type870_c.Method6855_b("Ia pamit dan mampir lagi lain hari. Tanpa akibat apa pun."), ChoiceTone.Neutral, delegate
		{
			Method11866_T();
			return (string)null;
		});
		return type1276_K2;
	}

	private void Method11864_S()
	{
		if (CollectorAsks)
		{
			Method11699_A(Method11863_r());
		}
	}

	public bool Method11865_s()
	{
		if (!CollectorAsks)
		{
			return false;
		}
		Kb.Answer = 1;
		field12250_A.RemoveAll((Type1276_K P_0) => P_0.field12662_A == "klub_visit");
		Type814_X.Method6316_b();
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method11866_T()
	{
		if (!CollectorAsks)
		{
			return false;
		}
		Kb.Answer = 2;
		Kb.Over = true;
		field12250_A.RemoveAll((Type1276_K P_0) => P_0.field12662_A == "klub_visit");
		if (Kb.ForOrder)
		{
			Method11869_m(Kb.Who);
		}
		Type814_X.Method6322_c();
		return true;
	}

	private void Method11867_t()
	{
		if (Kb == null || Kb.VisitDay <= 0 || Kb.Over)
		{
			return;
		}
		Kb.Over = true;
		field12250_A.RemoveAll((Type1276_K P_0) => P_0.field12662_A == "klub_visit");
		if (Kb.ForOrder)
		{
			Type1300_R type1300_R = Method11848_L(Kb.Who);
			if (type1300_R != null)
			{
				if (Kb.Answer == 0)
				{
					type1300_R.DueDay = State.Day + 1;
				}
				else
				{
					Method11869_m(Kb.Who);
				}
			}
		}
		Type814_X.Method6322_c();
	}

	private void Method11868_U()
	{
		if (Kb != null && Kb.VisitDay > 0 && Kb.VisitDay < State.Day && !Kb.Over)
		{
			int day = State.Day;
			Method11867_t();
			Type1300_R type1300_R = Method11848_L(Kb.Who);
			if (type1300_R != null && type1300_R.DueDay > day)
			{
				type1300_R.DueDay = day;
			}
		}
	}

	private void Method11869_m(string P_0)
	{
		Type1113_K type1113_K = Type1116_l.Method10809_A(P_0);
		if (type1113_K != null && Kb.Orders.RemoveAll((Type1300_R type1300_R) => type1300_R.Who == P_0) != 0)
		{
			if (Diff.KlubMiss >= 2)
			{
				Kb.Trust[P_0] = Math.Max(0, Method11849_l(P_0) - 1);
				Type814_X.Method6302_A(Type870_c.Method6859_A("Pesanan {0} tidak terpenuhi. Kepercayaannya turun satu.", type1113_K.Name), ToastKind.Bad, "klub_order");
			}
			else if (Diff.KlubMiss == 1)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Pesanan {0} tidak terpenuhi. Ia pulang dengan kecewa.", type1113_K.Name), ToastKind.Info, "klub_order");
			}
			else
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Pesanan {0} tidak terpenuhi. \"Tidak apa-apa, lain kali saja.\"", type1113_K.Name), ToastKind.Info, "klub_order");
			}
		}
	}

	public Type1115_L Method11870_A(Type1114_k P_0, string P_1, int P_2, int P_3, int P_4)
	{
		Type1115_L result = default(Type1115_L);
		if (P_0 == null || P_0.DefId != P_1)
		{
			result.field11598_B = true;
			return result;
		}
		result.field11599_b = P_2 < P_0.MinCond;
		result.field11600_A = Math.Max(0, P_0.MinAsli - P_4);
		result.field11601_a = Math.Max(0, P_0.MinFungsi - P_3);
		result.field11596_A = !result.field11599_b && result.field11600_A == 0 && result.field11601_a == 0;
		result.field11597_a = !result.field11596_A && Diff.KlubMarks && !result.field11599_b && result.field11600_A <= 5 && result.field11601_a <= 5;
		return result;
	}

	public Type1115_L Method11871_a(Type1309_U P_0)
	{
		if (P_0 != null)
		{
			return Method11870_A(CollectorWant, P_0.DefId, P_0.Cond, P_0.Fungsi, P_0.Asli);
		}
		return new Type1115_L
		{
			field11598_B = true
		};
	}

	public long Method11874_A(long P_0, bool P_1 = false)
	{
		return (long)Math.Floor((double)P_0 * CollectorMul * (P_1 ? 0.85 : 1.0) / 5000.0 + 0.5) * 5000;
	}

	public long Method11875_B(Type1309_U P_0)
	{
		return Method11874_A(Method11984_C(P_0), Method11871_a(P_0).field11597_a);
	}

	private long Method11876_A(string P_0, long P_1, Type1115_L P_2)
	{
		Type1113_K field12436_A = Collector;
		long num = Method11874_A(P_1, P_2.field11597_a);
		bool forOrder = Kb.ForOrder;
		Kb.Trust[field12436_A.Id] = Math.Min(5, Method11849_l(field12436_A.Id) + 1);
		Method11902_a(Kb.Want);
		if (forOrder)
		{
			Kb.Orders.RemoveAll((Type1300_R type1300_R) => type1300_R.Who == field12436_A.Id);
		}
		Kb.Over = true;
		LastDeal = new Type1303_S
		{
			field12931_A = field12436_A.Id,
			field12932_a = P_0,
			field12933_A = num,
			field12934_A = P_2.field11597_a,
			field12935_a = forOrder,
			field12936_A = Method11849_l(field12436_A.Id)
		};
		Method11985_a(num, Type870_c.Method6859_A("Jual ke {0}", field12436_A.Name));
		return num;
	}

	public long Method11877_b(Type1309_U P_0)
	{
		if (!CollectorHere || P_0 == null || !Shelf.Contains(P_0))
		{
			return 0L;
		}
		Type1115_L type1115_L = Method11871_a(P_0);
		if (!type1115_L.Sells)
		{
			return 0L;
		}
		long num = Method11984_C(P_0);
		Lf.Shelf.Remove(P_0);
		return Method11876_A(P_0.DefId, num, type1115_L);
	}

	public long Method11878_u()
	{
		if (CollectorHere)
		{
			Type1308_t project = Project;
			if (project != null && project.Done)
			{
				Type1115_L fitOfProject = FitOfProject;
				if (!fitOfProject.Sells)
				{
					return 0L;
				}
				long projectValue = ProjectValue;
				string defId = project.Item.DefId;
				Lf.Project = null;
				return Method11876_A(defId, projectValue, fitOfProject);
			}
		}
		return 0L;
	}

	public Type1300_R Method11880_V()
	{
		if (!CanTakeOrder)
		{
			return null;
		}
		Random random = Method11858_d(8839);
		Type1300_R type1300_R = new Type1300_R
		{
			Who = Kb.Who,
			Want = Kb.Want,
			DueDay = State.Day + KlubOrderDays,
			Minute = 600 + random.Next(0, 9) * 30
		};
		Kb.Orders.Add(type1300_R);
		Kb.Over = true;
		Type841_x.Audio?.Method561_A("ui_confirm", -6f);
		Type814_X.Method6322_c();
		return type1300_R;
	}

	public string Method11881_A(Type1114_k P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		List<string> list = new List<string>();
		if (Diff.KlubWords)
		{
			string[] array = new string[3]
			{
				Type1116_l.Method10811_A(P_0.MinAsli),
				Type1116_l.Method10812_a(P_0.MinFungsi),
				Type1116_l.Method10813_B(P_0.MinCond)
			};
			foreach (string text in array)
			{
				if (text != null)
				{
					list.Add(Type870_c.Method6855_b(text));
				}
			}
		}
		else
		{
			if (P_0.MinAsli > 0)
			{
				list.Add((P_0.MinAsli >= 100) ? Type870_c.Method6855_b("Keaslian 100") : Type870_c.Method6859_A("Keaslian {0} ke atas", P_0.MinAsli));
			}
			if (P_0.MinFungsi > 0)
			{
				list.Add(Type870_c.Method6859_A("Fungsi {0} ke atas", P_0.MinFungsi));
			}
			list.Add((P_0.MinCond >= 2) ? Type870_c.Method6855_b("rupa Mulus") : ((P_0.MinCond == 1) ? Type870_c.Method6855_b("rupa Lecet atau Mulus") : Type870_c.Method6855_b("rupa apa saja")));
		}
		return Type1161_t.Method11169_A(P_0.DefId)?.Name + "  ·  " + string.Join("  ·  ", list);
	}

	public string Method11882_A(Type1115_L P_0)
	{
		if (P_0.field11598_B)
		{
			return Type870_c.Method6855_b("bukan yang ia cari");
		}
		List<string> list = new List<string>();
		if (P_0.field11600_A > 0)
		{
			list.Add(Diff.KlubWords ? Type870_c.Method6855_b("Keasliannya kurang") : Type870_c.Method6859_A("Keaslian kurang {0}", P_0.field11600_A));
		}
		if (P_0.field11601_a > 0)
		{
			list.Add(Diff.KlubWords ? Type870_c.Method6855_b("Fungsinya kurang") : Type870_c.Method6859_A("Fungsi kurang {0}", P_0.field11601_a));
		}
		if (P_0.field11599_b)
		{
			list.Add(Type870_c.Method6855_b("rupanya tidak masuk"));
		}
		return string.Join("  ·  ", list);
	}

	private void Method11883_v()
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("k_klub");
		if (NewsOn && type1095_e != null && !State.Method6804_B("klub_news") && HasProjectDesk)
		{
			Method11699_A(new Type1276_K
			{
				field12662_A = "klub_news",
				field12663_a = Type870_c.Method6855_b("ADA YANG BARU"),
				field12664_B = Type870_c.Method6855_b("Harga barang restorasi berubah"),
				field12666_A = Type1472_V.Kind.Star,
				field12665_b = Type870_c.Method6859_A("Mulai sekarang [b]pak loak membayar separuh[/b] nilai barang restorasi. Barang yang [b]sudah ada di rak pajangmu[/b] tetap ia bayar penuh.\n\nNilai penuh dibayar para kolektor [b]{0}[/b]. Keanggotaannya ({1}) ada di menu Upgrade, tab [b]Ekspansi[/b]: sejak itu kolektor mampir tiap beberapa hari dan naik melihat rak pajangmu.", "Klub Antika", Type1077_y.Method10139_A(Method12362_c(type1095_e)))
			}.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
			{
				State.Method6805_A("klub_news");
				return (string)null;
			}));
		}
	}

	public Type1120_M Method11885_N(string P_0)
	{
		return Lf?.Book.FirstOrDefault((Type1120_M type1120_M) => type1120_M.Key == P_0);
	}

	public Type1120_M Method11886_E(int P_0)
	{
		return Method11885_N(Type1122_N.Method10863_A(P_0));
	}

	public int Method11892_A(int P_0, int P_1)
	{
		return Type1122_N.Method10864_A(P_0, P_1, GoldFungsi);
	}

	public bool Method11893_e(int P_0)
	{
		if (BookHints <= 0)
		{
			return Book.Any((Type1120_M type1120_M) => type1120_M.Medal >= P_0);
		}
		return true;
	}

	public bool Method11894_n(string P_0)
	{
		var (num, num2) = Type1122_N.Method10867_A(Type1122_N.Method10858_A(P_0), Lf?.Book);
		if (Lf != null)
		{
			return num >= num2;
		}
		return false;
	}

	public bool Method11895_O(string P_0)
	{
		if (KlubMember)
		{
			return Method11894_n(P_0);
		}
		return false;
	}

	public Type1120_M Method11898_A(string P_0, bool P_1, int P_2, int P_3)
	{
		string text = Type1122_N.Method10859_A(P_0, P_1);
		if (Lf == null || Type1122_N.Method10862_b(text) < 0)
		{
			return null;
		}
		int num = Method11892_A(P_3, P_2);
		Type1120_M type1120_M = Method11885_N(text);
		bool flag = type1120_M == null;
		if (flag)
		{
			List<Type1120_M> book = Lf.Book;
			Type1120_M obj = new Type1120_M
			{
				Key = text
			};
			type1120_M = obj;
			book.Add(obj);
		}
		type1120_M.Count++;
		bool num2 = flag || Type1122_N.Method10866_A(num, P_3, P_2, type1120_M);
		bool flag2 = flag || num > type1120_M.Medal;
		if (num2)
		{
			type1120_M.Medal = Math.Max(type1120_M.Medal, num);
			type1120_M.Asli = P_3;
			type1120_M.Fungsi = P_2;
			type1120_M.Day = State.Day;
		}
		LastBook = (Key: text, Medal: num, NewLine: flag, Better: flag2);
		if (BookOpen)
		{
			string text2 = Type1161_t.Method11169_A(P_0)?.Name ?? "";
			if (flag)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Tercatat di Buku Koleksi: {0}, medali {1}.", text2, Type870_c.Method6855_b(Type1122_N.Method10865_a(num)).ToLowerInvariant()), ToastKind.Good, "koleksi");
			}
			else if (flag2)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Buku Koleksi: {0} naik ke medali {1}.", text2, Type870_c.Method6855_b(Type1122_N.Method10865_a(num)).ToLowerInvariant()), ToastKind.Good, "koleksi");
			}
		}
		Method11899_W();
		return type1120_M;
	}

	private void Method11899_W()
	{
		if (Lf == null || !BookOpen)
		{
			return;
		}
		Type1121_m[] field11652_A = Type1122_N.field11652_A;
		foreach (Type1121_m type1121_m in field11652_A)
		{
			if (!Lf.SetsTold.Contains(type1121_m.Id) && Method11894_n(type1121_m.Id))
			{
				Lf.SetsTold.Add(type1121_m.Id);
				Type814_X.Method6302_A(Type870_c.Method6859_A("Set {0} lengkap! Hadiahnya ada di Buku Koleksi.", Type870_c.Method6855_b(type1121_m.Name)), ToastKind.Good, "koleksi_set_" + type1121_m.Id);
				Type841_x.Audio?.Method561_A("star_gain", -4f);
			}
		}
	}

	private void Method11900_w()
	{
		Method11899_W();
	}

	public bool Method11901_o(string P_0)
	{
		if (Kb != null)
		{
			return Kb.Known.Contains(P_0);
		}
		return false;
	}

	private void Method11902_a(Type1114_k P_0)
	{
		if (Kb == null || P_0 == null || !Diff.KlubWords)
		{
			return;
		}
		foreach (string item in Type1116_l.Method10814_A(P_0))
		{
			if (!Kb.Known.Contains(item))
			{
				Kb.Known.Add(item);
			}
		}
	}

	private Random Method11910_F(int P_0)
	{
		return new Random(State.Seed * 31 + (Lk?.Count ?? 0) * 7919 + State.Day * 104729 + P_0);
	}

	private void Method11911_D(bool P_0)
	{
		Random random = Method11910_F(9203);
		Lk.NextDay = State.Day + (P_0 ? 1 : random.Next(Diff.LoakGapMin, Diff.LoakGapMax + 1));
		Lk.NextMinute = 540 + random.Next(0, 9) * 30;
	}

	private void Method11912_X()
	{
		if ((!Type1045_v.Active || LoakInScenarios) && HasProjectDesk && DayActive && !IsGameOver && !TourHold && !Preparing)
		{
			if (Lk.NextDay <= 0)
			{
				Method11911_D(true);
			}
			else if (Lk.OfferDay != State.Day && VlogToday != VlogKind.Real && State.Day >= Lk.NextDay && (State.Day != Lk.NextDay || !(State.Minute < Lk.NextMinute)) && !(State.Minute >= 960f))
			{
				Method11913_x();
			}
		}
	}

	public bool Method11913_x()
	{
		if (!HasProjectDesk || !DayActive || Lk.OfferDay == State.Day)
		{
			return false;
		}
		Random field12440_A = Method11910_F(4409);
		Lk.Count++;
		Lk.OfferDay = State.Day;
		Lk.Offer.Clear();
		Lk.Parts.Clear();
		int num = 1 + field12440_A.Next(0, 3);
		if (Method11895_O("lima"))
		{
			num = Math.Max(2, num);
		}
		int maxValue = Type1161_t.field11858_A.Sum(((string Id, int Odds) o) => o.Odds);
		for (int num2 = 0; num2 < num; num2++)
		{
			Type1160_T type1160_T = Type1161_t.Method11168_A(field12440_A.Next(0, maxValue));
			int num3 = field12440_A.Next(1, int.MaxValue);
			int num4 = field12440_A.Next(0, 3);
			Lk.Offer.Add(new Type1307_T
			{
				No = Method11961_aC(),
				DefId = type1160_T.Id,
				Seed = num3,
				Cond = num4,
				Price = Method11958_A(type1160_T, num4),
				Layers = Type1161_t.Method11177_A(type1160_T, num3)
			});
		}
		if (Diff.LoakSellsParts)
		{
			Lk.Parts.AddRange(Type1161_t.field11859_B.OrderBy((string P_0) => field12440_A.Next()).Take(2));
		}
		Method11911_D(false);
		Type814_X.Method6302_A(Type870_c.Method6855_b("Pak loak mangkal di depan toko. Lihat bawaannya sebelum toko tutup."), ToastKind.Info, "loak");
		Type814_X.Method6325_D();
		Type814_X.Method6322_c();
		return true;
	}

	private void Method11914_Y()
	{
		if (Lk != null && Lk.OfferDay != State.Day && (Lk.Offer.Count != 0 || Lk.Parts.Count != 0))
		{
			Lk.Offer.Clear();
			Lk.Parts.Clear();
			Type814_X.Method6322_c();
		}
	}

	public bool Method11915_A(Type1307_T P_0, out string P_1)
	{
		P_1 = null;
		if (!LoakHere || P_0 == null || !Lk.Offer.Contains(P_0))
		{
			P_1 = Type870_c.Method6855_b("Pak loak sudah pergi");
			return false;
		}
		if (JunkFull)
		{
			P_1 = Type870_c.Method6855_b("Rak rongsokan penuh");
			return false;
		}
		if (State.Money < P_0.Price)
		{
			P_1 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method11916_A(Type1307_T P_0)
	{
		if (!Method11915_A(P_0, out var _))
		{
			return false;
		}
		Lk.Offer.Remove(P_0);
		Lf.Junk.Add(P_0);
		State.Today.RestoCost += P_0.Price;
		Method12189_b(-P_0.Price, Type870_c.Method6855_b("Rongsokan"));
		Type841_x.Audio?.Method561_A("box_drop", -6f);
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method11917_B(string P_0, out string P_1)
	{
		P_1 = null;
		if (!LoakHere || !Lk.Parts.Contains(P_0))
		{
			P_1 = Type870_c.Method6855_b("Pak loak sudah pergi");
			return false;
		}
		if (OldPartsFull)
		{
			P_1 = Type870_c.Method6855_b("Tempat part lawas penuh");
			return false;
		}
		if (State.Money < Method11959_r(P_0))
		{
			P_1 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method11918_P(string P_0)
	{
		if (!Method11917_B(P_0, out var _))
		{
			return false;
		}
		long num = Method11959_r(P_0);
		Lk.Parts.Remove(P_0);
		Lf.OldParts[P_0] = Method11953_R(P_0) + 1;
		State.Today.RestoCost += num;
		Method12189_b(-num, Type870_c.Method6855_b("Part lawas"));
		Type814_X.Method6322_c();
		return true;
	}

	public void Method11926_y()
	{
		if (Lf != null)
		{
			Lf.Announced = true;
		}
	}

	public void Method11927_Z()
	{
		if (Lf != null)
		{
			Lf.Visited = true;
		}
	}

	public static bool Method11928_A(Type1095_e P_0)
	{
		if (P_0 != null && P_0.Category == UpgradeCategory.Loteng)
		{
			return P_0.Id != "lantai2";
		}
		return false;
	}

	private string Method11929_a(Type1095_e P_0)
	{
		if (!Method11928_A(P_0))
		{
			return null;
		}
		if (LoftReady)
		{
			return Method11963_b(P_0);
		}
		if (!LoftBuilding)
		{
			return Type870_c.Method6855_b("Butuh lantai atas");
		}
		return Type870_c.Method6855_b("Lantai atas masih dibangun");
	}

	private void Method11930_z()
	{
		Type867_b state = State;
		if (state.Loft == null)
		{
			Type1304_s obj = new Type1304_s
			{
				PriceVer = 1
			};
			Type1304_s type1304_s = obj;
			state.Loft = obj;
		}
		Lf.BoughtDay = State.Day;
		Lf.ReadyDay = State.Day + Math.Max(1, Diff.LoftBuildDays);
		Lf.Announced = false;
		State.Method6805_A("resto_news");
		State.Method6805_A("resto_news_seen");
		Type814_X.Method6319_C();
	}

	private void Method11931_B(Type1095_e P_0)
	{
		if (Method11928_A(P_0) && Lf != null)
		{
			if (P_0.Group != null)
			{
				Lf.Pick[P_0.Group] = P_0.Id;
			}
			if (P_0.Id == "k_mejaproyek")
			{
				State.Method6805_A("klub_news");
			}
			if (P_0.Id == "k_klub" && Lf.Klub.NextDay <= 0)
			{
				Method11859_c(true);
			}
			if (P_0.Id == "k_klub")
			{
				Method11900_w();
			}
			Type814_X.Method6319_C();
		}
	}

	public string Method11932_p(string P_0)
	{
		if (P_0 == null || Lf == null)
		{
			return null;
		}
		if (Lf.Pick.TryGetValue(P_0, out var value) && State.Method6803_a(value))
		{
			return value;
		}
		return Type1082_a.field11245_A.FirstOrDefault((Type1095_e type1095_e) => type1095_e.Group == P_0 && State.Method6803_a(type1095_e.Id))?.Id;
	}

	public bool Method11933_Q(string P_0)
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c(P_0);
		if (type1095_e == null || type1095_e.Group == null || !LoftReady || !State.Method6803_a(P_0) || Method11932_p(type1095_e.Group) == P_0)
		{
			return false;
		}
		Lf.Pick[type1095_e.Group] = P_0;
		Type814_X.Method6319_C();
		Type841_x.Audio?.Method561_A("box_drop", -8f);
		return true;
	}

	public bool Method11934_q(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		switch (P_0)
		{
		case "lantai2_build":
			return LoftBuilding;
		case "lantai2":
			return LoftReady;
		case "k_tikar":
			if (LoftReady && !State.Method6803_a("k_kasur"))
			{
				return !State.Method6803_a("k_springbed");
			}
			return false;
		case "sisa_renovasi":
			if (LoftReady)
			{
				return !State.Method6803_a("k_mejaproyek");
			}
			return false;
		default:
		{
			Type1095_e type1095_e = Type1082_a.Method10208_c(P_0);
			if (!Method11928_A(type1095_e))
			{
				return Method12350_aK(P_0);
			}
			if (!LoftReady || !State.Method6803_a(P_0))
			{
				return false;
			}
			if (P_0 == "k_kasur" && State.Method6803_a("k_springbed"))
			{
				return false;
			}
			if (type1095_e.Group != null)
			{
				return Method11932_p(type1095_e.Group) == P_0;
			}
			return true;
		}
		}
	}

	public void Method11939_aA()
	{
		if (State.Method6804_B("loft_news"))
		{
			State.Method6805_A("loft_news_seen");
		}
		if (State.Method6804_B("resto_news"))
		{
			State.Method6805_A("resto_news_seen");
		}
	}

	private void Method11940_aa()
	{
		if (State.Level >= (Type1082_a.Method10208_c("lantai2")?.UnlockLevel ?? 99) && !State.Method6804_B("loft_news"))
		{
			State.Method6805_A("loft_news");
			State.Method6805_A("loft_news_seen");
		}
	}

	private void Method11941_aB()
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("lantai2");
		if (NewsOn && type1095_e != null && !State.Method6804_B("loft_news") && !State.Method6803_a("lantai2") && State.Level >= type1095_e.UnlockLevel && !InKios)
		{
			Method11699_A(new Type1276_K
			{
				field12662_A = "loft_news",
				field12663_a = Type870_c.Method6855_b("ADA YANG BARU"),
				field12664_B = Type870_c.Method6855_b("Toko bisa ditambah satu lantai"),
				field12666_A = Type1472_V.Kind.ArrowUp,
				field12665_b = Type870_c.Method6859_A("Ada yang baru di menu Upgrade, tab [b]Ekspansi[/b].\n\n[b]Renovasi Lantai Atas[/b] ({0}) memasang tangga di ruang bengkel. Tukang butuh {1} hari.\n\nDi atas ada kamar Mas Raka, yang kamu isi sendiri: kasur, lemari, karpet, gorden.", Type1077_y.Method10139_A(Method12362_c(type1095_e)), Diff.LoftBuildDays)
			}.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
			{
				State.Method6805_A("loft_news");
				return (string)null;
			}));
		}
	}

	private void Method11942_ab()
	{
		if (LoftBought)
		{
			if (LoftBuilding)
			{
				string text = ((Diff.LoftNoise < 1f) ? (" " + Type870_c.Method6855_b("Pelanggan agak terganggu bisingnya.")) : "");
				Type814_X.Method6302_A(Type870_c.Method6859_A("Tukang masih mengerjakan lantai atas: {0} hari lagi.", LoftDaysLeft) + text);
			}
			else if (State.Day == Lf.ReadyDay)
			{
				Type814_X.Method6319_C();
			}
			Method11970_ac();
		}
	}

	public int Method11953_R(string P_0)
	{
		if (Lf == null || P_0 == null)
		{
			return 0;
		}
		return Lf.OldParts.GetValueOrDefault(P_0);
	}

	public long Method11958_A(Type1160_T P_0, int P_1)
	{
		if (P_0 != null)
		{
			return Method12361_A(Method12192_a((long)((double)P_0.Price * (double)Type1161_t.field11854_A[Math.Clamp(P_1, 0, 2)]), 5000L), Diff.PriceMul, 5000L);
		}
		return 0L;
	}

	public long Method11959_r(string P_0)
	{
		return Method12361_A(Type1161_t.Method11172_b(P_0), Diff.PriceMul, 5000L);
	}

	public long Method11960_A(string P_0, int P_1, int P_2, int P_3)
	{
		Type1160_T type1160_T = Type1161_t.Method11169_A(P_0);
		if (type1160_T == null)
		{
			return 0L;
		}
		return Method12361_A(Method12192_a((long)((double)type1160_T.Price * (1.5 + 1.5 * (double)Math.Clamp(P_3, 0, 100) / 100.0) * (0.6 + 0.4 * (double)Math.Clamp(P_2, 0, 100) / 100.0) * (double)Type1161_t.field11855_a[Math.Clamp(P_1, 0, 2)]), 5000L), Diff.PriceMul, 5000L);
	}

	private int Method11961_aC()
	{
		return ++Lf.ItemSeq;
	}

	public string Method11962_A(Type1160_T P_0)
	{
		string text = Type1161_t.Method11176_A(P_0);
		if (text == null || Method12177_ad(text))
		{
			return null;
		}
		return text;
	}

	private string Method11963_b(Type1095_e P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		int num = Array.IndexOf(Type1161_t.field11845_A, P_0.Id);
		if ((num >= 0 || P_0.Id == "k_lemaripart" || P_0.Id == "k_lampuproyek") && !State.Method6803_a("k_mejaproyek"))
		{
			return Type870_c.Method6855_b("Butuh Meja Proyek");
		}
		if (num > 0 && !State.Method6803_a(Type1161_t.field11845_A[num - 1]))
		{
			return Type870_c.Method6855_b("Butuh rak pajang sebelumnya");
		}
		if (P_0.Id == "k_klub")
		{
			if (!State.Method6803_a("k_mejaproyek"))
			{
				return Type870_c.Method6855_b("Butuh Meja Proyek");
			}
			if (!State.Method6803_a(Type1161_t.field11845_A[0]))
			{
				return Type870_c.Method6855_b("Butuh Rak Pajang");
			}
		}
		if (P_0.Id == "k_papankoleksi")
		{
			if (!State.Method6803_a("k_mejaproyek"))
			{
				return Type870_c.Method6855_b("Butuh Meja Proyek");
			}
			if (!State.Method6803_a("k_klub"))
			{
				return Type870_c.Method6859_A("Butuh Keanggotaan {0}", "Klub Antika");
			}
		}
		return null;
	}

	public bool Method11964_a(Type1307_T P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == null || !Junk.Contains(P_0))
		{
			P_1 = Type870_c.Method6855_b("Barangnya tidak ada di rak");
			return false;
		}
		Type1160_T type1160_T = Type1161_t.Method11169_A(P_0.DefId);
		if (type1160_T != null && type1160_T.Donor <= 0)
		{
			P_1 = Type870_c.Method6855_b("Tidak ada part lawas di dalamnya");
			return false;
		}
		if (OldPartCount >= OldPartCap)
		{
			P_1 = Type870_c.Method6855_b("Tempat part lawas penuh");
			return false;
		}
		return true;
	}

	public List<string> Method11965_a(Type1307_T P_0)
	{
		Type1160_T type1160_T = Type1161_t.Method11169_A(P_0?.DefId);
		if (type1160_T == null)
		{
			return new List<string>();
		}
		HashSet<string> field12443_A = (from text in P_0.Layers
			select Type1161_t.Method11170_a(text)?.Kind into text
			where text != null
			select text).ToHashSet();
		Random field12444_A = new Random(P_0.Seed * 48271 + 11);
		return (from text in Type1161_t.field11859_B
			where !field12443_A.Contains(text)
			orderby field12444_A.Next()
			select text).Take(type1160_T.Donor).ToList();
	}

	public List<string> Method11966_B(Type1307_T P_0)
	{
		List<string> list = new List<string>();
		if (!Method11964_a(P_0, out var _))
		{
			return list;
		}
		foreach (string item in Method11965_a(P_0))
		{
			if (OldPartCount >= OldPartCap)
			{
				break;
			}
			Lf.OldParts[item] = Method11953_R(item) + 1;
			list.Add(item);
		}
		Lf.Junk.Remove(P_0);
		Type841_x.Audio?.Method561_A("junk_strip", -6f);
		Type814_X.Method6322_c();
		return list;
	}

	public bool Method11967_b(string P_0, out string P_1)
	{
		P_1 = null;
		if (!HasProjectDesk)
		{
			P_1 = Type870_c.Method6855_b("Butuh Meja Proyek");
			return false;
		}
		if (!OldPartsByCourier)
		{
			P_1 = Type870_c.Method6855_b("Tidak ada yang menjual part lawas. Ambil dari rongsokan lain.");
			return false;
		}
		if (Array.IndexOf(Type1161_t.field11859_B, P_0) < 0)
		{
			P_1 = "";
			return false;
		}
		if (OldPartsFull)
		{
			P_1 = Type870_c.Method6855_b("Tempat part lawas penuh");
			return false;
		}
		if (State.Money < Method11959_r(P_0))
		{
			P_1 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method11969_S(string P_0)
	{
		if (!Method11967_b(P_0, out var _))
		{
			return false;
		}
		long num = Method11959_r(P_0);
		State.Today.RestoCost += num;
		Method12189_b(-num, Type870_c.Method6855_b("Part lawas"));
		Lf.Orders.Add(new Type1310_u
		{
			Kind = P_0,
			Day = State.Day + Math.Max(1, OldPartDays)
		});
		Type814_X.Method6322_c();
		return true;
	}

	private void Method11970_ac()
	{
		if (Lf == null)
		{
			return;
		}
		List<Type1310_u> list = Lf.Orders.Where((Type1310_u P_0) => P_0.Day <= State.Day).ToList();
		if (list.Count > 0)
		{
			foreach (Type1310_u item in list)
			{
				Lf.OldParts[item.Kind] = Method11953_R(item.Kind) + 1;
				Lf.Orders.Remove(item);
			}
			Type814_X.Method6302_A(Type870_c.Method6859_A("Part lawas pesananmu datang: {0}.", string.Join(", ", list.Select((Type1310_u P_0) => Type870_c.Method6855_b(Type1161_t.Method11171_B(P_0.Kind))))));
			Type814_X.Method6322_c();
		}
		Method11914_Y();
		Method11868_U();
	}

	public bool Method11971_B(Type1307_T P_0, out string P_1)
	{
		P_1 = null;
		if (!HasProjectDesk)
		{
			P_1 = Type870_c.Method6855_b("Butuh Meja Proyek");
			return false;
		}
		if (P_0 == null || !Junk.Contains(P_0))
		{
			P_1 = Type870_c.Method6855_b("Barangnya tidak ada di rak");
			return false;
		}
		if (Project != null)
		{
			P_1 = (Project.Done ? Type870_c.Method6855_b("Barang yang sudah jadi masih di meja") : Type870_c.Method6855_b("Masih ada proyek di meja"));
			return false;
		}
		string text = Method11962_A(Type1161_t.Method11169_A(P_0.DefId));
		if (text != null)
		{
			P_1 = ((text == "gulung") ? Type870_c.Method6855_b("Butuh alat gulung dinamo") : Type870_c.Method6855_b("Butuh osiloskop"));
			return false;
		}
		return true;
	}

	public bool Method11972_b(Type1307_T P_0)
	{
		if (!Method11971_B(P_0, out var _))
		{
			return false;
		}
		Lf.Junk.Remove(P_0);
		Lf.Project = new Type1308_t
		{
			Item = P_0,
			Parts = P_0.Layers.Select((string text2) => 0).ToList()
		};
		Type841_x.Audio?.Method561_A("box_drop", -6f);
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method11977_d(bool P_0)
	{
		if (Project == null || Project.Done)
		{
			return false;
		}
		if (P_0 && Method11953_R(ProjectPartKind) <= 0)
		{
			return false;
		}
		Project.UseOld = P_0;
		Type814_X.Method6322_c();
		return true;
	}

	public string Method11978_f(int P_0)
	{
		Type1087_B[] projectSteps = ProjectSteps;
		if (P_0 < 0 || P_0 >= projectSteps.Length)
		{
			return null;
		}
		Type1087_B type1087_B = projectSteps[P_0];
		if (type1087_B.Kind == StepKind.Install && Project.UseOld && Method11953_R(type1087_B.Target) > 0)
		{
			return null;
		}
		return type1087_B.Part;
	}

	public void Method11979_A(int P_0, float P_1)
	{
		Type1308_t project = Project;
		Type1087_B[] projectSteps = ProjectSteps;
		if (project == null || project.Done || P_0 < 0 || P_0 >= projectSteps.Length)
		{
			return;
		}
		while (project.StepScores.Count <= P_0)
		{
			project.StepScores.Add(0f);
		}
		project.StepScores[P_0] = Math.Clamp(P_1, 0f, 1f);
		Type1087_B type1087_B = projectSteps[P_0];
		int num = Type1082_a.Method10218_A(project.Item.Layers, P_0);
		if (type1087_B.Kind == StepKind.Install && num >= 0 && project.Parts[num] == 0)
		{
			if (project.UseOld && Method11953_R(type1087_B.Target) > 0)
			{
				Lf.OldParts[type1087_B.Target] = Method11953_R(type1087_B.Target) - 1;
				project.Parts[num] = 2;
			}
			else
			{
				project.Parts[num] = 1;
				project.Asli = Math.Max(40, project.Asli - 15);
			}
			project.UseOld = false;
		}
		if (type1087_B.Kind == StepKind.Power)
		{
			project.Tests++;
		}
		project.StepIndex = Math.Max(project.StepIndex, P_0 + 1);
		if (project.StepIndex >= projectSteps.Length)
		{
			Method11980_aD();
		}
		Type814_X.Method6322_c();
	}

	private void Method11980_aD()
	{
		Type1308_t project = Project;
		Type1087_B[] projectSteps = ProjectSteps;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < projectSteps.Length; i++)
		{
			num += project.StepScores.ElementAtOrDefault(i) * projectSteps[i].Weight;
			num2 += projectSteps[i].Weight;
		}
		project.Fungsi = ((!(num2 <= 0f)) ? ((int)Math.Round(Math.Clamp(num / num2, 0f, 1f) * 100f)) : 0);
		project.Done = true;
		Lf.Restored++;
		Method11898_A(project.Item.DefId, false, project.Fungsi, project.Asli);
		if (!DisplayFull)
		{
			Method11982_E(false);
		}
	}

	private int Method11981_ad()
	{
		int field12450_A;
		for (field12450_A = 0; field12450_A < DisplayCap; field12450_A++)
		{
			if (Shelf.All((Type1309_U P_0) => P_0.Slot != field12450_A))
			{
				return field12450_A;
			}
		}
		return -1;
	}

	public bool Method11982_E(bool P_0 = true)
	{
		Type1308_t project = Project;
		int num = ((project != null && project.Done) ? Method11981_ad() : (-1));
		if (num < 0)
		{
			return false;
		}
		Lf.Shelf.Add(new Type1309_U
		{
			No = project.Item.No,
			DefId = project.Item.DefId,
			Cond = project.Item.Cond,
			Fungsi = project.Fungsi,
			Asli = project.Asli,
			Day = State.Day,
			Slot = num,
			Full = project.Full
		});
		Lf.Project = null;
		if (P_0)
		{
			Type841_x.Audio?.Method561_A("device_place", -8f);
		}
		Type814_X.Method6322_c();
		return true;
	}

	public long Method11984_C(Type1309_U P_0)
	{
		if (P_0 != null)
		{
			return Method11960_A(P_0.DefId, P_0.Cond, P_0.Fungsi, P_0.Asli);
		}
		return 0L;
	}

	private void Method11985_a(long P_0, string P_1 = null)
	{
		State.Today.RestoSales += P_0;
		Method12189_b(P_0, P_1 ?? Type870_c.Method6855_b("Jual barang restorasi"));
		Type841_x.Audio?.Method561_A("cash_register", -4f);
		Type814_X.Method6322_c();
	}

	public bool Method11986_aE()
	{
		Type1308_t project = Project;
		if (project == null || !project.Done)
		{
			return false;
		}
		long projectLoakPrice = ProjectLoakPrice;
		Lf.Project = null;
		Method11985_a(projectLoakPrice);
		return true;
	}

	public bool Method11987_c(Type1309_U P_0)
	{
		if (P_0 == null || Lf == null || !Lf.Shelf.Contains(P_0))
		{
			return false;
		}
		long num = Method11856_A(P_0);
		Lf.Shelf.Remove(P_0);
		Method11985_a(num);
		return true;
	}

	public bool Method11988_D(Type1309_U P_0)
	{
		if (P_0 == null || !Shelf.Contains(P_0))
		{
			return false;
		}
		P_0.On = !P_0.On;
		Type841_x.Audio?.Method561_A("ui_click", -3f, P_0.On ? 0.75f : 0.6f);
		Type814_X.Method6322_c();
		return true;
	}

	private void Method11990_ae()
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("k_mejaproyek");
		if (NewsOn && type1095_e != null && !State.Method6804_B("resto_news") && LoftReady && !State.Method6803_a("k_mejaproyek"))
		{
			Method11699_A(new Type1276_K
			{
				field12662_A = "resto_news",
				field12663_a = Type870_c.Method6855_b("ADA YANG BARU"),
				field12664_B = Type870_c.Method6855_b("Ruang kerja di lantai atas bisa dipakai"),
				field12666_A = Type1472_V.Kind.Wrench,
				field12665_b = Type870_c.Method6859_A("Ada yang baru di menu Upgrade, tab [b]Ekspansi[/b].\n\n[b]Meja Proyek[/b] ({0}) berdiri di ruang kosong sebelah kamarmu. Sejak meja itu ada, [b]pak loak[/b] mampir tiap beberapa hari membawa radio dan TV lawas.\n\nBarang itu kamu perbaiki sendiri, tanpa pelanggan dan tanpa tenggat, lalu dipajang atau dijual.", Type1077_y.Method10139_A(Method12362_c(type1095_e)))
			}.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
			{
				State.Method6805_A("resto_news");
				return (string)null;
			}));
		}
	}

	public bool Method11994_aF()
	{
		if (!DayActive || NightActive || Ot.Active || !NightWork)
		{
			return false;
		}
		Lf.NightDay = State.Day;
		Method12169_G(false);
		Method12285_az();
		Type814_X.Method6322_c();
		return true;
	}

	public Type863_A Method11997_af()
	{
		Type1308_t project = Project;
		if (project != null)
		{
			Type1160_T type1160_T = Type1161_t.Method11169_A(project.Item.DefId);
			if (type1160_T != null)
			{
				if (field12278_A == null || field12278_A.Resto != project)
				{
					field12278_A = new Type863_A
					{
						Resto = project,
						No = project.Item.No,
						DeviceId = type1160_T.DeviceId,
						FaultId = "resto_" + type1160_T.Id,
						Seed = project.Item.Seed,
						State = TicketState.InRepair,
						Diagnosed = true,
						DueDay = int.MaxValue,
						SlotIndex = -1,
						Complaint = ""
					};
				}
				Method11998_e(field12278_A);
				return field12278_A;
			}
		}
		return null;
	}

	private static void Method11998_e(Type863_A P_0)
	{
		Type1308_t resto = P_0.Resto;
		P_0.StepIndex = resto.StepIndex;
		P_0.StepScores = new List<float>(resto.StepScores);
	}

	public bool Method11999_a(out string P_0)
	{
		P_0 = null;
		if (!HasProjectDesk)
		{
			P_0 = Type870_c.Method6855_b("Butuh Meja Proyek");
			return false;
		}
		if (Project == null)
		{
			P_0 = Type870_c.Method6855_b("Belum ada proyek di meja. Pilih rongsokan dari rak dulu.");
			return false;
		}
		if (Project.Done)
		{
			P_0 = Type870_c.Method6855_b("Barang yang sudah jadi masih di meja");
			return false;
		}
		if (!DayActive)
		{
			P_0 = "";
			return false;
		}
		if (ProjectTorn)
		{
			return true;
		}
		Type863_A type863_A = Method11997_af();
		if (type863_A == null)
		{
			P_0 = "";
			return false;
		}
		Type1093_E type1093_E = Method12178_n(type863_A);
		if (type1093_E != null)
		{
			P_0 = Type870_c.Method6859_A("Butuh {0}: toko belum punya. Beli di menu Upgrade, tab Alat.", Method12180_A(type1093_E));
			return false;
		}
		if (OutageNow && Method11753_d(type863_A))
		{
			P_0 = Type870_c.Method6859_A("Listrik padam sampai {0}: solder dan heat gun tidak bisa dipakai.", Type1077_y.Method10143_A(State.Conflict.OutageUntil));
			return false;
		}
		return true;
	}

	public void Method12000_e(bool P_0)
	{
		ProjectOpen = P_0 && Project != null;
	}

	public void Method12001_A(Type863_A P_0, int P_1, float P_2)
	{
		if (P_0?.Resto != null)
		{
			if (P_0.Resto == Project)
			{
				Method11979_A(P_1, P_2);
			}
			Method11998_e(P_0);
		}
	}

	public static int Method12002_A(Type1308_t P_0)
	{
		if (P_0 == null)
		{
			return -1;
		}
		if (P_0.Done)
		{
			return P_0.Fungsi;
		}
		if (P_0.Tear != null)
		{
			return Type1191_Z.Method11436_A(P_0, Type841_x.Sim?.TearForgives ?? false);
		}
		Type1087_B[] array = Type1082_a.Method10217_A(P_0.Item.Layers);
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < Math.Min(P_0.StepIndex, array.Length); i++)
		{
			num += P_0.StepScores.ElementAtOrDefault(i) * array[i].Weight;
			num2 += array[i].Weight;
		}
		if (!(num2 <= 0f))
		{
			return (int)Math.Round(Math.Clamp(num / num2, 0f, 1f) * 100f);
		}
		return -1;
	}

	public static int Method12003_a(Type1308_t P_0)
	{
		if (P_0 != null)
		{
			return Math.Min(15, Math.Max(0, P_0.Asli - 40));
		}
		return 0;
	}

	public static int Method12004_A(Type1308_t P_0, int P_1)
	{
		if (P_0 == null)
		{
			return -1;
		}
		int num = Type1082_a.Method10218_A(P_0.Item.Layers, P_1);
		if (num < 0 || num + 1 >= P_0.Item.Layers.Count)
		{
			return -1;
		}
		return num + 1;
	}

	public static string Method12005_a(Type1308_t P_0, int P_1)
	{
		int num = Method12004_A(P_0, P_1);
		if (num >= 0)
		{
			return Type870_c.Method6855_b(Type1161_t.Method11173_A(Type1161_t.Method11169_A(P_0.Item.DefId), Type1161_t.Method11170_a(P_0.Item.Layers[num])));
		}
		return Type870_c.Method6855_b("Menyala dan bekerja normal.");
	}

	public int Method12006_B(Type1308_t P_0)
	{
		if (P_0 != null && Project == P_0)
		{
			if (DisplayCap > 0)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public Type1190_y Method12010_aG()
	{
		Type1308_t project = Project;
		if (!Type1191_Z.Method11425_a(project))
		{
			return null;
		}
		Type1308_t type1308_t = project;
		if (type1308_t.Tear == null)
		{
			Type1190_y obj = new Type1190_y
			{
				Charged = (Type1191_Z.Method11424_A(project)?.Discharge != null)
			};
			Type1190_y type1190_y = obj;
			type1308_t.Tear = obj;
		}
		project.Tear.Method11420_A();
		return project.Tear;
	}

	private static string Method12013_A(Type1185_x P_0)
	{
		if (P_0 != null)
		{
			return Type870_c.Method6855_b(P_0.Name);
		}
		return "";
	}

	public bool Method12014_s(string P_0)
	{
		if (Tr != null)
		{
			return Tr.Off.Contains(P_0);
		}
		return false;
	}

	public bool Method12015_T(string P_0)
	{
		if (Tr != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null)
			{
				return type1185_x.Under.All(Tr.Off.Contains);
			}
		}
		return false;
	}

	public int Method12016_t(string P_0)
	{
		return Tr?.Seats.GetValueOrDefault(P_0) ?? 0;
	}

	public bool Method12017_U(string P_0)
	{
		if (Tr != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null && type1185_x.Kind == TearKind.Socket)
			{
				if (Method12016_t(P_0) == 0)
				{
					return Type1191_Z.Method11426_A(Project, type1185_x.Layer) != P_0;
				}
				return true;
			}
		}
		return false;
	}

	public bool Method12018_C(string P_0, out string P_1)
	{
		P_1 = null;
		Type1190_y field12451_A = Tr;
		if (field12451_A != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null && !type1185_x.Stays && !field12451_A.Off.Contains(P_0))
			{
				string text = type1185_x.Under.FirstOrDefault((string item) => !field12451_A.Off.Contains(item));
				if (text != null)
				{
					P_1 = Type870_c.Method6859_A("{0} masih menahannya.", Method12013_A(TrDef.Method11380_A(text)));
					return false;
				}
				if (type1185_x.Kind == TearKind.Socket)
				{
					if (Method12016_t(P_0) != 0)
					{
						P_1 = Type870_c.Method6855_b("Part pengganti sudah terpasang.");
						return false;
					}
					if (TearForgives && Type1191_Z.Method11426_A(Project, type1185_x.Layer) != P_0)
					{
						P_1 = Type870_c.Method6855_b("Yang ini masih bagus.");
						return false;
					}
					if (type1185_x.Legs > 0 && !field12451_A.Loose.Contains(P_0))
					{
						P_1 = Type870_c.Method6855_b(TrDef.LegsSay);
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public bool Method12019_u(string P_0)
	{
		if (!Method12018_C(P_0, out var _))
		{
			return false;
		}
		Tr.Off.Add(P_0);
		if (!Tr.Ever.Contains(P_0))
		{
			Tr.Ever.Add(P_0);
		}
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method12020_c(string P_0, out string P_1)
	{
		P_1 = null;
		Type1190_y field12452_A = Tr;
		if (field12452_A == null || TrDef?.Method11380_A(P_0) == null || !field12452_A.Off.Contains(P_0))
		{
			return false;
		}
		Type1185_x type1185_x = TrDef.Method11381_a(P_0).FirstOrDefault((Type1185_x type1185_x3) => !type1185_x3.Stays && field12452_A.Off.Contains(type1185_x3.Node));
		if (type1185_x != null)
		{
			P_1 = Type870_c.Method6859_A("{0} belum terpasang.", Method12013_A(type1185_x));
			return false;
		}
		Type1185_x type1185_x2 = TrDef.Method11381_a(P_0).FirstOrDefault((Type1185_x type1185_x3) => type1185_x3.Legs > 0 && field12452_A.Loose.Contains(type1185_x3.Node));
		if (type1185_x2 != null)
		{
			P_1 = Type870_c.Method6859_A("Kaki {0} belum disolder.", Method12013_A(type1185_x2));
			return false;
		}
		return true;
	}

	public bool Method12021_V(string P_0)
	{
		if (!Method12020_c(P_0, out var _))
		{
			return false;
		}
		Tr.Off.Remove(P_0);
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method12022_A(string P_0, bool P_1, out string P_2)
	{
		P_2 = null;
		Type1190_y tr = Tr;
		if (tr != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null && type1185_x.Kind == TearKind.Socket && tr.Off.Contains(P_0))
			{
				if (TearHints >= 1 && Type1191_Z.Method11426_A(Project, type1185_x.Layer) != P_0)
				{
					P_2 = Type870_c.Method6855_b("Yang ini masih bagus. Pasang lagi yang lama.");
					return false;
				}
				if (P_1 ? (Method11953_R(type1185_x.Swap) <= 0) : (State.Method6802_A(type1185_x.Part) <= 0))
				{
					P_2 = (P_1 ? Type870_c.Method6855_b("Tidak ada part lawas untuk ini.") : Type870_c.Method6855_b("Stok part ini habis."));
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public bool Method12023_A(string P_0, bool P_1, float P_2)
	{
		if (!Method12022_A(P_0, P_1, out var _))
		{
			return false;
		}
		Type1308_t project = Project;
		Type1190_y tear = project.Tear;
		Type1185_x type1185_x = TrDef.Method11380_A(P_0);
		if (P_1)
		{
			Lf.OldParts[type1185_x.Swap] = Method11953_R(type1185_x.Swap) - 1;
		}
		else
		{
			Method12244_A(type1185_x.Part);
		}
		tear.Off.Remove(P_0);
		tear.Seats[P_0] = ((!P_1) ? 1 : 2);
		bool num = Type1191_Z.Method11426_A(project, type1185_x.Layer) == P_0;
		if (!P_1)
		{
			project.Asli = Math.Max(40, project.Asli - 15);
		}
		if (num)
		{
			int num2 = project.Item.Layers.IndexOf(type1185_x.Layer);
			while (project.Parts.Count <= num2)
			{
				project.Parts.Add(0);
			}
			project.Parts[num2] = ((!P_1) ? 1 : 2);
			if (type1185_x.Legs > 0)
			{
				tear.Drop[P_0] = Math.Clamp(P_2, 0f, 1f);
			}
			else
			{
				Method12024_B(type1185_x.Layer, P_2);
			}
		}
		else if (!P_1)
		{
			tear.Wrong++;
		}
		Type814_X.Method6322_c();
		return true;
	}

	private void Method12024_B(string P_0, float P_1)
	{
		Type1190_y tr = Tr;
		if (!tr.Fixed.Contains(P_0))
		{
			tr.Fixed.Add(P_0);
			tr.Scores.Add(Math.Clamp(P_1, 0f, 1f));
			tr.Works = false;
		}
	}

	public void Method12025_A(string P_0, float P_1, float P_2)
	{
		if (Tr != null)
		{
			Tr.Rub[P_0] = Math.Clamp(P_1, 0f, 1f);
			Tr.Over[P_0] = Math.Clamp(P_2, 0f, 1f);
		}
	}

	public bool Method12026_b(string P_0, float P_1)
	{
		Type1308_t project = Project;
		if (project?.Tear == null || !project.Item.Layers.Contains(P_0) || project.Tear.Fixed.Contains(P_0))
		{
			return false;
		}
		Method12024_B(P_0, P_1);
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method12027_v(string P_0)
	{
		if (Tr != null)
		{
			return Tr.Fixed.Contains(P_0);
		}
		return false;
	}

	public bool Method12029_W(string P_0)
	{
		if (TearCharged)
		{
			return Type1191_Z.Method11435_a(TrDef, P_0);
		}
		return false;
	}

	public TearShock Method12030_D(string P_0, out string P_1)
	{
		P_1 = null;
		if (!Method12029_W(P_0))
		{
			return TearShock.None;
		}
		if (TearForgives)
		{
			P_1 = Type870_c.Method6855_b("Awas, tabungnya masih bermuatan! Ketuk kop anoda dulu untuk membuang muatannya.");
			return TearShock.Refused;
		}
		Tr.Zaps++;
		Tr.Charged = false;
		P_1 = ((TearHints >= 1) ? Type870_c.Method6859_A("Kesetrum! Tabungnya masih menyimpan muatan. Fungsi -{0}.", (Tr.Zaps <= 3) ? 5 : 0) : Type870_c.Method6855_b("Kesetrum! Tabungnya masih menyimpan muatan."));
		Type814_X.Method6322_c();
		return TearShock.Zapped;
	}

	public bool Method12031_ag()
	{
		if (!TearCharged || !Method12015_T(TrDef.Discharge))
		{
			return false;
		}
		Tr.Charged = false;
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method12032_w(string P_0)
	{
		if (Tr != null)
		{
			return Tr.Loose.Contains(P_0);
		}
		return false;
	}

	public int Method12033_d(string P_0, out string P_1)
	{
		P_1 = null;
		Type1190_y tr = Tr;
		if (tr != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null && type1185_x.Kind == TearKind.Socket && type1185_x.Legs > 0 && !tr.Off.Contains(P_0) && Method12015_T(P_0))
			{
				if (tr.Loose.Contains(P_0))
				{
					return 2;
				}
				if (Method12016_t(P_0) != 0)
				{
					P_1 = Type870_c.Method6855_b("Part pengganti sudah tersolder.");
					return 0;
				}
				if (TearForgives && Type1191_Z.Method11426_A(Project, type1185_x.Layer) != P_0)
				{
					P_1 = Type870_c.Method6855_b("Yang ini masih bagus.");
					return 0;
				}
				return 1;
			}
		}
		return 0;
	}

	public bool Method12034_C(string P_0, float P_1)
	{
		string text;
		int num = Method12033_d(P_0, out text);
		if (num == 0)
		{
			return false;
		}
		Type1190_y tr = Tr;
		Type1185_x type1185_x = TrDef.Method11380_A(P_0);
		P_1 = Math.Clamp(P_1, 0f, 1f);
		if (num == 1)
		{
			tr.Loose.Add(P_0);
			tr.Melt[P_0] = P_1;
			tr.Works = false;
		}
		else
		{
			tr.Loose.Remove(P_0);
			if (tr.Drop.Remove(P_0, out var value))
			{
				Method12024_B(type1185_x.Layer, (value + tr.Melt.GetValueOrDefault(P_0, 1f) + P_1) / 3f);
			}
		}
		Type814_X.Method6322_c();
		return true;
	}

	public bool Method12035_X(string P_0)
	{
		if (Tr != null)
		{
			return Tr.Probed.Contains(P_0);
		}
		return false;
	}

	public Type1313_W Method12036_A(string P_0, bool P_1 = true)
	{
		Type1308_t project = Project;
		if (Tr != null)
		{
			Type1185_x type1185_x = TrDef?.Method11380_A(P_0);
			if (type1185_x != null && Type1191_Z.Method11434_A(type1185_x) && !Tr.Off.Contains(P_0) && Method12015_T(P_0))
			{
				if (!Method12037_B(out var text))
				{
					return new Type1313_W(false, false, 0f, false, text);
				}
				if (project.Item.Layers.Contains("sekring") && !Tr.Fixed.Contains("sekring"))
				{
					return new Type1313_W(true, true, 0f, false, null);
				}
				if (P_1)
				{
					int num;
					if (TrDef.Discharge != null)
					{
						num = ((!Tr.Charged) ? 1 : 0);
						if (num != 0)
						{
							Tr.Charged = true;
						}
					}
					else
					{
						num = 0;
					}
					bool flag = !Tr.Probed.Contains(P_0);
					if (flag)
					{
						Tr.Probed.Add(P_0);
					}
					if (((uint)num | (flag ? 1u : 0u)) != 0)
					{
						Type814_X.Method6322_c();
					}
				}
				bool flag2 = !Method12017_U(P_0);
				float num2 = (flag2 ? (0.26f + 0.6f * Math.Clamp(Diff.ScopeSeverity, 0f, 1f)) : ((Method12016_t(P_0) == 0) ? ((TearHints >= 1) ? 0.09f : (0.08f + 0.16f * (float)new Random(project.Item.Seed * 31 + P_0.Sum((char result) => result)).NextDouble())) : 0.06f));
				return new Type1313_W(true, false, num2, flag2, null);
			}
		}
		return default(Type1313_W);
	}

	public bool Method12037_B(out string P_0)
	{
		P_0 = null;
		if (Tr == null)
		{
			return false;
		}
		Type1185_x type1185_x = TrDef.Parts.FirstOrDefault((Type1185_x type1185_x3) => type1185_x3.Power && Tr.Off.Contains(type1185_x3.Node));
		if (type1185_x != null)
		{
			P_0 = Type870_c.Method6859_A("Belum bisa dinyalakan: {0} belum terpasang.", Method12013_A(type1185_x));
			return false;
		}
		Type1185_x type1185_x2 = TrDef.Parts.FirstOrDefault((Type1185_x type1185_x3) => type1185_x3.Legs > 0 && Tr.Loose.Contains(type1185_x3.Node));
		if (type1185_x2 != null)
		{
			P_0 = Type870_c.Method6859_A("Belum bisa dinyalakan: kaki {0} belum disolder.", Method12013_A(type1185_x2));
			return false;
		}
		return true;
	}

	public Type1312_v Method12038_aH()
	{
		Type1308_t project = Project;
		if (!Method12037_B(out var text))
		{
			return new Type1312_v(false, false, text ?? "", null);
		}
		project.Tests++;
		int num = Type1191_Z.Method11431_C(project);
		project.Tear.Works = num < 0;
		if (TrDef.Discharge != null && (num < 0 || !(project.Item.Layers[num] == "sekring")))
		{
			project.Tear.Charged = true;
		}
		Type814_X.Method6322_c();
		return new Type1312_v(true, num < 0, ProjectSymptom, (num < 0) ? null : project.Item.Layers[num]);
	}

	public bool Method12039_b(out string P_0)
	{
		P_0 = null;
		if (Tr == null)
		{
			return false;
		}
		if (!Tr.Works)
		{
			P_0 = Type870_c.Method6855_b("Tes Nyala dulu sampai barangnya bekerja normal.");
			return false;
		}
		if (Tr.Off.Count > 0)
		{
			P_0 = Type870_c.Method6859_A("Masih ada {0} bagian di baki. Pasang semuanya lagi.", Tr.Off.Count);
			return false;
		}
		return true;
	}

	public bool Method12040_ah()
	{
		if (!Method12039_b(out var _))
		{
			return false;
		}
		Type1308_t project = Project;
		project.Fungsi = Type1191_Z.Method11436_A(project, TearForgives, true);
		project.Done = true;
		Lf.Restored++;
		Method11898_A(project.Item.DefId, false, project.Fungsi, project.Asli);
		if (!DisplayFull)
		{
			Method11982_E(false);
		}
		Type814_X.Method6322_c();
		return true;
	}

	public (string What, string Node) Method12041_aI()
	{
		(string, string) result = Method12042_ai();
		bool flag = result.Item2 != null;
		if (flag)
		{
			bool flag2;
			switch (result.Item1)
			{
			case "take":
			case "put":
			case "swap":
			case "rub":
			case "joint":
			case "sweep":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		if (flag && Method12029_W(result.Item2))
		{
			return (What: "discharge", Node: TrDef.Discharge);
		}
		return result;
	}

	private (string What, string Node) Method12042_ai()
	{
		Type1308_t project = Project;
		Type1190_y field12453_A = Tr;
		Type1186_Y trDef = TrDef;
		if (field12453_A == null || trDef == null)
		{
			return (What: null, Node: null);
		}
		int num = Type1191_Z.Method11431_C(project);
		string text3;
		string text8;
		if (num >= 0)
		{
			string text = project.Item.Layers[num];
			foreach (string item in Type1191_Z.Method11427_a(project, text))
			{
				Type1185_x type1185_x = trDef.Method11380_A(item);
				HashSet<string> field12458_A = Type1191_Z.Method11428_A(trDef, item);
				string text2 = (from P_0 in trDef.Parts
					where field12458_A.Contains(P_0.Node) && !field12453_A.Off.Contains(P_0.Node)
					select P_0.Node).FirstOrDefault((string P_0) => Method12018_C(P_0, out text8));
				if (text2 != null)
				{
					return (What: "take", Node: text2);
				}
				if (Type1191_Z.Method11434_A(type1185_x) && !field12453_A.Off.Contains(item) && !field12453_A.Probed.Contains(item) && Method12177_ad("osiloskop"))
				{
					if (Method12037_B(out text3))
					{
						return (What: "scope", Node: item);
					}
					string text4 = (from P_0 in trDef.Parts
						where P_0.Power && field12453_A.Off.Contains(P_0.Node)
						select P_0.Node).FirstOrDefault((string P_0) => Method12020_c(P_0, out text8));
					if (text4 != null)
					{
						return (What: "put", Node: text4);
					}
				}
				if (type1185_x.Kind == TearKind.Socket && type1185_x.Legs > 0 && !field12453_A.Off.Contains(item) && ((Method12016_t(item) != 0) ? field12453_A.Loose.Contains(item) : (!field12453_A.Loose.Contains(item))))
				{
					return (What: "sweep", Node: item);
				}
				if (type1185_x.Kind == TearKind.Socket)
				{
					return field12453_A.Off.Contains(item) ? (What: "swap", Node: item) : (What: "take", Node: item);
				}
				if (type1185_x.Kind == TearKind.Rub && field12453_A.Rub.GetValueOrDefault(item) < 1f)
				{
					return (What: "rub", Node: item);
				}
				if (type1185_x.Kind == TearKind.Joint)
				{
					return (What: "joint", Node: item);
				}
			}
		}
		if (!field12453_A.Works)
		{
			string text5 = (from P_0 in trDef.Parts
				where P_0.Power && field12453_A.Off.Contains(P_0.Node)
				select P_0.Node).FirstOrDefault((string P_0) => Method12020_c(P_0, out text8));
			if (text5 != null)
			{
				return (What: "put", Node: text5);
			}
			string text6 = (from P_0 in trDef.Parts
				where P_0.Legs > 0 && field12453_A.Loose.Contains(P_0.Node) && !field12453_A.Off.Contains(P_0.Node)
				select P_0.Node).FirstOrDefault();
			if (text6 != null)
			{
				return (What: "sweep", Node: text6);
			}
			if (Method12037_B(out text3))
			{
				return (What: "test", Node: null);
			}
		}
		string text7 = field12453_A.Off.FirstOrDefault((string P_0) => Method12020_c(P_0, out text8));
		if (text7 != null)
		{
			return (What: "put", Node: text7);
		}
		if (!field12453_A.Works)
		{
			return (What: "test", Node: null);
		}
		return (What: "finish", Node: null);
	}

	public bool Method12045_C(out string P_0)
	{
		P_0 = null;
		if (!PcShopVisible)
		{
			P_0 = Type870_c.Method6855_b("Toko Komponen belum terbuka.");
			return false;
		}
		if (InKios)
		{
			P_0 = Type870_c.Method6855_b("Butuh ruko sebelah: merakit PC perlu meja bengkel.");
			return false;
		}
		if (!Method12177_ad("rakit"))
		{
			P_0 = Type870_c.Method6855_b("Butuh Set Rakit PC (menu Upgrade, tab Alat).");
			return false;
		}
		return true;
	}

	public bool Method12049_A(PcSlot P_0)
	{
		return Array.IndexOf(Diff.PcSlots, P_0) >= 0;
	}

	private float Method12050_A(int P_0, string P_1)
	{
		uint num = (uint)((State.Seed * 73856093) ^ (P_0 * 19349663));
		foreach (char c in P_1)
		{
			num = (num ^ c) * 16777619;
		}
		num ^= num >> 13;
		num *= 1540483477;
		num ^= num >> 15;
		return (float)(num & 0xFFFFFF) / 16777216f;
	}

	public long Method12051_A(Type1151_q P_0)
	{
		if (P_0 == null || P_0.Price <= 0)
		{
			return 0L;
		}
		float pcPriceSwing = Diff.PcPriceSwing;
		if (pcPriceSwing <= 0f)
		{
			return P_0.Price;
		}
		return Math.Max(5000L, Method12192_a((long)((float)P_0.Price * (1f + pcPriceSwing * (Method12050_A(State.Day, P_0.Id) * 2f - 1f))), 5000L));
	}

	public long Method12052_x(string P_0)
	{
		return Method12051_A(Type1152_R.Method11066_A(P_0));
	}

	public bool Method12053_a(Type1151_q P_0)
	{
		if (P_0 != null && P_0.Price > 0 && Diff.PcPriceSwing > 0f)
		{
			return Method12050_A(State.Day * 31 + 7, P_0.Id) < 0.08f;
		}
		return false;
	}

	public int Method12054_A(Type1151_q P_0, bool P_1)
	{
		if (P_0 == null || P_0.Price <= 0)
		{
			return 0;
		}
		int num = (P_1 ? (P_0.Inden ? 1 : 0) : ((!P_0.Inden) ? 1 : Math.Max(1, Diff.PcIndenDays)));
		if (P_1 && num == 0 && State.Minute > 840f)
		{
			num = 1;
		}
		return num;
	}

	private static List<string> Method12055_A(IEnumerable<string> P_0, IEnumerable<string> P_1)
	{
		List<string> list = P_1.ToList();
		List<string> list2 = new List<string>();
		foreach (string item in P_0)
		{
			if (!list.Remove(item))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public PcStage Method12056_F(Type863_A P_0)
	{
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w == null)
		{
			return PcStage.Ready;
		}
		if (type1316_w.Ordered.Count == 0)
		{
			return PcStage.Design;
		}
		if (Method12055_A(type1316_w.Parts.Method10884_a(), type1316_w.Have).Count != 0)
		{
			return PcStage.Ordered;
		}
		return PcStage.Ready;
	}

	public (int Have, int Total) Method12057_f(Type863_A P_0)
	{
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w == null)
		{
			return (Have: 0, Total: 0);
		}
		List<string> list = type1316_w.Parts.Method10884_a();
		return (Have: list.Count - Method12055_A(list, type1316_w.Have).Count, Total: list.Count);
	}

	public bool Method12058_G(Type863_A P_0)
	{
		if (P_0.Pc != null && P_0.Pc.Have.Count <= 0)
		{
			return P_0.StepIndex > 0;
		}
		return true;
	}

	public IEnumerable<Type1319_X> Method12060_g(Type863_A P_0)
	{
		return PcS.Shipments.Where((Type1319_X type1319_X) => P_0 != null && type1319_X.TicketNo == P_0.No);
	}

	public int Method12061_H(Type863_A P_0)
	{
		return (from type1319_X in Method12060_g(P_0)
			select type1319_X.Day).DefaultIfEmpty(0).Max();
	}

	private bool Method12062_A(Type863_A P_0, out string P_1)
	{
		P_1 = null;
		switch (Method12056_F(P_0))
		{
		case PcStage.Design:
			P_1 = Type870_c.Method6855_b("Rakitan belum dirancang. Buka Toko Komponen dan pesan komponennya.");
			return false;
		case PcStage.Ordered:
		{
			(int Have, int Total) tuple = Method12057_f(P_0);
			int item = tuple.Have;
			int item2 = tuple.Total;
			P_1 = Type870_c.Method6859_A("Menunggu paket: {0} dari {1} komponen sudah tiba.", item, item2);
			return false;
		}
		default:
			return true;
		}
	}

	private float Method12063_A(Type1089_C P_0)
	{
		if (!(P_0.Id != "pc"))
		{
			if (!Method12177_ad("rakit"))
			{
				return 0.4f;
			}
			return 1.3f;
		}
		return 1f;
	}

	private void Method12064_A(Type1279_k P_0, Type1096_F P_1)
	{
		Type863_A ticket = P_0.Ticket;
		float value;
		Type1156_r field12462_A = Rng.Method10160_A(Type1157_S.field11818_A, (Type1156_r type1156_r) => (!type1156_r.Who.TryGetValue(P_1.Id, out value)) ? 0.3f : value);
		List<Type1156_r> list = new List<Type1156_r> { field12462_A };
		if (Rng.Method10158_A(0.25f))
		{
			List<Type1156_r> list2 = Type1157_S.field11818_A.Where((Type1156_r type1156_r) => type1156_r != field12462_A).ToList();
			list.Add(Rng.Method10160_A(list2, (Type1156_r type1156_r) => (!type1156_r.Who.TryGetValue(P_1.Id, out value)) ? 0.3f : value));
		}
		string text = ((!Rng.Method10158_A(0.2f)) ? null : (Rng.Method10158_A(0.5f) ? "Intul" : "Amb"));
		Func<Type1151_q, long> func = Method12051_A;
		Dictionary<string, string> dictionary = Type1142_Q.Method10946_A(list, false, text, func);
		if (dictionary == null && text != null)
		{
			text = null;
			dictionary = Type1142_Q.Method10946_A(list, false, null, func);
		}
		if (dictionary == null)
		{
			list = new List<Type1156_r> { field12462_A };
			dictionary = Type1142_Q.Method10946_A(list, false, null, func);
		}
		Dictionary<string, string> dictionary2 = Type1142_Q.Method10946_A(list, true, text, func);
		long num = ((dictionary != null) ? Type1142_Q.Method10944_A(dictionary, func) : 2000000);
		long num2 = ((dictionary2 != null) ? Math.Max(num, Type1142_Q.Method10944_A(dictionary2, func)) : ((long)((float)num * 1.3f)));
		float num3 = Mathf.Lerp(0.96f, 1.06f, Mathf.Clamp((P_1.BudgetMul - 0.7f) / 0.6f, 0f, 1f));
		long val = Method12192_a((long)(((float)num + (float)(num2 - num) * Rng.Method10157_A(0.45f, 1f)) * Diff.PcBudgetSlack * num3), 50000L);
		val = Math.Max(val, (num + 49999) / 50000 * 50000);
		ticket.Pc = new Type1316_w
		{
			Needs = list.Select((Type1156_r type1156_r) => type1156_r.Id).ToList(),
			Budget = val,
			Brand = text
		};
		ticket.Complaint = Method12065_A(list, val, text, true);
		ticket.WaitInShop = false;
		P_0.RushWanted = false;
		P_0.CarryingDevice = false;
	}

	private static string Method12065_A(IReadOnlyList<Type1156_r> P_0, long P_1, string P_2, bool P_3)
	{
		Type1253_R type1253_R = default(Type1253_R);
		type1253_R.field12463_A = P_3;
		string text = Method12520_A(P_0[0].Ask, ref type1253_R);
		for (int i = 1; i < P_0.Count; i++)
		{
			text = Method12521_A(Type870_c.Method6860_d("{0} sama {1}"), new object[2]
			{
				text,
				Method12520_A(P_0[i].Ask, ref type1253_R)
			}, ref type1253_R);
		}
		return Method12521_A(Type870_c.Method6860_d("Mau rakit PC buat {0}, Mas. Budget komponennya {1}."), new object[2]
		{
			text,
			Type1077_y.Method10139_A(P_1)
		}, ref type1253_R) + ((P_2 != null) ? Method12521_A(Type870_c.Method6860_d(" Prosesornya harus {0}, ya."), new object[1] { P_2 }, ref type1253_R) : "");
	}

	public static string Method12066_h(Type863_A P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		Type1316_w pc = P_0.Pc;
		if (pc != null && !pc.Own && pc.Budget > 0)
		{
			List<Type1156_r> list = pc.NeedDefs.ToList();
			if (list.Count > 0)
			{
				return Method12065_A(list, pc.Budget, pc.Brand, false);
			}
		}
		return Type870_c.Method6855_b(P_0.Complaint);
	}

	private int Method12067_F(bool P_0)
	{
		return State.Day + Math.Max(1, Diff.PcIndenDays) + 2 + (P_0 ? 1 : 0);
	}

	private void Method12068_I(Type863_A P_0)
	{
		Type1316_w pc = P_0.Pc;
		pc.Fee = P_0.Price;
		pc.Deposit = Math.Max(0L, Method12192_a((long)((float)pc.Budget * Diff.PcDeposit), 50000L));
		if (pc.Deposit > 0)
		{
			State.Today.Income += pc.Deposit;
			State.Today.PcDeposits += pc.Deposit;
			State.TotalIncome += pc.Deposit;
			Method12189_b(pc.Deposit, Type870_c.Method6859_A("Uang muka {0}", Type1077_y.Method10145_A(P_0.No)));
			Type841_x.Audio?.Method561_A("cash_register");
		}
		Type814_X.Method6302_A(Type870_c.Method6859_A("Pesanan PC {0} diterima. Rancang rakitannya di Toko Komponen.", Type1077_y.Method10145_A(P_0.No)));
		Type814_X.Method6328_d();
	}

	private long Method12069_A(Type863_A P_0, bool P_1)
	{
		Type1316_w pc = P_0.Pc;
		if (pc.Own)
		{
			if (!P_1)
			{
				return pc.Ask;
			}
			return Method12192_a((long)((float)pc.Ask * 0.6f), 5000L);
		}
		return (P_1 ? 0 : pc.Fee) + pc.Billed - pc.Deposit;
	}

	private float Method12070_i(Type863_A P_0)
	{
		Type1316_w pc = P_0.Pc;
		float num = 0f;
		if (pc.Fit >= 0f && pc.Fit < 0.55f)
		{
			num -= 1f;
		}
		if (!pc.Own && pc.Fit >= 0.95f && pc.Budget > 0 && (float)pc.Billed <= (float)pc.Budget * 0.92f)
		{
			num += 0.5f;
		}
		return num;
	}

	private void Method12071_J(Type863_A P_0)
	{
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w == null)
		{
			return;
		}
		if (type1316_w.Deposit > 0 && !type1316_w.Own)
		{
			State.Today.Income -= type1316_w.Deposit;
			State.Today.PcDeposits -= type1316_w.Deposit;
			Method12189_b(-type1316_w.Deposit, Type870_c.Method6859_A("Uang muka {0} dikembalikan", Type1077_y.Method10145_A(P_0.No)));
		}
		PcS.Spare.AddRange(type1316_w.Have);
		type1316_w.Have.Clear();
		foreach (Type1319_X item in Method12060_g(P_0).ToList())
		{
			item.TicketNo = 0;
		}
		if (PcS.Spare.Count > 0)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Komponen pesanan yang batal disimpan di gudang: di rakitan berikutnya pilih yang bertanda \"Ada di gudang\", tidak dibayar lagi."));
		}
		Type814_X.Method6328_d();
	}

	private void Method12072_j(Type863_A P_0)
	{
		Type1316_w pc = P_0.Pc;
		State.Method6805_A("pc_bench_done");
		if (pc != null && pc.Own)
		{
			pc.ShelfDay = State.Day + 1;
			P_0.Price = pc.Ask;
			bool flag = P_0.State == TicketState.Failed;
			Type814_X.Method6302_A(flag ? Type870_c.Method6859_A("Rakitan PC pajangan {0} GAGAL. Tetap dipajang, tetapi pembeli hanya membayar 60% dari harganya.", Type1077_y.Method10145_A(P_0.No)) : Type870_c.Method6859_A("PC pajangan {0} selesai dirakit ({1}). Berdiri di rak selesai, dijual {2}.", Type1077_y.Method10145_A(P_0.No), Type870_c.Method6855_b(Type1207_C.Method11547_a(P_0.Quality)), Type1077_y.Method10139_A(pc.Ask)), (!flag) ? ToastKind.Good : ToastKind.Bad);
		}
	}

	public long Method12073_A(IReadOnlyDictionary<string, string> P_0)
	{
		return Method12192_a((long)((float)Type1142_Q.Method10944_A(P_0) * 1.12f) + (Type1082_a.Method10204_a("pc")?.BasePrice ?? 300000), 50000L);
	}

	public Type1323_Z Method12074_A(Type863_A P_0, IReadOnlyDictionary<string, string> P_1, bool P_2)
	{
		Type1323_Z type1323_Z = new Type1323_Z();
		Type1316_w type1316_w = P_0?.Pc;
		List<string> list = P_1.Method10884_a();
		List<string> list2 = type1316_w?.Ordered ?? new List<string>();
		type1323_Z.field13062_B = Method12055_A(list2, list);
		List<string> list3 = Method12055_A(list, list2);
		List<string> list4 = PcS.Spare.ToList();
		foreach (string item in list3)
		{
			if (list4.Remove(item))
			{
				type1323_Z.field13061_a.Add(item);
			}
			else
			{
				type1323_Z.field13060_A.Add(item);
			}
		}
		type1323_Z.field13063_A = ((IEnumerable<string>)type1323_Z.field13060_A).Sum((Func<string, long>)Method12052_x);
		type1323_Z.field13065_B = type1323_Z.field13062_B.Sum((string text) => Method12192_a((long)((float)(Type1152_R.Method11066_A(text)?.Price ?? 0) * 0.85f), 5000L));
		type1323_Z.field13064_a = ((type1323_Z.field13060_A.Count == 0) ? 0 : (P_2 ? (60000 + Method12192_a((long)((float)type1323_Z.field13063_A * 0.05f), 5000L)) : 20000));
		type1323_Z.field13066_b = ((IEnumerable<string>)list).Sum((Func<string, long>)Method12052_x);
		type1323_Z.field13067_A = ((type1323_Z.field13060_A.Count != 0) ? (State.Day + type1323_Z.field13060_A.Max((string text) => Method12054_A(Type1152_R.Method11066_A(text), P_2))) : 0);
		if (!Method12045_C(out var field13068_A))
		{
			type1323_Z.field13068_A = field13068_A;
			return type1323_Z;
		}
		if (P_0 != null && (P_0.State != TicketState.Queued || P_0 == PlayerTicket))
		{
			type1323_Z.field13068_A = Type870_c.Method6855_b("Rakitan ini sedang dikerjakan.");
			return type1323_Z;
		}
		List<PcSlot> list5 = Type1133_o.Method10905_a(P_1);
		if (list5.Count > 0)
		{
			type1323_Z.field13068_A = Type870_c.Method6859_A("Belum lengkap: {0}.", string.Join(", ", list5.Select((PcSlot pcSlot) => Type870_c.Method6855_b(Type1152_R.Method11069_B(pcSlot)))));
			return type1323_Z;
		}
		if (type1316_w != null && !type1316_w.Own && type1316_w.Brand != null && P_1.Method10881_A(PcSlot.Cpu)?.Brand != type1316_w.Brand)
		{
			type1323_Z.field13068_A = Type870_c.Method6859_A("Pelanggan minta prosesor {0}.", type1316_w.Brand);
			return type1323_Z;
		}
		if (PcBlocksRefused)
		{
			Type1128_n type1128_n = Type1133_o.Method10902_A(P_1).FirstOrDefault((Type1128_n type1128_n2) => type1128_n2.field11664_A == PcSeverity.Block);
			if (type1128_n != null)
			{
				type1323_Z.field13068_A = Type870_c.Method6859_A("Tidak bisa dipasang: {0}", type1128_n.field11668_B);
				return type1323_Z;
			}
		}
		Type1151_q type1151_q = type1323_Z.field13060_A.Select(Type1152_R.Method11066_A).FirstOrDefault(Method12053_a);
		if (type1151_q != null)
		{
			type1323_Z.field13068_A = Type870_c.Method6859_A("{0} habis hari ini.", type1151_q.Full);
			return type1323_Z;
		}
		if (type1323_Z.field13060_A.Count == 0 && type1323_Z.field13061_a.Count == 0 && type1323_Z.field13062_B.Count == 0 && list2.Count > 0)
		{
			type1323_Z.field13068_A = Type870_c.Method6855_b("Tidak ada yang berubah.");
			return type1323_Z;
		}
		if (State.Money < type1323_Z.PayNow)
		{
			type1323_Z.field13068_A = Type870_c.Method6859_A("Uang tidak cukup: butuh {0}.", Type1077_y.Method10139_A(type1323_Z.PayNow));
			return type1323_Z;
		}
		return type1323_Z;
	}

	public bool Method12075_A(Type863_A P_0, Dictionary<string, string> P_1, bool P_2, out string P_3)
	{
		P_3 = null;
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w == null)
		{
			P_3 = Type870_c.Method6855_b("Bukan pesanan PC.");
			return false;
		}
		Type1323_Z type1323_Z = Method12074_A(P_0, P_1, P_2);
		if (type1323_Z.field13068_A != null)
		{
			P_3 = type1323_Z.field13068_A;
			return false;
		}
		foreach (string item in type1323_Z.field13062_B)
		{
			if (type1316_w.Have.Remove(item))
			{
				continue;
			}
			using IEnumerator<Type1319_X> enumerator2 = Method12060_g(P_0).GetEnumerator();
			while (enumerator2.MoveNext() && !enumerator2.Current.Parts.Remove(item))
			{
			}
		}
		PcS.Shipments.RemoveAll((Type1319_X type1319_X) => type1319_X.Parts.Count == 0);
		if (P_0.StepIndex > 0)
		{
			Type1087_B[] steps = P_0.Steps;
			int num = int.MaxValue;
			PcSlot[] field11799_A = Type1152_R.field11799_A;
			foreach (PcSlot pcSlot in field11799_A)
			{
				if (type1316_w.Parts.Method10881_A(pcSlot)?.Id != P_1.Method10881_A(pcSlot)?.Id)
				{
					num = Math.Min(num, Type1322_y.Method13287_A(steps, pcSlot));
				}
			}
			if (type1316_w.Parts.Method10881_A(PcSlot.Gpu) == null != (P_1.Method10881_A(PcSlot.Gpu) == null))
			{
				num = Math.Min(num, Type1322_y.Method13287_A(steps, PcSlot.Ram));
			}
			if (num < P_0.StepIndex)
			{
				P_0.StepIndex = Math.Max(1, num);
				if (P_0.StepScores.Count > P_0.StepIndex)
				{
					P_0.StepScores.RemoveRange(P_0.StepIndex, P_0.StepScores.Count - P_0.StepIndex);
				}
			}
		}
		type1316_w.Parts = new Dictionary<string, string>(P_1);
		type1316_w.Ordered = P_1.Method10884_a();
		type1316_w.Fit = -1f;
		foreach (string item2 in type1323_Z.field13061_a)
		{
			PcS.Spare.Remove(item2);
			type1316_w.Have.Add(item2);
		}
		Method12078_A(P_0.No, type1323_Z.field13060_A, P_2);
		long payNow = type1323_Z.PayNow;
		type1316_w.PartsCost += payNow;
		if (payNow != 0L)
		{
			State.Today.PartsCost += payNow;
			Method12189_b(-payNow, Type870_c.Method6859_A("Komponen PC {0}", Type1077_y.Method10145_A(P_0.No)));
			Type841_x.Audio?.Method561_A("purchase");
		}
		if (!type1316_w.Own)
		{
			type1316_w.Billed = Math.Min(type1323_Z.field13066_b, type1316_w.Budget);
			P_0.Price = type1316_w.Fee + type1316_w.Billed;
		}
		Method12241_aV();
		Type814_X.Method6298_a(P_0);
		Type814_X.Method6328_d();
		string text = ((type1323_Z.field13067_A <= 0) ? Type870_c.Method6855_b("semua komponen sudah di toko") : ((type1323_Z.field13067_A == State.Day) ? Type870_c.Method6855_b("tiba hari ini") : ((type1323_Z.field13067_A == State.Day + 1) ? Type870_c.Method6855_b("tiba besok") : Type870_c.Method6859_A("paket terakhir tiba {0} hari lagi", type1323_Z.field13067_A - State.Day))));
		Type814_X.Method6302_A(Type870_c.Method6859_A("Pesanan komponen {0} dikirim: {1}.", Type1077_y.Method10145_A(P_0.No), text));
		return true;
	}

	public Type863_A Method12076_A(Dictionary<string, string> P_0, IEnumerable<string> P_1, long P_2, bool P_3, out string P_4)
	{
		P_4 = null;
		if (PcJobs.Count((Type863_A type863_A2) => type863_A2.Pc.Own) >= 2)
		{
			P_4 = Type870_c.Method6859_A("Paling banyak {0} rakitan sendiri sekaligus: jual dulu yang ada.", 2);
			return null;
		}
		Type1323_Z type1323_Z = Method12074_A(null, P_0, P_3);
		if (type1323_Z.field13068_A != null)
		{
			P_4 = type1323_Z.field13068_A;
			return null;
		}
		Type863_A type863_A = new Type863_A
		{
			No = State.NextTicketNo++,
			DeviceId = "pc",
			FaultId = "pc_rakit",
			Complaint = Type870_c.Method6860_d("Rakitan toko untuk dipajang."),
			Customer = new Type862_z
			{
				Id = 0,
				Name = Type870_c.Method6860_d("Pajangan Toko"),
				ArchetypeId = null
			},
			State = TicketState.Queued,
			Tier = PriceTier.Wajar,
			Seed = Rng.Next(1, int.MaxValue),
			AcceptedDay = State.Day,
			AcceptedMinute = State.Minute,
			DueDay = State.Day + 999,
			DueMinute = 1020f,
			Pc = new Type1316_w
			{
				Own = true,
				Needs = (P_1?.ToList() ?? new List<string>()),
				Ask = ((P_2 > 0) ? P_2 : Method12073_A(P_0))
			}
		};
		type863_A.Price = type863_A.Pc.Ask;
		State.Tickets.Add(type863_A);
		Type814_X.Method6297_A(type863_A);
		if (!Method12075_A(type863_A, P_0, P_3, out P_4))
		{
			State.Tickets.Remove(type863_A);
			return null;
		}
		return type863_A;
	}

	public void Method12077_A(Type863_A P_0, long P_1)
	{
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w != null && type1316_w.Own && P_1 > 0 && !Method12081_K(P_0))
		{
			type1316_w.Ask = Method12192_a(P_1, 50000L);
			P_0.Price = type1316_w.Ask;
			Type814_X.Method6298_a(P_0);
			Type814_X.Method6328_d();
		}
	}

	private void Method12078_A(int P_0, List<string> P_1, bool P_2)
	{
		foreach (IGrouping<int, string> item in from text in P_1
			group text by Method12054_A(Type1152_R.Method11066_A(text), P_2) into grouping
			orderby grouping.Key
			select grouping)
		{
			int num = State.Day + item.Key;
			float num2;
			if (item.Key == 0)
			{
				num2 = State.Minute + Rng.Method10157_A(80f, 140f);
				if (num2 > 995f)
				{
					num++;
					num2 = 555f;
				}
			}
			else
			{
				num2 = Mathf.Round(Rng.Method10157_A(550f, 810f) / 5f) * 5f;
			}
			PcS.Shipments.Add(new Type1319_X
			{
				Id = PcS.NextShipmentId++,
				TicketNo = P_0,
				Parts = item.ToList(),
				Day = num,
				Minute = num2,
				Express = P_2
			});
		}
	}

	private void Method12079_aJ()
	{
		if (!State.Rintisan)
		{
			return;
		}
		Method12080_aj();
		foreach (Type1319_X shipment in PcS.Shipments)
		{
			if (shipment.Day == State.Day && shipment.RolledDay != State.Day)
			{
				shipment.RolledDay = State.Day;
				if (!shipment.Express && Raining && Rng.Method10158_A(Diff.PcLateChance))
				{
					shipment.Day++;
					shipment.Late = true;
					Type814_X.Method6302_A((shipment.TicketNo > 0) ? Type870_c.Method6859_A("Hujan: paket untuk {0} tertahan, diantar besok.", Type1077_y.Method10145_A(shipment.TicketNo)) : Type870_c.Method6855_b("Hujan: paket untuk gudang tertahan, diantar besok."), ToastKind.Bad);
				}
			}
		}
		foreach (Type863_A field12469_A in State.Tickets)
		{
			Type1316_w pc = field12469_A.Pc;
			bool flag = !(pc?.Own ?? false);
			if (!flag)
			{
				TicketState state = field12469_A.State;
				bool flag2 = (uint)(state - 3) <= 1u;
				flag = !flag2;
			}
			if (!flag && State.Day >= pc.ShelfDay && !State.Pickups.Any((Type865_a P_0) => P_0.TicketNo == field12469_A.No) && Rng.Method10158_A(Method12083_k(field12469_A)))
			{
				Type1096_F type1096_F = Rng.Method10160_A(Type1082_a.field11248_A, (Type1096_F P_0) => P_0.Weight);
				field12469_A.Customer = Method12199_A(type1096_F);
				Method12203_a(field12469_A, State.Day, Mathf.Round(Rng.Method10157_A(570f, 930f) / 5f) * 5f);
			}
		}
	}

	private void Method12080_aj()
	{
		State.Pickups.RemoveAll(delegate(Type865_a P_0)
		{
			Type863_A type863_A = State.Method6806_a(P_0.TicketNo);
			if (type863_A != null)
			{
				Type1316_w pc = type863_A.Pc;
				if (pc != null && pc.Own)
				{
					Type862_z customer = type863_A.Customer;
					if (customer != null)
					{
						return customer.ArchetypeId == null;
					}
				}
			}
			return false;
		});
	}

	public bool Method12081_K(Type863_A P_0)
	{
		if (P_0 != null)
		{
			return State.Pickups.Any((Type865_a type865_a) => type865_a.TicketNo == P_0.No);
		}
		return false;
	}

	public bool Method12082_A(long P_0, long P_1)
	{
		return (float)P_0 / (float)Math.Max(1L, P_1) >= 1.5f;
	}

	public float Method12083_k(Type863_A P_0)
	{
		Type1316_w type1316_w = P_0?.Pc;
		if (type1316_w == null || type1316_w.Ask <= 0)
		{
			return 0f;
		}
		long num = Method12073_A(type1316_w.Parts);
		if (Method12082_A(type1316_w.Ask, num))
		{
			return 0f;
		}
		float num2 = (float)type1316_w.Ask / (float)Math.Max(1L, num);
		float num3 = ((num2 <= 0.9f) ? 1.3f : ((num2 <= 1f) ? Mathf.Lerp(1.3f, 1f, (num2 - 0.9f) / 0.1f) : ((num2 <= 1.15f) ? Mathf.Lerp(1f, 0.45f, (num2 - 1f) / 0.15f) : ((num2 <= 1.3f) ? Mathf.Lerp(0.45f, 0.06f, (num2 - 1.15f) / 0.15f) : Mathf.Lerp(0.06f, 0f, (num2 - 1.3f) / 0.20000005f)))));
		float num4 = Mathf.Clamp((type1316_w.Fit < 0f) ? Type1139_p.Method10923_A(type1316_w.Parts, type1316_w.NeedDefs) : type1316_w.Fit, 0.3f, 1f);
		return Mathf.Clamp(0.5f * num3 * num4 * (0.7f + 0.6f * State.Reputation / 100f), 0f, 0.95f);
	}

	private void Method12084_aK()
	{
		if (State.Pc == null || State.Pc.Shipments.Count == 0 || State.Minute >= 1010f || field12291_a.Count >= 3)
		{
			return;
		}
		foreach (Type1319_X field12471_A in State.Pc.Shipments)
		{
			if ((field12471_A.Day < State.Day || (field12471_A.Day == State.Day && field12471_A.Minute <= State.Minute)) && !field12290_A.Any((Type1279_k P_0) => P_0.Shipment == field12471_A))
			{
				Type1279_k type1279_k = new Type1279_k
				{
					Id = field12297_B++,
					Profile = new Type862_z
					{
						Id = 0,
						Name = Type870_c.Method6860_d("Kurir"),
						ArchetypeId = Type1082_a.field11268_A.Id
					},
					Purpose = VisitPurpose.Courier,
					Shipment = field12471_A,
					CarryModel = "res://assets/models/devices/pc_parcel.glb",
					CarryingDevice = true,
					SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s")
				};
				Method12204_K(type1279_k);
				Method12207_L(type1279_k);
				break;
			}
		}
	}

	private void Method12085_h(Type1279_k P_0)
	{
		Method12217_A(P_0, Type1207_C.field12121_n);
	}

	public Type1319_X Method12086_I(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.Courier || P_0.Shipment == null)
		{
			return null;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		return P_0.Shipment;
	}

	public bool Method12087_i(Type1279_k P_0)
	{
		bool flag = P_0?.Shipment == null || P_0.Purpose != VisitPurpose.Courier;
		if (!flag)
		{
			VisitPhase phase = P_0.Phase;
			bool flag2 = (uint)(phase - 2) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		Type1319_X shipment = P_0.Shipment;
		PcS.Shipments.Remove(shipment);
		Type863_A type863_A = State.Method6806_a(shipment.TicketNo);
		flag = type863_A?.Pc != null;
		if (flag)
		{
			TicketState state = type863_A.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			type863_A.Pc.Have.AddRange(shipment.Parts);
			Method12241_aV();
			Type814_X.Method6298_a(type863_A);
			var (num, num2) = Method12057_f(type863_A);
			Type814_X.Method6302_A((num >= num2) ? Type870_c.Method6859_A("Paket diterima: komponen {0} lengkap, siap dirakit.", Type1077_y.Method10145_A(type863_A.No)) : Type870_c.Method6859_A("Paket diterima: {0} dari {1} komponen {2} sudah tiba.", num, num2, Type1077_y.Method10145_A(type863_A.No)), (num >= num2) ? ToastKind.Good : ToastKind.Info);
		}
		else
		{
			PcS.Spare.AddRange(shipment.Parts);
			Type814_X.Method6302_A(Type870_c.Method6855_b("Paket diterima dan disimpan di gudang (pesanannya sudah batal)."));
		}
		Type841_x.Audio?.Method561_A("device_place");
		P_0.CarryingDevice = false;
		Method12217_A(P_0, Type1207_C.field12122_O);
		Type814_X.Method6328_d();
		Method12214_A(P_0);
		return true;
	}

	private void Method12088_J(Type1279_k P_0)
	{
		Type1319_X shipment = P_0.Shipment;
		if (shipment != null)
		{
			shipment.Day = State.Day + 1;
			shipment.Minute = 540 + Rng.Next(0, 6) * 10;
			shipment.Late = true;
			shipment.RolledDay = shipment.Day;
		}
		Method12217_A(P_0, Type1207_C.field12123_o);
		Type814_X.Method6302_A(Type870_c.Method6855_b("Kurir menunggu terlalu lama: paketnya diantar ulang besok pagi."), ToastKind.Bad);
		Type814_X.Method6328_d();
		Method12214_A(P_0);
	}

	private void Method12089_j(Type1279_k P_0)
	{
		State.Pickups.RemoveAll((Type865_a type865_a) => type865_a.TicketNo == P_0.Ticket.No);
		State.Today.Lost++;
		Method12190_B(-1f);
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0} mau beli PC pajangan, tapi pergi karena terlalu lama menunggu.", P_0.NameText), ToastKind.Bad);
		Method12214_A(P_0, true);
	}

	public void Method12090_A(Type863_A P_0, float P_1)
	{
		if (P_0?.Pc != null)
		{
			P_0.Pc.Fit = Mathf.Clamp(P_1, 0f, 1f);
		}
	}

	public void Method12093_ak()
	{
		if (State.Method6804_B("lapakpos_news_arrow"))
		{
			State.Method6805_A("lapakpos_news_opened");
		}
	}

	private void Method12094_aL()
	{
		if (NewsOn && !State.Method6804_B("lapakpos_news"))
		{
			Method11699_A(Method12095_al());
		}
	}

	public Type1276_K Method12095_al()
	{
		return new Type1276_K
		{
			field12662_A = "lapakpos_news",
			field12663_a = Type870_c.Method6855_b("ADA YANG BARU"),
			field12664_B = Type870_c.Method6855_b("Komputer konter kini Lapak POS"),
			field12666_A = Type1472_V.Kind.Monitor,
			field12665_b = Type870_c.Method6855_b("Tokomu memakai aplikasi kasir [b]Lapak POS[/b]. Tiga hal berubah:\n\n[b]1. Toko Part diganti.[/b] Part sekarang dipesan di Lapak POS: tombol Lapak POS di bawah, atau komputer di konter.\n\n[b]2. Karyawan bisa telat atau tidak datang.[/b] Modul Absensi (menu Upgrade, Level 3) menghentikannya.\n\n[b]3. Sebagian pelanggan mau bayar QRIS dan menanyakan paket data.[/b] Modul Transaksi (menu Upgrade, Level 2) melayaninya.")
		}.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
		{
			State.Method6805_A("lapakpos_news");
			State.Method6805_A("lapakpos_news_arrow");
			return (string)null;
		});
	}

	public IEnumerable<Type1091_D> Method12101_aM()
	{
		return Type1082_a.field11241_A.Where((Type1091_D P_0) => Method12378_aN(P_0.Id)).ToList();
	}

	public bool Method12102_A(string P_0, int P_1, bool P_2 = false)
	{
		if (P_1 > 0 && Method12378_aN(P_0))
		{
			return Method12246_A(P_0, P_1, false, P_2);
		}
		return false;
	}

	public Dictionary<string, (int Needed, int Missing)> Method12103_am()
	{
		Dictionary<string, (int, int)> dictionary = new Dictionary<string, (int, int)>();
		if (!BuyHints)
		{
			return dictionary;
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (Type863_A ticket in State.Tickets)
		{
			if ((ticket.State != TicketState.Queued && ticket.State != TicketState.InRepair) || Type1106_j.Method10747_A(ticket))
			{
				continue;
			}
			Type1087_B[] steps = ticket.Steps;
			for (int i = ticket.StepIndex; i < steps.Length; i++)
			{
				if (!string.IsNullOrEmpty(steps[i].Part))
				{
					dictionary2[steps[i].Part] = dictionary2.GetValueOrDefault(steps[i].Part) + 1;
				}
			}
		}
		foreach (KeyValuePair<string, int> item in dictionary2)
		{
			dictionary[item.Key] = (item.Value, Math.Max(0, item.Value - State.Method6802_A(item.Key)));
		}
		return dictionary;
	}

	public List<Type1219_A> Method12104_aN()
	{
		List<string> list = new List<string>();
		Dictionary<string, (int, Type863_A)> dictionary = new Dictionary<string, (int, Type863_A)>();
		foreach (Type863_A ticket in State.Tickets)
		{
			TicketState state = ticket.State;
			bool flag = (uint)(state - 1) <= 1u;
			if (!flag || ticket.ByAssistant || Type1106_j.Method10747_A(ticket))
			{
				continue;
			}
			Type1087_B[] steps = ticket.Steps;
			for (int i = ticket.StepIndex; i < steps.Length; i++)
			{
				string part = steps[i].Part;
				if (!string.IsNullOrEmpty(part))
				{
					if (dictionary.TryGetValue(part, out var value))
					{
						dictionary[part] = (value.Item1 + 1, value.Item2);
						continue;
					}
					dictionary[part] = (1, ticket);
					list.Add(part);
				}
			}
		}
		List<Type1219_A> list2 = new List<Type1219_A>(list.Count);
		foreach (string item in list)
		{
			list2.Add(new Type1219_A(item, dictionary[item].Item1, Math.Max(0, dictionary[item].Item1 - State.Method6802_A(item)), dictionary[item].Item2));
		}
		return list2;
	}

	public int Method12105_Y(string P_0)
	{
		if (P_0 == null || State.Pos?.MinStock == null || !State.Pos.MinStock.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return Math.Clamp(value, 0, 20);
	}

	public void Method12106_B(string P_0, int P_1)
	{
		if (Type1082_a.Method10206_b(P_0) == null)
		{
			return;
		}
		P_1 = Math.Clamp(P_1, 0, 20);
		Dictionary<string, int> posMin = PosMin;
		if (!posMin.TryGetValue(P_0, out var value) || value != P_1)
		{
			bool flag = posMin.ContainsKey(P_0);
			posMin[P_0] = P_1;
			if (flag || P_1 != 0)
			{
				Type814_X.Method6331_E();
			}
		}
	}

	public static int Method12108_y(string P_0)
	{
		switch (P_0)
		{
		case "part_solder":
			return 3;
		case "part_capacitor":
		case "part_fuse":
		case "part_resistor":
			return 2;
		default:
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
			return (type1091_D != null && !type1091_D.Retired) ? 1 : 0;
		}
		}
	}

	public bool Method12109_Z(string P_0)
	{
		if (!HasSmartStock)
		{
			return false;
		}
		int num = Method12105_Y(P_0);
		if (num > 0 && State.Method6802_A(P_0) < num)
		{
			return Method12378_aN(P_0);
		}
		return false;
	}

	public bool Method12110_z(string P_0)
	{
		if (State.Method6802_A(P_0) <= 0)
		{
			return Method12109_Z(P_0);
		}
		return false;
	}

	public List<Type1091_D> Method12111_an()
	{
		List<Type1091_D> list = new List<Type1091_D>();
		if (!HasSmartStock)
		{
			return list;
		}
		Type1091_D[] field11241_A = Type1082_a.field11241_A;
		foreach (Type1091_D type1091_D in field11241_A)
		{
			if (Method12109_Z(type1091_D.Id))
			{
				list.Add(type1091_D);
			}
		}
		return list;
	}

	public int Method12112_aA(string P_0)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null || !Method12109_Z(P_0))
		{
			return 1;
		}
		int num = Math.Max(1, type1091_D.PackQty);
		int num2 = Method12105_Y(P_0) - State.Method6802_A(P_0);
		return Math.Max(1, (num2 + num - 1) / num);
	}

	public long Method12113_aa(string P_0)
	{
		return Method12245_A(P_0, false) * Method12112_aA(P_0);
	}

	public bool Method12114_aB(string P_0)
	{
		if (!HasSmartStock || !Method12378_aN(P_0))
		{
			return false;
		}
		return Method12246_A(P_0, Method12112_aA(P_0));
	}

	public List<Type1326_a> Method12115_aO()
	{
		List<Type1326_a> list = new List<Type1326_a>();
		long num = State.Money;
		foreach (Type1091_D item in Method12111_an())
		{
			int num2 = Method12112_aA(item.Id);
			long num3 = Method12245_A(item.Id, false) * num2;
			if (num3 > 0 && num3 <= num)
			{
				num -= num3;
				list.Add(new Type1326_a(item, num2, num3));
			}
		}
		return list;
	}

	public long Method12116_A(out int P_0)
	{
		List<Type1326_a> list = Method12115_aO();
		P_0 = list.Count;
		return list.Sum((Type1326_a type1326_a) => type1326_a.Cost);
	}

	public int Method12117_A(out long P_0)
	{
		P_0 = 0L;
		int num = 0;
		foreach (Type1326_a item in Method12115_aO())
		{
			if (Method12246_A(item.Part.Id, item.Packs))
			{
				P_0 += item.Cost;
				num++;
			}
		}
		return num;
	}

	public long Method12118_ao()
	{
		long num = 0L;
		foreach (Type1091_D item in Method12101_aM())
		{
			num += State.Method6802_A(item.Id) * Method12245_A(item.Id, false) / Math.Max(1, item.PackQty);
		}
		return num;
	}

	public long Method12119_ab(string P_0)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null)
		{
			return 0L;
		}
		return Math.Max(50L, Method12192_a((long)((double)Method12365_ak(P_0) / (double)Math.Max(1, type1091_D.PackQty) * (double)Diff.ReturRate), 50L));
	}

	public int Method12122_aC(string P_0)
	{
		if (!BuyHints || string.IsNullOrEmpty(P_0))
		{
			return 0;
		}
		int num = 0;
		foreach (Type863_A ticket in State.Tickets)
		{
			TicketState state = ticket.State;
			bool flag = (uint)(state - 1) <= 1u;
			if (!flag || Type1106_j.Method10747_A(ticket))
			{
				continue;
			}
			Type1087_B[] steps = ticket.Steps;
			for (int i = ticket.StepIndex; i < steps.Length; i++)
			{
				if (steps[i].Part == P_0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int Method12123_ac(string P_0)
	{
		if (Type1082_a.Method10206_b(P_0) == null)
		{
			return 0;
		}
		int val = State.Method6802_A(P_0) - Method11683_f(P_0) - Method12122_aC(P_0);
		return Math.Max(0, Math.Min(val, ReturLeftToday));
	}

	public int Method12124_A(string P_0, int P_1, out long P_2)
	{
		P_2 = 0L;
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null)
		{
			return 0;
		}
		int num = Math.Min(P_1, Method12123_ac(P_0));
		if (num <= 0)
		{
			return 0;
		}
		P_2 = Method12119_ab(P_0) * num;
		Method12257_aY();
		State.Inventory[P_0] = State.Method6802_A(P_0) - num;
		Method12254_aw();
		Type867_b state = State;
		Type1324_z type1324_z = state.Pos ?? (state.Pos = new Type1324_z());
		if (type1324_z.ReturDay != State.Day)
		{
			type1324_z.ReturDay = State.Day;
			type1324_z.ReturCount = 0;
		}
		type1324_z.ReturCount += num;
		Method12189_b(P_2, Type870_c.Method6859_A("Retur {0}", Type870_c.Method6855_b(type1091_D.Name)));
		Type814_X.Method6284_A(P_0);
		Type841_x.Audio?.Method561_A("purchase");
		return num;
	}

	public IEnumerable<Type1091_D> Method12125_aP()
	{
		return Type1082_a.field11241_A.Where((Type1091_D P_0) => State.Method6802_A(P_0.Id) > 0 && !Method12378_aN(P_0.Id)).ToList();
	}

	private void Method12126_ap()
	{
		if (!Diff.PosPrefill)
		{
			return;
		}
		Dictionary<string, int> posMin = PosMin;
		Type1091_D[] field11241_A = Type1082_a.field11241_A;
		foreach (Type1091_D type1091_D in field11241_A)
		{
			if (!posMin.ContainsKey(type1091_D.Id))
			{
				posMin[type1091_D.Id] = Method12108_y(type1091_D.Id);
			}
		}
		Type814_X.Method6331_E();
	}

	private void Method12127_A(string P_0, int P_1, int P_2)
	{
		if (!HasSmartStock || !Diff.PosHudAlert)
		{
			return;
		}
		int num = Method12105_Y(P_0);
		if (num <= 0 || P_2 >= num || P_2 >= P_1 || !Method12109_Z(P_0))
		{
			return;
		}
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null)
		{
			return;
		}
		string text = "pos_low:" + P_0;
		if (P_2 <= 0)
		{
			if (P_1 > 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Stok habis: {0}", Type870_c.Method6855_b(type1091_D.Name)), ToastKind.Bad, text);
			}
		}
		else if (P_1 >= num)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("Stok menipis: {0} tinggal {1}", Type870_c.Method6855_b(type1091_D.Name), P_2), ToastKind.Info, text);
		}
	}

	private static float Method12128_L(Type863_A P_0)
	{
		Type1087_B[] steps = P_0.Steps;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < steps.Length; i++)
		{
			num += ((i < P_0.StepScores.Count) ? P_0.StepScores[i] : 0f) * steps[i].Weight;
			num2 += steps[i].Weight;
		}
		if (!(num2 <= 0f))
		{
			return num / num2;
		}
		return 0f;
	}

	public bool Method12129_l(Type863_A P_0)
	{
		if (P_0 != null && P_0 == PlayerTicket && P_0.State == TicketState.InRepair && P_0.Free == null && !P_0.IsPc && !P_0.ByAssistant && P_0.AdRetries < 1 && P_0.Steps.Length != 0 && P_0.StepIndex >= P_0.Steps.Length)
		{
			return Method12128_L(P_0) < 0.3f;
		}
		return false;
	}

	public bool Method12130_M(Type863_A P_0)
	{
		if (!Method12129_l(P_0))
		{
			return false;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Type1087_B[] steps = P_0.Steps;
		foreach (Type1087_B type1087_B in steps)
		{
			if (!string.IsNullOrEmpty(type1087_B.Part) && Type1082_a.Method10206_b(type1087_B.Part) != null)
			{
				dictionary[type1087_B.Part] = dictionary.GetValueOrDefault(type1087_B.Part) + 1;
			}
		}
		if (dictionary.Count > 0)
		{
			Method12257_aY();
			foreach (KeyValuePair<string, int> item in dictionary)
			{
				State.Inventory[item.Key] = State.Method6802_A(item.Key) + item.Value;
				int num = Math.Min(P_0.KwParts, item.Value);
				if (num > 0)
				{
					State.Conflict.KwStock[item.Key] = Method11683_f(item.Key) + num;
					P_0.KwParts -= num;
				}
			}
			Method12254_aw();
			foreach (string key in dictionary.Keys)
			{
				Type814_X.Method6284_A(key);
			}
		}
		P_0.AdRetries++;
		P_0.StepIndex = 0;
		P_0.StepScores.Clear();
		P_0.Quality = 0f;
		Type814_X.Method6298_a(P_0);
		return true;
	}

	public bool Method12131_m(Type863_A P_0)
	{
		if (P_0 != null && P_0 == PlayerTicket && P_0.State == TicketState.InRepair && !P_0.AdHint)
		{
			return !P_0.ByAssistant;
		}
		return false;
	}

	public bool Method12132_N(Type863_A P_0)
	{
		if (!Method12131_m(P_0))
		{
			return false;
		}
		P_0.AdHint = true;
		Type814_X.Method6298_a(P_0);
		return true;
	}

	public bool Method12133_A(Type1319_X P_0)
	{
		if (P_0 != null && DayActive && State.Pc != null && State.Pc.Shipments.Contains(P_0) && State.ParcelRushDay != State.Day && P_0.Day > State.Day)
		{
			return State.Minute <= 840f;
		}
		return false;
	}

	public bool Method12134_a(Type1319_X P_0)
	{
		if (!Method12133_A(P_0))
		{
			return false;
		}
		State.ParcelRushDay = State.Day;
		P_0.Day = State.Day;
		P_0.Minute = MathF.Round((State.Minute + Rng.Method10157_A(30f, 55f)) / 5f) * 5f;
		P_0.Express = true;
		P_0.RolledDay = State.Day;
		Type814_X.Method6302_A((P_0.TicketNo > 0) ? Type870_c.Method6859_A("Paket untuk {0} dikebut: tiba sekitar jam {1}.", Type1077_y.Method10145_A(P_0.TicketNo), Type1077_y.Method10143_A(P_0.Minute)) : Type870_c.Method6859_A("Paket untuk gudang dikebut: tiba sekitar jam {0}.", Type1077_y.Method10143_A(P_0.Minute)), ToastKind.Good);
		Type814_X.Method6328_d();
		return true;
	}

	private void Method12135_aQ()
	{
		Type866_B today = State.Today;
		if (today != null && today.Cash == null)
		{
			today.Cash = new List<Type1327_B>();
			today.CashStart = State.Money;
			today.CashSince = State.Minute;
		}
	}

	private void Method12136_B(long P_0, string P_1)
	{
		Type866_B today = State.Today;
		if (P_0 == 0L || today?.Cash == null)
		{
			return;
		}
		int m = (int)State.Minute;
		if (today.Cash.Count >= 240)
		{
			List<Type1327_B> cash = today.Cash;
			Type1327_B type1327_B = cash[cash.Count - 1];
			type1327_B.Prop2628_D += P_0;
			type1327_B.Prop2627_M = m;
			return;
		}
		if (today.Cash.Count == 239)
		{
			P_1 = Type870_c.Method6855_b("Lain-lain");
		}
		today.Cash.Add(new Type1327_B
		{
			Prop2627_M = m,
			Prop2628_D = P_0,
			Prop2629_R = (P_1 ?? "")
		});
	}

	private void Method12137_aq()
	{
		for (int i = 0; i < State.History.Count - 3; i++)
		{
			State.History[i].Cash = null;
		}
	}

	public List<Type866_B> Method12138_aR()
	{
		List<Type866_B> list = new List<Type866_B>();
		Type866_B today = State.Today;
		foreach (Type866_B item in State.History)
		{
			if (item?.Cash != null && (today == null || item.Day != today.Day))
			{
				list.Add(item);
			}
		}
		if (today?.Cash != null)
		{
			list.Add(today);
		}
		if (list.Count > 3)
		{
			list.RemoveRange(0, list.Count - 3);
		}
		return list;
	}

	public Type1218_G(Type867_b P_0)
	{
		field12288_A = P_0;
		Rng = new Random(P_0.Seed * 7919 + P_0.Day * 104729 + 17);
		Method12295_Ba();
		if (P_0.Rintisan)
		{
			Method12359_BF();
		}
	}

	public void Method12160_ar()
	{
		field12295_a++;
	}

	public void Method12161_aS()
	{
		field12295_a = Math.Max(0, field12295_a - 1);
	}

	public void Method12162_as()
	{
		field12295_a = 0;
	}

	public void Method12164_A(double P_0)
	{
		State.PlaySeconds += P_0;
		Method12296_BB();
		float num = (float)P_0 * MinutesPerSecond;
		if (num <= 0f)
		{
			return;
		}
		float minute = State.Minute;
		State.Minute += num;
		if (TourHold && State.Minute > 630f)
		{
			State.Minute = Mathf.Max(minute, 630f);
		}
		if (Mathf.FloorToInt(minute) != Mathf.FloorToInt(State.Minute))
		{
			Type814_X.Method6289_A(State.Minute);
		}
		if (!field12298_D && State.Minute >= 1020f)
		{
			field12298_D = true;
			if (ShopOpen)
			{
				ShopOpen = false;
				Type814_X.Method6291_A(false);
			}
			Type814_X.Method6302_A(Type870_c.Method6855_b("Sudah jam 17:00. Toko tidak menerima pelanggan baru."), ToastKind.Info, "shop_sign");
		}
		Method12316_BE();
		Method11649_C();
		Method11811_O();
		Method12198_b(num);
		Method12445_d(num);
		Method12202_aU();
		Method12084_aK();
		Method11828_P();
		Method12465_BK();
		Method11912_X();
		Method11860_R();
		Method11667_d();
		Method11787_L();
		Method12215_C(num);
		Method11783_a(num);
		Method12398_c(num);
	}

	public void Method12167_f(bool P_0)
	{
		Method12257_aY();
		if (P_0)
		{
			State.Day++;
		}
		if (P_0)
		{
			Type769_s.Method5900_A();
		}
		field12313_C.Method7760_A(State.Day);
		if (P_0)
		{
			Method12360_Bf();
		}
		State.Minute = 480f;
		State.Today = new Type866_B
		{
			Day = State.Day,
			RepStart = State.Reputation,
			CashStart = State.Money,
			Cash = new List<Type1327_B>()
		};
		field12290_A.Clear();
		field12291_a.Clear();
		Array.Fill(field12292_A, value: false);
		field12295_a = 0;
		field12298_D = false;
		field12294_b = 0f;
		DayActive = true;
		IsGameOver = false;
		Preparing = MorningPrepEnabled;
		ShopOpen = !Preparing;
		InBench = false;
		ProjectOpen = false;
		foreach (Type863_A item in State.Tickets.Where((Type863_A type863_A) => type863_A.State == TicketState.InRepair))
		{
			item.State = TicketState.Queued;
			item.ByAssistant = false;
		}
		Method12388_BG();
		Method11804_n();
		Method12287_BA();
		Method11942_ab();
		Method12343_Be();
		Method12241_aV();
		field12293_B = ((State.Day == 1) ? 4f : Rng.Method10157_A(6f, 16f));
		Method11707_e();
		Method12079_aJ();
		Type814_X.Method6291_A(ShopOpen);
		Type814_X.Method6287_a(State.Day);
	}

	public Type866_B Method12168_aT()
	{
		Method12285_az();
		Type866_B today = State.Today;
		today.Rent = RentToday;
		today.Power = PowerToday;
		Method11805_C(today);
		Method11660_A(today);
		today.Salaries = DailyCosts - today.Unpaid;
		long num = Method12286_c(today);
		long num2 = today.Rent + today.Power + today.Salaries + num;
		Method12297_C(-num2, null);
		Method12136_B(-today.Rent, Type870_c.Method6855_b("Sewa ruko"));
		Method12136_B(-today.Power, Type870_c.Method6855_b("Listrik"));
		Method12136_B(-today.Salaries, Type870_c.Method6855_b("Gaji staf dan biaya perawatan"));
		Method12136_B(-num, Type870_c.Method6855_b("Upah lembur"));
		Type814_X.Method6280_A(State.Money, -num2, Type870_c.Method6855_b("Biaya harian"));
		bool num3 = Method11708_a(today);
		today.RepEnd = State.Reputation;
		State.History.Add(today);
		if (State.History.Count > 60)
		{
			State.History.RemoveAt(0);
		}
		Method12137_aq();
		Method12300_D(today);
		Method12314_BD();
		DayActive = false;
		int num4;
		if (!num3)
		{
			num4 = ((State.Money < -400000) ? 1 : 0);
			if (num4 == 0)
			{
				Method12315_Bd();
			}
		}
		else
		{
			num4 = 1;
		}
		Type814_X.Method6288_A(today);
		if (num4 != 0)
		{
			IsGameOver = true;
			Type814_X.Method6303_A();
		}
		return today;
	}

	public void Method12169_G(bool P_0)
	{
		if (ShopOpen == P_0)
		{
			return;
		}
		if (P_0 && DayActive && State.Minute >= 1020f)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Sudah lewat jam 17:00. Toko buka lagi besok pagi."), ToastKind.Info, "shop_sign");
			return;
		}
		ShopOpen = P_0;
		if (P_0 && Preparing)
		{
			Preparing = false;
			State.Method6805_A("prep_opened");
			if (field12296_C <= 0f)
			{
				Speed = 1f;
			}
		}
		Type814_X.Method6291_A(P_0);
		Type814_X.Method6302_A(P_0 ? Type870_c.Method6855_b("Toko BUKA") : Type870_c.Method6855_b("Toko TUTUP — tidak ada pelanggan baru"), ToastKind.Info, "shop_sign");
	}

	public int Method12176_aD(string P_0)
	{
		if (P_0 == null || !State.ToolLevels.TryGetValue(P_0, out var value))
		{
			return 1;
		}
		return Math.Max(1, value);
	}

	public bool Method12177_ad(string P_0)
	{
		Type1093_E type1093_E = Type1082_a.Method10207_C(P_0);
		if (type1093_E != null && type1093_E.Buy)
		{
			if (State.ToolLevels.TryGetValue(P_0, out var value))
			{
				return value >= 1;
			}
			return false;
		}
		return true;
	}

	public Type1093_E Method12178_n(Type863_A P_0)
	{
		if (P_0 != null)
		{
			return Method12179_A(P_0.Fault, P_0.StepIndex);
		}
		return null;
	}

	public Type1093_E Method12179_A(Type1090_c P_0, int P_1 = 0)
	{
		Type1093_E type1093_E = Type1082_a.Method10202_A(P_0, P_1);
		if (type1093_E == null || Method12177_ad(type1093_E.Id))
		{
			return null;
		}
		return type1093_E;
	}

	public static string Method12180_A(Type1093_E P_0)
	{
		string text = Type870_c.Method6855_b(P_0.Name);
		if (!Type870_c.English)
		{
			return text.ToLowerInvariant();
		}
		return string.Join(" ", from text2 in text.Split(' ')
			select (!(text2 == text2.ToUpperInvariant())) ? text2.ToLowerInvariant() : text2);
	}

	public float Method12181_A(Type1090_c P_0)
	{
		if (P_0 == null)
		{
			return 0f;
		}
		Type1093_E type1093_E = Type1082_a.Method10202_A(P_0);
		if (type1093_E == null)
		{
			return P_0.Weight;
		}
		if (!State.Rintisan)
		{
			if (!P_0.EveryShop || !Method12177_ad(type1093_E.Id))
			{
				return 0f;
			}
			return P_0.Weight;
		}
		return P_0.Weight * (Method12177_ad(type1093_E.Id) ? 1.3f : 0.4f);
	}

	public float Method12182_aE(string P_0)
	{
		return Method12183_b(P_0, Method12176_aD(P_0));
	}

	public float Method12183_b(string P_0, int P_1)
	{
		return (1f + 0.22f * (float)(Math.Max(1, P_1) - 1) + Owned.Sum((Type1095_e type1095_e) => type1095_e.LeniencyAdd) + (ProjectOpen ? RestoLeniencyAdd : 0f)) * Diff.LeniencyMul * (Type976_p.IsMobile ? 1.2f : 1f);
	}

	public static bool Method12184_ae(string P_0)
	{
		if (P_0 != null)
		{
			return Array.IndexOf(Type1082_a.field11228_A, P_0) >= 0;
		}
		return false;
	}

	public float Method12185_aF(string P_0)
	{
		return Method12186_C(P_0, Method12176_aD(P_0));
	}

	public static float Method12186_C(string P_0, int P_1)
	{
		if (!Method12184_ae(P_0))
		{
			return 1f;
		}
		return (P_1 <= 1) ? 1f : ((P_1 != 2) ? 2f : 1.35f);
	}

	public int Method12187_af(string P_0)
	{
		return Method12188_c(P_0, Method12176_aD(P_0));
	}

	public int Method12188_c(string P_0, int P_1)
	{
		if (!Method12184_ae(P_0) || P_1 < 3)
		{
			return 0;
		}
		return Diff.ToolLock;
	}

	public void Method12189_b(long P_0, string P_1)
	{
		Method12297_C(P_0, P_1 ?? "");
		Type814_X.Method6280_A(State.Money, P_0, P_1);
	}

	public void Method12190_B(float P_0)
	{
		if (P_0 > 0f)
		{
			P_0 *= RepGainMul * Mathf.Lerp(1f, 0.3f, Mathf.Clamp(State.Reputation / 100f, 0f, 1f));
		}
		Method12257_aY();
		float reputation = State.Reputation;
		State.Reputation = Mathf.Clamp(State.Reputation + P_0, 0f, 100f);
		field12312_b.Method7760_A(BitConverter.SingleToInt32Bits(State.Reputation));
		Type814_X.Method6281_A(State.Reputation, State.Reputation - reputation);
	}

	public void Method12191_G(int P_0)
	{
		if (P_0 > 0)
		{
			Method12257_aY();
			State.Xp += P_0;
			field12310_a.Method7760_A(State.Xp);
			State.Today.XpGained += P_0;
			Type814_X.Method6282_A(State.Xp, P_0);
			while (State.Level < Type1082_a.MaxLevel && State.Xp >= Type1082_a.Method10213_A(State.Level + 1).XpNeeded)
			{
				State.Level++;
				field12311_B.Method7760_A(State.Level);
				Method11940_aa();
				Type814_X.Method6283_A(State.Level);
				Type841_x.Audio?.Method561_A("level_up");
			}
		}
	}

	public static long Method12192_a(long P_0, long P_1)
	{
		return (long)(Math.Round((double)P_0 / (double)P_1) * (double)P_1);
	}

	public static long Method12193_a(Type1090_c P_0)
	{
		long num = 0L;
		Type1088_b[] parts = P_0.Parts;
		foreach (Type1088_b type1088_b in parts)
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(type1088_b.Id);
			if (type1091_D != null)
			{
				num += (long)Math.Ceiling((double)type1091_D.Price / (double)Math.Max(1, type1091_D.PackQty)) * type1088_b.Qty;
			}
		}
		return num;
	}

	public static long Method12194_A(Type1089_C P_0, Type1090_c P_1)
	{
		return Math.Max(15000L, Method12192_a((long)((float)P_0.BasePrice * P_1.PriceMul + (float)Method12193_a(P_1) * 1.35f), 5000L));
	}

	public static long Method12195_A(long P_0, PriceTier P_1)
	{
		return Math.Max(10000L, Method12192_a((long)((float)P_0 * Type869_C.field7918_A[(int)P_1]), 5000L));
	}

	public float Method12196_A(PriceTier P_0, Type1096_F P_1)
	{
		float num = P_1?.BudgetMul ?? 1f;
		float reputation = State.Reputation;
		float num2 = Method11730_A(P_0);
		return P_0 switch
		{
			PriceTier.Murah => 1f, 
			PriceTier.Wajar => Mathf.Clamp(0.84f + (num - 1f) * 0.5f + reputation * 0.0015f - num2, (num2 > 0f) ? 0.35f : 0.5f, 0.99f), 
			_ => Mathf.Clamp(0.3f + (num - 1f) * 0.9f + reputation * 0.0045f - num2, (num2 > 0f) ? 0.05f : 0.08f, 0.88f), 
		};
	}

	private float Method12197_at()
	{
		float num = Mathf.Lerp(56f, 28f, State.Reputation / 100f) / CustomerMul / ConflictCustomerMul;
		float num2 = State.Minute / 60f;
		if ((num2 >= 11.5f && num2 <= 13.5f) || (num2 >= 15.5f && num2 <= 16.8f))
		{
			num *= 0.75f;
		}
		return num * Rng.Method10157_A(0.55f, 1.5f);
	}

	private void Method12198_b(float P_0)
	{
		if (!ShopOpen || State.Minute >= 1005f || (TourHold && State.Method6804_B("first_customer")))
		{
			return;
		}
		field12293_B -= P_0;
		if (!(field12293_B > 0f))
		{
			if (field12291_a.Count >= 3 || field12290_A.Count >= 3 + SeatCapacity)
			{
				field12293_B = 6f;
				return;
			}
			field12293_B = Method12197_at();
			Method12200_A();
		}
	}

	private Type862_z Method12199_A(Type1096_F P_0)
	{
		return new Type862_z
		{
			Id = State.NextCustomerId++,
			ArchetypeId = P_0.Id,
			Name = Rng.Method10159_A(P_0.Names)
		};
	}

	public Type1279_k Method12200_A(string P_0 = null, string P_1 = null, string P_2 = null)
	{
		bool flag = State.Day == 1 && State.Today.Accepted == 0 && !State.Method6804_B("first_customer");
		if (flag && P_0 == null)
		{
			State.Method6805_A("first_customer");
			P_0 = "radio";
			P_1 = "radio_suara";
			P_2 = "kakek";
		}
		Type1096_F field12473_A = Type1082_a.Method10209_D(P_2) ?? Rng.Method10160_A(Type1082_a.field11248_A, (Type1096_F type1096_F) => type1096_F.Weight);
		List<Type1089_C> list = Type1082_a.field11243_A.Where(Method12374_a).ToList();
		float value;
		Type1089_C type1089_C = Type1082_a.Method10204_a(P_0) ?? Rng.Method10160_A(list, (Type1089_C type1089_C2) => type1089_C2.Weight * (field12473_A.Likes.TryGetValue(type1089_C2.Id, out value) ? value : 1f) * Method12063_A(type1089_C2));
		List<Type1090_c> list2 = (from type1090_c2 in Type1082_a.Method10210_d(type1089_C.Id)
			where Method12181_A(type1090_c2) > 0f
			select type1090_c2).ToList();
		Type1090_c type1090_c = Type1082_a.Method10205_B(P_1) ?? Rng.Method10160_A(list2, Method12181_A);
		bool waitInShop = flag || (type1090_c.WorkMinutes <= 60 && State.Minute < 900f && Rng.Method10158_A(0.55f));
		bool num = Method12179_A(type1090_c) != null;
		if (num)
		{
			waitInShop = false;
		}
		Type863_A type863_A = new Type863_A
		{
			No = 0,
			DeviceId = type1089_C.Id,
			FaultId = type1090_c.Id,
			Complaint = Rng.Method10159_A(type1090_c.Complaints),
			Customer = Method12199_A(field12473_A),
			State = TicketState.Offered,
			WaitInShop = waitInShop,
			Seed = Rng.Next(1, int.MaxValue)
		};
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = type863_A.Customer,
			Purpose = VisitPurpose.DropOff,
			Ticket = type863_A,
			SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s"),
			CarryingDevice = true,
			field12713_b = (float)Rng.NextDouble()
		};
		Method11679_A(type1279_k, field12473_A, type1090_c, flag);
		if (flag && TourHold)
		{
			type1279_k.field12713_b = 0f;
		}
		if (num)
		{
			type1279_k.RushWanted = false;
			type863_A.WaitInShop = false;
		}
		if (type1089_C.Id == "pc")
		{
			Method12064_A(type1279_k, field12473_A);
		}
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	private void Method12201_A(Type863_A P_0, Type865_a P_1)
	{
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = P_0.Customer,
			Purpose = VisitPurpose.Pickup,
			Ticket = P_0,
			SpawnMarker = (Rng.Method10158_A(0.5f) ? "spawn_n" : "spawn_s"),
			CarryingDevice = false
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
	}

	private void Method12202_aU()
	{
		if (State.Minute >= 1010f || field12291_a.Count >= 3)
		{
			return;
		}
		for (int i = 0; i < State.Pickups.Count; i++)
		{
			Type865_a type865_a = State.Pickups[i];
			if (type865_a.Day < State.Day || (type865_a.Day == State.Day && type865_a.Minute <= State.Minute))
			{
				Type863_A field12475_A = State.Method6806_a(type865_a.TicketNo);
				if (field12475_A == null || !field12475_A.IsActive)
				{
					State.Pickups.RemoveAt(i);
					i--;
				}
				else if (!field12290_A.Any((Type1279_k P_0) => P_0.Ticket == field12475_A))
				{
					Method12201_A(field12475_A, type865_a);
					break;
				}
			}
		}
	}

	private void Method12203_a(Type863_A P_0, int P_1, float P_2)
	{
		Type865_a type865_a = State.Pickups.FirstOrDefault((Type865_a type865_a2) => type865_a2.TicketNo == P_0.No);
		if (type865_a == null)
		{
			type865_a = new Type865_a
			{
				TicketNo = P_0.No
			};
			State.Pickups.Add(type865_a);
		}
		type865_a.Day = P_1;
		type865_a.Minute = P_2;
		P_0.DueDay = P_1;
		P_0.DueMinute = P_2;
	}

	private void Method12204_K(Type1279_k P_0)
	{
		field12290_A.Add(P_0);
		Type814_X.Method6292_A(P_0);
	}

	private void Method12205_k(Type1279_k P_0)
	{
		if (P_0.SeatIndex >= 0 && P_0.SeatIndex < field12292_A.Length)
		{
			field12292_A[P_0.SeatIndex] = false;
		}
		P_0.SeatIndex = -1;
		field12291_a.Remove(P_0);
		P_0.Phase = VisitPhase.Gone;
		field12290_A.Remove(P_0);
		Type814_X.Method6294_B(P_0);
	}

	private void Method12206_A(Type1279_k P_0, VisitPhase P_1)
	{
		P_0.Phase = P_1;
		P_0.PhaseMinutes = 0f;
		Type814_X.Method6293_a(P_0);
	}

	private void Method12207_L(Type1279_k P_0)
	{
		if (P_0.SeatIndex >= 0)
		{
			field12292_A[P_0.SeatIndex] = false;
			P_0.SeatIndex = -1;
		}
		if (!field12291_a.Contains(P_0))
		{
			field12291_a.Add(P_0);
		}
		P_0.QueueIndex = field12291_a.IndexOf(P_0);
		float patienceMax = (P_0.Patience = 45f * (P_0.Profile.Arch?.PatienceMul ?? 1f) * PatienceMul);
		P_0.PatienceMax = patienceMax;
		Method12206_A(P_0, VisitPhase.ToQueue);
	}

	private static bool Method12208_l(Type1279_k P_0)
	{
		bool flag = P_0.Purpose == VisitPurpose.Pickup && P_0.Ticket != null;
		if (flag)
		{
			TicketState state = P_0.Ticket.State;
			bool flag2 = (uint)(state - 3) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	private void Method12209_au()
	{
		if (field12291_a.Count < 2 || field12291_a[0].Phase == VisitPhase.BeingServed || Method12208_l(field12291_a[0]))
		{
			return;
		}
		int num = field12291_a.FindIndex(Method12208_l);
		if (num < 1)
		{
			return;
		}
		Type1279_k item = field12291_a[num];
		field12291_a.RemoveAt(num);
		field12291_a.Insert(0, item);
		for (int i = 0; i < field12291_a.Count; i++)
		{
			Type1279_k type1279_k = field12291_a[i];
			if (type1279_k.QueueIndex != i)
			{
				type1279_k.QueueIndex = i;
				VisitPhase phase = type1279_k.Phase;
				if ((uint)(phase - 1) <= 1u)
				{
					Method12206_A(type1279_k, VisitPhase.ToQueue);
				}
				else
				{
					Type814_X.Method6293_a(type1279_k);
				}
			}
		}
		field12294_b = 0f;
	}

	private void Method12210_M(Type1279_k P_0)
	{
		int num = field12291_a.IndexOf(P_0);
		if (num < 0)
		{
			return;
		}
		field12291_a.RemoveAt(num);
		P_0.QueueIndex = -1;
		for (int i = 0; i < field12291_a.Count; i++)
		{
			Type1279_k type1279_k = field12291_a[i];
			if (type1279_k.QueueIndex != i)
			{
				type1279_k.QueueIndex = i;
				if (type1279_k.Phase == VisitPhase.InQueue && i == 0)
				{
					Method12211_m(type1279_k);
				}
				else
				{
					Type814_X.Method6293_a(type1279_k);
				}
			}
		}
		field12294_b = 0f;
	}

	private void Method12211_m(Type1279_k P_0)
	{
		P_0.Patience = Mathf.Max(P_0.Patience, P_0.PatienceMax * 0.6f);
		Method12206_A(P_0, VisitPhase.AtCounter);
		if (P_0.Purpose == VisitPurpose.Courier)
		{
			Method12085_h(P_0);
		}
		else if (P_0.Purpose == VisitPurpose.DataBuyer)
		{
			Method12450_R(P_0);
		}
		else if (P_0.Purpose == VisitPurpose.Scammer)
		{
			Method12473_T(P_0);
		}
		else if (P_0.Purpose == VisitPurpose.Child)
		{
			Method12217_A(P_0, Type1295_p.field12882_E);
		}
		else
		{
			object obj;
			if (!P_0.BuysShelfPc)
			{
				if (P_0.Purpose == VisitPurpose.DropOff)
				{
					Type863_A ticket = P_0.Ticket;
					obj = ((ticket != null && ticket.IsWarranty) ? Type1270_I.field12619_A : (P_0.Returning ? Type1295_p.field12878_c : Type1207_C.field12093_A));
				}
				else
				{
					obj = Type1207_C.field12108_h;
				}
			}
			else
			{
				obj = Type1207_C.field12109_I;
			}
			Method12217_A(P_0, (string[])obj);
		}
		Type841_x.Audio?.Method561_A("desk_bell", -6f);
	}

	public void Method12212_N(Type1279_k P_0)
	{
		if (P_0 == null || !field12290_A.Contains(P_0))
		{
			return;
		}
		switch (P_0.Phase)
		{
		case VisitPhase.ToQueue:
			if (P_0.Purpose == VisitPurpose.Letter)
			{
				Method11831_H(P_0);
			}
			else if (P_0.QueueIndex <= 0)
			{
				Method12211_m(P_0);
			}
			else
			{
				Method12206_A(P_0, VisitPhase.InQueue);
			}
			break;
		case VisitPhase.ToSeat:
			Method12206_A(P_0, VisitPhase.Seated);
			break;
		case VisitPhase.Leaving:
			Method12205_k(P_0);
			break;
		}
	}

	private void Method12213_n(Type1279_k P_0)
	{
		int num = -1;
		List<int> list = (from num4 in Enumerable.Range(0, field12292_A.Length)
			where Method12357_g(num4) && !field12292_A[num4]
			select num4).ToList();
		if (list.Count > 0)
		{
			num = Rng.Method10159_A(list);
			field12292_A[num] = true;
		}
		P_0.SeatIndex = num;
		float num2 = P_0.Ticket?.Fault?.WorkMinutes ?? 40;
		float patienceMax = (P_0.Patience = (170f + num2 * 1.2f) * (P_0.Profile.Arch?.PatienceMul ?? 1f) * PatienceMul * ((num < 0) ? 0.7f : 1f));
		P_0.PatienceMax = patienceMax;
		Method12206_A(P_0, VisitPhase.ToSeat);
	}

	private void Method12214_A(Type1279_k P_0, bool P_1 = false, bool P_2 = false)
	{
		Method12210_M(P_0);
		if (P_0.SeatIndex >= 0)
		{
			field12292_A[P_0.SeatIndex] = false;
			P_0.SeatIndex = -1;
		}
		P_0.Angry = P_1;
		P_0.Happy = P_2;
		Method12206_A(P_0, VisitPhase.Leaving);
	}

	private void Method12215_C(float P_0)
	{
		float num = P_0 * ConflictPatienceDrain;
		if (TourHold)
		{
			num = 0f;
		}
		for (int num2 = field12290_A.Count - 1; num2 >= 0; num2--)
		{
			Type1279_k type1279_k = field12290_A[num2];
			type1279_k.PhaseMinutes += P_0;
			switch (type1279_k.Phase)
			{
			case VisitPhase.ToQueue:
			case VisitPhase.ToSeat:
			case VisitPhase.Leaving:
				if ((!ActorsAttached && type1279_k.PhaseMinutes > 2.5f) || type1279_k.PhaseMinutes > 90f)
				{
					Method12212_N(type1279_k);
				}
				break;
			case VisitPhase.InQueue:
			case VisitPhase.AtCounter:
				type1279_k.Patience -= num;
				if (type1279_k.Patience <= 0f)
				{
					Method12216_O(type1279_k);
				}
				break;
			case VisitPhase.Seated:
			{
				bool flag = type1279_k.Ticket != null;
				if (flag)
				{
					TicketState state = type1279_k.Ticket.State;
					bool flag2 = (uint)(state - 3) <= 1u;
					flag = flag2;
				}
				if (flag)
				{
					if (field12291_a.Count < 3)
					{
						type1279_k.Purpose = VisitPurpose.Pickup;
						Method12207_L(type1279_k);
					}
				}
				else
				{
					type1279_k.Patience -= num;
					if (type1279_k.Patience <= 0f)
					{
						Method12216_O(type1279_k);
					}
				}
				break;
			}
			}
		}
	}

	private void Method12216_O(Type1279_k P_0)
	{
		if (P_0.Purpose == VisitPurpose.Courier)
		{
			Method12088_J(P_0);
			return;
		}
		if (P_0.Purpose == VisitPurpose.DataBuyer)
		{
			Method12451_r(P_0);
			return;
		}
		if (P_0.Purpose == VisitPurpose.Child)
		{
			Method11817_g(P_0);
			return;
		}
		if (P_0.Purpose == VisitPurpose.Scammer)
		{
			Method12479_W(P_0);
			return;
		}
		if (P_0.Purpose == VisitPurpose.Pickup)
		{
			Type1316_w type1316_w = P_0.Ticket?.Pc;
			if (type1316_w != null && type1316_w.Own)
			{
				Method12217_A(P_0, Type1207_C.field12117_M);
				Method12089_j(P_0);
				return;
			}
		}
		Method12217_A(P_0, Type1207_C.field12117_M);
		State.Today.Lost++;
		if (P_0.Ticket != null && P_0.Ticket.IsActive)
		{
			Method12190_B(-2f);
			Method12203_a(P_0.Ticket, State.Day + 1, Rng.Method10157_A(540f, 660f));
			P_0.Ticket.WaitInShop = false;
			Type814_X.Method6298_a(P_0.Ticket);
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} capek menunggu dan pulang. Servisan diambil besok.", P_0.NameText), ToastKind.Bad);
		}
		else
		{
			Method12190_B(-3f);
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} pergi karena terlalu lama menunggu!", P_0.NameText), ToastKind.Bad);
		}
		Method12214_A(P_0, true);
	}

	private string Method12217_A(Type1279_k P_0, string[] P_1)
	{
		Type1207_C.Type1208_A type1208_A = Type1207_C.Method11546_A(Rng, P_1, State.Minute);
		P_0.LastLine = type1208_A.Text;
		Type814_X.Method6295_A(P_0, type1208_A.Text);
		Type841_x.Audio?.Method585_A(P_0.Profile.Voice, type1208_A.VoiceKey);
		return type1208_A.Text;
	}

	public Type1280_L Method12220_o(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.DropOff)
		{
			return null;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		Type863_A ticket = P_0.Ticket;
		long num = Method12222_O(ticket);
		bool flag = Type1106_j.Method10747_A(ticket);
		long num2 = (flag ? 0 : Method12193_a(ticket.Fault));
		Type1280_L type1280_L = new Type1280_L
		{
			field12722_A = P_0,
			field12723_A = ticket,
			field12729_a = ticket.WaitInShop,
			field12727_A = num2,
			field12728_A = flag,
			field12731_a = (P_0.LastLine ?? Type1207_C.Method11544_A(Type1207_C.Method11543_A(Rng, Type1207_C.field12093_A), State.Minute)),
			field12732_B = ticket.Complaint,
			field12733_B = (!ticket.IsPc && ActiveJobCount >= QueueCapacity),
			field12738_c = ticket.IsWarranty,
			field12742_A = ticket.Pc,
			field12743_B = ((ticket.Pc == null) ? 0 : Math.Max(0L, Method12192_a((long)((float)ticket.Pc.Budget * Diff.PcDeposit), 50000L))),
			field12735_C = P_0.RushWanted,
			field12736_A = (P_0.RushWanted ? Method11678_a(ticket) : 0f),
			field12739_A = Method12179_A(ticket.Fault)
		};
		if (type1280_L.field12739_A != null)
		{
			type1280_L.field12740_a = Method12363_A(type1280_L.field12739_A.Levels[0]);
		}
		for (int i = 0; i < 3; i++)
		{
			type1280_L.field12724_A[i] = (ticket.IsWarranty ? 0 : Method12195_A(num, (PriceTier)i));
			type1280_L.field12737_B[i] = Method12223_a(type1280_L.field12724_A[i]);
			type1280_L.field12725_A[i] = Method12196_A((PriceTier)i, P_0.Profile.Arch);
			type1280_L.field12726_a[i] = type1280_L.field12724_A[i] - num2;
		}
		Method12221_A(ticket, out var num3, out var num4);
		type1280_L.field12730_A = (ticket.WaitInShop ? Type870_c.Method6855_b("Ditunggu di toko") : ((num3 > State.Day + 1) ? Type870_c.Method6859_A("Diambil {0} hari lagi", num3 - State.Day) : ((num3 > State.Day) ? Type870_c.Method6855_b("Diambil besok pagi") : Type870_c.Method6859_A("Diambil jam {0}", Type1077_y.Method10143_A(num4)))));
		type1280_L.field12741_A = num3;
		return type1280_L;
	}

	private void Method12221_A(Type863_A P_0, out int P_1, out float P_2)
	{
		float num = P_0.Fault.WorkMinutes;
		if (P_0.IsPc)
		{
			P_1 = Method12067_F(Method12179_A(P_0.Fault) != null);
			P_2 = 600 + Math.Abs(P_0.Seed % 5) * 30;
			return;
		}
		if (Method12179_A(P_0.Fault) != null)
		{
			P_1 = State.Day + 3;
			P_2 = 540 + Math.Abs(P_0.Seed % 5) * 30;
			return;
		}
		if (P_0.WaitInShop)
		{
			P_1 = State.Day;
			P_2 = Mathf.Ceil((State.Minute + num * 2.2f + 60f) / 15f) * 15f;
			return;
		}
		float num2 = State.Minute + num * 2.5f + 60f;
		if (num2 > 980f)
		{
			P_1 = State.Day + 1;
			P_2 = 540 + Math.Abs(P_0.Seed % 5) * 30;
		}
		else
		{
			P_1 = State.Day;
			P_2 = Mathf.Ceil(num2 / 30f) * 30f;
		}
	}

	private long Method12222_O(Type863_A P_0)
	{
		long num = Method12194_A(P_0.Device, P_0.Fault);
		float quoteMul = QuoteMul;
		if (quoteMul != 1f)
		{
			return Math.Max(15000L, Method12192_a((long)((float)num * quoteMul), 5000L));
		}
		return num;
	}

	private static long Method12223_a(long P_0)
	{
		return Method12192_a((long)((float)P_0 * 1.5f), 5000L);
	}

	public Type1282_l Method12224_A(Type1279_k P_0, PriceTier P_1, bool P_2 = false)
	{
		Type1282_l type1282_l = new Type1282_l();
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.DropOff)
		{
			type1282_l.field12749_A = QuoteOutcome.Refused;
			return type1282_l;
		}
		if (P_0.Ticket.IsWarranty)
		{
			return Method11674_C(P_0);
		}
		if (!P_0.Ticket.IsPc && ActiveJobCount >= QueueCapacity)
		{
			type1282_l.field12749_A = QuoteOutcome.QueueFull;
			type1282_l.field12750_A = Type870_c.Method6855_b("Rak antrian penuh!");
			return type1282_l;
		}
		P_2 &= P_0.RushWanted;
		float num = Method12196_A(P_1, P_0.Profile.Arch);
		if (P_0.RushWanted)
		{
			num = (P_2 ? Mathf.Min(0.99f, num + 0.05f) : Mathf.Max(0.05f, num - 0.2f));
		}
		if (P_0.field12713_b >= num)
		{
			if (P_0.field12714_b == 0)
			{
				P_0.field12714_b++;
				type1282_l.field12749_A = QuoteOutcome.Haggle;
				type1282_l.field12750_A = Method12217_A(P_0, Type1207_C.field12097_C);
				return type1282_l;
			}
			type1282_l.field12749_A = QuoteOutcome.Refused;
			type1282_l.field12750_A = Method12217_A(P_0, Type1207_C.field12098_c);
			State.Today.Lost++;
			Method12190_B(-0.5f);
			P_0.CarryingDevice = !P_0.Ticket.IsPc;
			Method12214_A(P_0);
			return type1282_l;
		}
		Type863_A ticket = P_0.Ticket;
		ticket.No = State.NextTicketNo++;
		ticket.Tier = P_1;
		ticket.Price = Method12195_A(Method12222_O(ticket), P_1);
		ticket.State = TicketState.Queued;
		ticket.AcceptedDay = State.Day;
		ticket.AcceptedMinute = State.Minute;
		Method12221_A(ticket, out var num2, out var num3);
		if (P_2)
		{
			ticket.Rush = true;
			ticket.WaitInShop = true;
			num2 = (ticket.RushDay = State.Day);
			num3 = (ticket.RushMinute = Method11678_a(ticket));
			ticket.Price = Method12223_a(ticket.Price);
		}
		ticket.DueDay = num2;
		ticket.DueMinute = num3;
		State.Tickets.Add(ticket);
		Method12241_aV();
		State.Today.Accepted++;
		P_0.CarryingDevice = false;
		if (ticket.IsPc)
		{
			Method12068_I(ticket);
		}
		type1282_l.field12749_A = QuoteOutcome.Accepted;
		type1282_l.field12751_A = ticket;
		Type1207_C.Type1208_A type1208_A = Type1207_C.Method11546_A(Rng, (P_1 == PriceTier.Murah) ? Type1207_C.field12096_b : Type1207_C.field12095_B, State.Minute);
		Type1207_C.Type1208_A type1208_A2 = (ticket.WaitInShop ? Type1207_C.Method11546_A(Rng, Type1207_C.field12102_e, State.Minute) : ((num2 > State.Day + 1) ? new Type1207_C.Type1208_A(Type1207_C.Method11543_A(Rng, ticket.IsPc ? Type1207_C.field12106_g : Type1207_C.field12105_G).Replace("{n}", (num2 - State.Day).ToString()), null) : ((num2 > State.Day) ? Type1207_C.Method11546_A(Rng, Type1207_C.field12107_H, State.Minute) : ((!(Type1207_C.Method11545_A(num3) != Type1207_C.Method11545_A(State.Minute))) ? Type1207_C.Method11546_A(Rng, Type1207_C.field12103_F, State.Minute) : Type1207_C.Method11546_A(Rng, Type1207_C.field12104_f, num3)))));
		if (P_2)
		{
			type1208_A2 = new Type1207_C.Type1208_A(Type1207_C.Method11543_A(Rng, Type1270_I.field12627_E), null);
		}
		type1282_l.field12750_A = type1208_A.Text + " " + type1208_A2.Text;
		P_0.LastLine = type1282_l.field12750_A;
		Type814_X.Method6295_A(P_0, type1282_l.field12750_A);
		Type841_x.Audio?.Method585_A(P_0.Profile.Voice, type1208_A.VoiceKey, -2f, type1208_A2.VoiceKey);
		Type841_x.Audio?.Method561_A("pen_scribble");
        Type814_X.Method6297_A(ticket);
        if (!ticket.IsPc)
        {
            ticket.PaymentRequired=true;
            P_0.Phase=VisitPhase.BeingServed;
            return type1282_l;
        }
        Method12210_M(P_0);
		if (ticket.WaitInShop)
		{
			Method12213_n(P_0);
			if (ticket.Rush)
			{
				float patienceMax = (P_0.Patience = Mathf.Max(20f, ticket.RushMinute - State.Minute + 25f));
				P_0.PatienceMax = patienceMax;
			}
		}
		else
		{
			Method12203_a(ticket, num2, num3);
			Method12214_A(P_0);
		}
		return type1282_l;
	}

    public void SosyFinishPayment(Type863_A ticket)
    {
        var visit=Visits.FirstOrDefault(v=>v.Ticket==ticket);
        if(visit==null || visit.Phase!=VisitPhase.BeingServed)return;
        Method12210_M(visit);
        if(ticket.WaitInShop) Method12213_n(visit);
        else {Method12203_a(ticket,ticket.DueDay,ticket.DueMinute);Method12214_A(visit);}
    }

	public void Method12225_P(Type1279_k P_0)
	{
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed)
		{
			return;
		}
		if (P_0.Purpose == VisitPurpose.DropOff)
		{
			Type863_A ticket = P_0.Ticket;
			if (ticket != null && !ticket.IsWarranty && Method12179_A(ticket.Fault) != null)
			{
				Method12217_A(P_0, Type1207_C.field12100_d);
				if (ticket.IsPc)
				{
					State.Today.NoPc++;
				}
				else
				{
					State.Today.NoTool++;
					State.Today.NoToolValue += Method12195_A(Method12222_O(ticket), PriceTier.Wajar);
				}
				P_0.CarryingDevice = !ticket.IsPc;
				Method12214_A(P_0);
				return;
			}
		}
		Method12217_A(P_0, Type1207_C.field12099_D);
		State.Today.Lost++;
		Method12190_B(-0.5f);
		int carryingDevice;
		if (P_0.Purpose == VisitPurpose.DropOff)
		{
			Type863_A ticket2 = P_0.Ticket;
			carryingDevice = ((ticket2 == null || !ticket2.IsPc) ? 1 : 0);
		}
		else
		{
			carryingDevice = 0;
		}
		P_0.CarryingDevice = (byte)carryingDevice != 0;
		Method12214_A(P_0);
	}

	public void Method12226_p(Type1279_k P_0)
	{
		if (P_0 != null && P_0.Phase == VisitPhase.BeingServed)
		{
			Method12206_A(P_0, VisitPhase.AtCounter);
			Method12209_au();
		}
	}

	public Type1283_M Method12227_Q(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.Pickup)
		{
			return null;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		Type863_A ticket = P_0.Ticket;
		Type1283_M type1283_M = new Type1283_M();
		type1283_M.field12752_A = P_0;
		type1283_M.field12753_A = ticket;
		Type1283_M type1283_M2 = type1283_M;
		TicketState state = ticket.State;
		bool field12754_A = (uint)(state - 3) <= 1u;
		type1283_M2.field12754_A = field12754_A;
		type1283_M.field12755_a = ticket.State == TicketState.Failed;
		type1283_M.field12756_B = ((!ticket.Rush) ? Method12228_o(ticket) : ((ticket.FinishedDay > 0) ? (!Method11680_B(ticket)) : Method11681_b(ticket)));
		type1283_M.field12757_A = P_0.LastLine ?? Type1207_C.Method11543_A(Rng, P_0.BuysShelfPc ? Type1207_C.field12109_I : Type1207_C.field12108_h);
		type1283_M.field12758_b = ticket.Rush;
		type1283_M.field12759_C = ticket.IsWarranty;
		Type1283_M type1283_M3 = type1283_M;
		TicketState state2 = ticket.State;
		bool flag = (uint)(state2 - 3) <= 1u;
		type1283_M3.field12760_c = !flag && Method12178_n(ticket) != null;
		Type1283_M type1283_M4 = type1283_M;
		Method12429_A(type1283_M4);
		return type1283_M4;
	}

	private bool Method12228_o(Type863_A P_0)
	{
		bool flag = P_0.FinishedDay > 0;
		if (flag)
		{
			TicketState state = P_0.State;
			bool flag2 = (uint)(state - 3) <= 1u;
			flag = flag2;
		}
		bool num = flag;
		int num2 = (num ? P_0.FinishedDay : State.Day);
		float num3 = (num ? P_0.FinishedMinute : State.Minute);
		if (num2 <= P_0.DueDay)
		{
			if (num2 == P_0.DueDay)
			{
				return num3 > P_0.DueMinute + 30f;
			}
			return false;
		}
		return true;
	}

	public Type1284_m Method12229_A(Type1279_k P_0, int P_1 = -1)
	{
		Type1284_m type1284_m = new Type1284_m
		{
			field12770_A = P_0?.Ticket
		};
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.Pickup)
		{
			return type1284_m;
		}
		Type863_A field12477_A = P_0.Ticket;
		Type865_a type865_a = State.Pickups.FirstOrDefault((Type865_a type865_a2) => type865_a2.TicketNo == field12477_A.No);
		TicketState state = field12477_A.State;
		if ((uint)(state - 3) > 1u)
		{
			if (Method12178_n(field12477_A) != null)
			{
				type1284_m.field12779_A = Method12217_A(P_0, Type1207_C.field12101_E);
				type1284_m.field12772_a = (type1284_m.field12773_B = true);
				type1284_m.field12777_a = -1f;
				Method12190_B(-1f);
				if (field12477_A.State == TicketState.InRepair)
				{
					field12477_A.ByAssistant = false;
				}
				field12477_A.State = TicketState.Cancelled;
				State.Pickups.RemoveAll((Type865_a type865_a2) => type865_a2.TicketNo == field12477_A.No);
				Method12071_J(field12477_A);
				Method12241_aV();
				Type814_X.Method6298_a(field12477_A);
				Type814_X.Method6302_A(field12477_A.IsPc ? Type870_c.Method6859_A("{0} membatalkan pesanan PC {1}: Set Rakit PC belum ada.", P_0.NameText, Type1077_y.Method10145_A(field12477_A.No)) : Type870_c.Method6859_A("{0} membawa pulang barangnya: alat untuk servis {1} belum ada.", P_0.NameText, Type1077_y.Method10145_A(field12477_A.No)), ToastKind.Bad);
				P_0.CarryingDevice = !field12477_A.IsPc;
				State.Today.Lost++;
				Method12214_A(P_0);
				return type1284_m;
			}
			int num = (type865_a?.Attempts ?? 0) + 1;
			type1284_m.field12779_A = Method12217_A(P_0, Type1207_C.field12112_j);
			if (num >= 3)
			{
				type1284_m.field12772_a = true;
				type1284_m.field12777_a = -4f;
				Method12190_B(-4f);
				if (field12477_A.State == TicketState.InRepair)
				{
					field12477_A.ByAssistant = false;
				}
				field12477_A.State = TicketState.Cancelled;
				State.Pickups.RemoveAll((Type865_a type865_a2) => type865_a2.TicketNo == field12477_A.No);
				Method12071_J(field12477_A);
				Method12241_aV();
				Type814_X.Method6298_a(field12477_A);
				Type814_X.Method6302_A(field12477_A.IsPc ? Type870_c.Method6859_A("{0} membatalkan pesanan PC {1} dan minta uang mukanya kembali.", P_0.NameText, Type1077_y.Method10145_A(field12477_A.No)) : Type870_c.Method6859_A("{0} membatalkan servis {1} dan membawa pulang barangnya.", P_0.NameText, Type1077_y.Method10145_A(field12477_A.No)), ToastKind.Bad);
				P_0.CarryingDevice = !field12477_A.IsPc;
				State.Today.Lost++;
				Method12214_A(P_0, true);
				return type1284_m;
			}
			type1284_m.field12771_A = true;
			type1284_m.field12777_a = -1f;
			Method12190_B(-1f);
			bool flag = State.Minute + 100f < 1000f;
			Method12203_a(field12477_A, flag ? State.Day : (State.Day + 1), flag ? (State.Minute + 100f) : Rng.Method10157_A(540f, 660f));
			State.Pickups.First((Type865_a type865_a2) => type865_a2.TicketNo == field12477_A.No).Attempts = num;
			Method12214_A(P_0);
			return type1284_m;
		}
		bool flag2 = field12477_A.State == TicketState.Failed;
		bool isWarranty = field12477_A.IsWarranty;
		bool flag3 = field12477_A.Rush && !Method11680_B(field12477_A);
		bool flag4 = (field12477_A.Rush ? flag3 : Method12228_o(field12477_A));
		Type1332_d type1332_d = Method12431_a(field12477_A, P_1);
		float num2;
		if (flag2)
		{
			num2 = 1f;
		}
		else
		{
			num2 = 1f + 4f * Mathf.Clamp(field12477_A.Quality, 0f, 1f);
			if (!isWarranty)
			{
				if (field12477_A.Tier == PriceTier.Murah)
				{
					num2 += 0.4f;
				}
				if (field12477_A.Tier == PriceTier.Mahal)
				{
					num2 -= 0.5f;
				}
			}
			if (field12477_A.Rush)
			{
				num2 += (flag3 ? (-2f) : 0.5f);
			}
			else if (flag4)
			{
				num2 -= 1f;
			}
			if (field12477_A.Extra == 3)
			{
				num2 += 0.5f;
			}
			type1284_m.field12782_c = field12477_A.KwParts > 0 && Rng.Method10158_A(Type1267_g.field12536_u);
			if (type1284_m.field12782_c)
			{
				num2 -= 3f;
			}
			if (field12477_A.IsPc)
			{
				num2 += Method12070_i(field12477_A);
			}
			num2 = Mathf.Clamp(Mathf.Round(num2 * 2f) / 2f, 1f, 5f);
			if (type1332_d != null && type1332_d.field13104_A > 0f)
			{
				num2 = Mathf.Max(1f, num2 - type1332_d.field13104_A);
			}
		}
		long num3 = ((flag2 || isWarranty) ? 0 : (flag3 ? Method12192_a((long)((float)field12477_A.Price * 0.5f), 5000L) : field12477_A.Price));
		if (field12477_A.IsPc)
		{
			num3 = Method12069_A(field12477_A, flag2);
		}
		num3 -= field12477_A.AdvancePaid;
        long num4 = 0L;
		float num5 = P_0.Profile.Arch?.BudgetMul ?? 1f;
		if (!flag2 && !isWarranty && num2 >= 4.5f && Rng.Method10158_A(0.45f * num5))
		{
			num4 = Math.Max(1000L, Method12192_a((long)((float)field12477_A.Price * Rng.Method10157_A(0.05f, 0.14f)), 1000L));
		}
		if (field12477_A.Extra == 3 && num4 == 0L && !flag2 && num2 >= 4f)
		{
			num4 = Math.Max(2000L, Method12192_a((long)((float)field12477_A.Price * 0.08f), 1000L));
		}
		if (type1332_d != null && type1332_d.field13105_b)
		{
			num4 = 0L;
		}
		float num6 = (flag2 ? (-5f) : ((num2 - 3f) * 0.9f));
		if (isWarranty)
		{
			num6 = (flag2 ? (-6f) : ((field12477_A.Quality >= 0.78f) ? 2f : num6));
		}
		if (type1284_m.field12782_c)
		{
			num6 -= 2f;
		}
		if (flag3 && !flag2)
		{
			num6 -= 1f;
		}
		int num7 = (flag2 ? 2 : Mathf.RoundToInt(8f * (float)field12477_A.Fault.Difficulty * (0.6f + 0.8f * field12477_A.Quality)));
		if (isWarranty)
		{
			num7 = Math.Max(1, num7 / 2);
		}
		type1284_m.field12781_C = flag3 && !flag2;
		type1284_m.field12780_b = field12477_A.Rush && !flag3 && !flag2;
		type1284_m.field12783_D = isWarranty;
		field12477_A.Stars = num2;
		field12477_A.Tip = num4;
		field12477_A.State = TicketState.Delivered;
		field12477_A.SlotIndex = -1;
		State.Pickups.RemoveAll((Type865_a type865_a2) => type865_a2.TicketNo == field12477_A.No);
		State.Today.Served++;
		State.Today.Income += num3;
		State.Today.Tips += num4;
		State.Today.StarsSum += num2;
		State.Today.StarsCount++;
		if (flag2)
		{
			State.Today.Failed++;
		}
		State.TotalIncome += num3 + num4;
		State.TotalServed++;
		Method12298_A(field12477_A, num2, flag2, isWarranty);
		if (num3 + num4 != 0L)
		{
			Method12189_b(num3 + num4, field12477_A.IsPc ? Type870_c.Method6859_A("PC {0}", Type1077_y.Method10145_A(field12477_A.No)) : Type870_c.Method6859_A("Servis {0}", Type1077_y.Method10145_A(field12477_A.No)));
			Type841_x.Audio?.Method561_A("cash_register");
		}
		Method12432_A(P_0, field12477_A, type1332_d, type1284_m, num3);
		float reputation = State.Reputation;
		Method12190_B(num6);
		num6 = State.Reputation - reputation;
		Method12191_G(num7);
		type1284_m.field12774_A = num3;
		type1284_m.field12775_a = num4;
		type1284_m.field12776_A = num2;
		type1284_m.field12777_a = num6;
		type1284_m.field12778_A = num7;
		string[] array = (flag2 ? Type1207_C.field12116_l : ((num2 >= 4.5f) ? Type1207_C.field12113_K : ((num2 >= 3f) ? Type1207_C.field12114_k : Type1207_C.field12115_L)));
		if (P_0.BuysShelfPc)
		{
			array = (flag2 ? Type1207_C.field12111_J : Type1207_C.field12110_i);
		}
		else if (type1284_m.field12782_c)
		{
			array = Type1270_I.field12630_f;
		}
		else if (type1284_m.field12781_C)
		{
			array = Type1270_I.field12628_e;
		}
		else if (type1284_m.field12780_b && num2 >= 4f)
		{
			array = Type1270_I.field12629_F;
		}
		type1284_m.field12779_A = Method12217_A(P_0, array);
		if (!flag2)
		{
			Method11666_A(field12477_A);
		}
		Method12241_aV();
		Type814_X.Method6298_a(field12477_A);
		Type814_X.Method6299_A(field12477_A, type1284_m);
		State.Tickets.RemoveAll(delegate(Type863_A type863_A)
		{
			TicketState state2 = type863_A.State;
			bool flag5 = (uint)(state2 - 5) <= 1u;
			return flag5 && type863_A != field12477_A && State.Tickets.Count > 40;
		});
		P_0.CarryingDevice = true;
		Method12214_A(P_0, flag2, !flag2 && num2 >= 4f);
		return type1284_m;
	}

	public List<Type1088_b> Method12234_P(Type863_A P_0)
	{
		if (!Type1106_j.Method10747_A(P_0))
		{
			return Method12235_p(P_0);
		}
		return new List<Type1088_b>();
	}

	public List<Type1088_b> Method12235_p(Type863_A P_0)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Type1087_B[] steps = P_0.Steps;
		for (int i = P_0.StepIndex; i < steps.Length; i++)
		{
			if (!string.IsNullOrEmpty(steps[i].Part))
			{
				dictionary[steps[i].Part] = dictionary.GetValueOrDefault(steps[i].Part) + 1;
			}
		}
		List<Type1088_b> list = new List<Type1088_b>();
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			int num = item.Value - State.Method6802_A(item.Key);
			if (num > 0)
			{
				list.Add(new Type1088_b(item.Key, num));
			}
		}
		return list;
	}

	public bool Method12236_a(Type863_A P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == null || P_0.State != TicketState.Queued)
		{
			P_1 = Type870_c.Method6855_b("Tiket tidak tersedia.");
			return false;
		}
		if (P_0.ByAssistant)
		{
			P_1 = Type870_c.Method6859_A("Sedang dikerjakan {0}.", P_0.WorkerName);
			return false;
		}
		if (NightActive)
		{
			P_1 = Type870_c.Method6855_b("Toko sudah tutup. Malam ini hanya untuk proyek di lantai atas; servisan dilanjutkan besok.");
			return false;
		}
		Type1093_E type1093_E = Method12178_n(P_0);
		if (type1093_E != null)
		{
			P_1 = Type870_c.Method6859_A("Butuh {0}: toko belum punya. Beli di menu Upgrade, tab Alat.", Method12180_A(type1093_E));
			return false;
		}
		if (P_0.IsPc && !Method12062_A(P_0, out P_1))
		{
			return false;
		}
		if (OutageNow && !Type1106_j.Method10747_A(P_0) && Method11753_d(P_0))
		{
			P_1 = Type870_c.Method6859_A("Listrik padam sampai {0}: solder dan heat gun tidak bisa dipakai.", Type1077_y.Method10143_A(State.Conflict.OutageUntil));
			return false;
		}
		return true;
	}

	public bool Method12237_Q(Type863_A P_0)
	{
		if (!Method12236_a(P_0, out var _))
		{
			return false;
		}
		P_0.State = TicketState.InRepair;
		PlayerTicket = P_0;
		Type814_X.Method6298_a(P_0);
		return true;
	}

	public void Method12238_B(Type863_A P_0, int P_1, float P_2)
	{
		while (P_0.StepScores.Count <= P_1)
		{
			P_0.StepScores.Add(0f);
		}
		P_0.StepScores[P_1] = Mathf.Clamp(P_2, 0f, 1f);
		P_0.StepIndex = Math.Max(P_0.StepIndex, P_1 + 1);
		P_0.Diagnosed = true;
		Method11684_A(P_0, P_1);
		Type814_X.Method6298_a(P_0);
	}

	public void Method12239_q(Type863_A P_0)
	{
		if (P_0 != null && P_0.State == TicketState.InRepair)
		{
			P_0.State = TicketState.Queued;
			if (PlayerTicket == P_0)
			{
				PlayerTicket = null;
			}
			Type814_X.Method6298_a(P_0);
		}
	}

	public Type1285_N Method12240_R(Type863_A P_0)
	{
		if (P_0.Free != null && !P_0.ByAssistant)
		{
			Type1106_j.Method10758_e(P_0);
		}
		Type1087_B[] steps = P_0.Steps;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < steps.Length; i++)
		{
			float num3 = ((i < P_0.StepScores.Count) ? P_0.StepScores[i] : 0f);
			num += num3 * steps[i].Weight;
			num2 += steps[i].Weight;
		}
		P_0.Quality = ((num2 <= 0f) ? 0f : (num / num2));
		bool flag = P_0.Quality < 0.3f;
		Method12299_T(P_0);
		P_0.State = (flag ? TicketState.Failed : TicketState.Repaired);
		P_0.ByAssistant = false;
		P_0.FinishedDay = State.Day;
		P_0.FinishedMinute = State.Minute;
		if (PlayerTicket == P_0)
		{
			PlayerTicket = null;
		}
		if (P_0.Quality >= 0.92f)
		{
			State.Today.Perfects++;
		}
		if (P_0.IsPc)
		{
			Method12072_j(P_0);
		}
		Method12241_aV();
		Type814_X.Method6298_a(P_0);
		Type1316_w pc = P_0.Pc;
		if (pc == null || !pc.Own)
		{
			Type814_X.Method6302_A(flag ? Type870_c.Method6859_A("Servis {0} GAGAL. Pelanggan bakal kecewa...", Type1077_y.Method10145_A(P_0.No)) : Type870_c.Method6859_A("Servis {0} selesai — {1}", Type1077_y.Method10145_A(P_0.No), Type870_c.Method6855_b(Type1207_C.Method11547_a(P_0.Quality))), (!flag) ? ToastKind.Good : ToastKind.Bad);
		}
		return new Type1285_N
		{
			field12793_A = P_0,
			field12794_A = P_0.Quality,
			field12795_A = Type1207_C.Method11547_a(P_0.Quality),
			field12796_A = flag
		};
	}

	private void Method12241_aV()
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (Type863_A ticket in State.Tickets)
		{
			TicketState state = ticket.State;
			if ((uint)(state - 1) <= 1u)
			{
				if (ticket.SlotIndex >= 100 || !Method12058_G(ticket) || !Method12352_A(field12327_B, ticket.SlotIndex) || !hashSet.Add(ticket.SlotIndex))
				{
					ticket.SlotIndex = -1;
				}
				continue;
			}
			state = ticket.State;
			if ((uint)(state - 3) <= 1u)
			{
				if (ticket.SlotIndex < 100 || !Method12352_A(field12328_b, ticket.SlotIndex - 100) || !hashSet2.Add(ticket.SlotIndex))
				{
					ticket.SlotIndex = -1;
				}
			}
			else
			{
				ticket.SlotIndex = -1;
			}
		}
		foreach (Type863_A ticket2 in State.Tickets)
		{
			if (ticket2.SlotIndex >= 0)
			{
				continue;
			}
			TicketState state = ticket2.State;
			if ((uint)(state - 1) <= 1u)
			{
				if (!Method12058_G(ticket2))
				{
					continue;
				}
				for (int i = 0; i < field12327_B.Length; i++)
				{
					if (Method12352_A(field12327_B, i) && hashSet.Add(i))
					{
						ticket2.SlotIndex = i;
						break;
					}
				}
				continue;
			}
			state = ticket2.State;
			if ((uint)(state - 3) > 1u)
			{
				continue;
			}
			for (int j = 0; j < field12328_b.Length; j++)
			{
				if (Method12352_A(field12328_b, j) && hashSet2.Add(100 + j))
				{
					ticket2.SlotIndex = 100 + j;
					break;
				}
			}
		}
	}

	public static int Method12242_r(Type863_A P_0)
	{
		if (P_0.SlotIndex < 100)
		{
			return -1;
		}
		return P_0.SlotIndex - 100;
	}

	public static int Method12243_S(Type863_A P_0)
	{
		int slotIndex = P_0.SlotIndex;
		if (slotIndex < 0 || slotIndex >= 100)
		{
			return -1;
		}
		return P_0.SlotIndex;
	}

	public bool Method12244_A(string P_0, int P_1 = 1, Type863_A P_2 = null)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return true;
		}
		int num = State.Method6802_A(P_0);
		if (num < P_1)
		{
			return false;
		}
		int num2 = Math.Min(Method11683_f(P_0), P_1);
		if (num2 > 0)
		{
			State.Conflict.KwStock[P_0] = Method11683_f(P_0) - num2;
			Type863_A type863_A = P_2 ?? PlayerTicket;
			if (type863_A != null)
			{
				type863_A.KwParts += num2;
			}
		}
		Method12257_aY();
		State.Inventory[P_0] = num - P_1;
		Method12254_aw();
		Type814_X.Method6284_A(P_0);
		Method12127_A(P_0, num, num - P_1);
		return true;
	}

	public long Method12245_A(string P_0, bool P_1, bool P_2 = false)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null)
		{
			return 0L;
		}
		float num = ConflictPartMul * Diff.PartMul;
		long num2 = ((num == 1f) ? type1091_D.Price : Math.Max(500L, Method12192_a((long)((float)type1091_D.Price * num), 500L)));
		if (P_1)
		{
			return Method12192_a((long)((float)num2 * 1.25f), 500L) + 5000;
		}
		if (!P_2)
		{
			return num2;
		}
		return Math.Max(500L, Method12192_a((long)((float)num2 * 0.5f), 500L));
	}

	public bool Method12246_A(string P_0, int P_1 = 1, bool P_2 = false, bool P_3 = false)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null || P_1 <= 0)
		{
			return false;
		}
		P_3 &= KwAvailable && !P_2;
		long num = Method12245_A(P_0, P_2, P_3) * P_1;
		if (State.Money < num)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Uang tidak cukup!"), ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		if (P_3)
		{
			State.Conflict.KwStock[P_0] = Method11683_f(P_0) + type1091_D.PackQty * P_1;
		}
		Method12257_aY();
		State.Inventory[P_0] = State.Method6802_A(P_0) + type1091_D.PackQty * P_1;
		Method12254_aw();
		State.Today.PartsCost += num;
		Method12189_b(-num, Type870_c.Method6859_A("Beli {0}", Type870_c.Method6855_b(type1091_D.Name)));
		Type814_X.Method6284_A(P_0);
		Type841_x.Audio?.Method561_A("purchase");
		return true;
	}

	public bool Method12247_A(Type1095_e P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == null)
		{
			P_1 = "?";
			return false;
		}
		if (Method12350_aK(P_0.Id))
		{
			P_1 = Type870_c.Method6855_b("Sudah dimiliki");
			return false;
		}
		if (State.Level < P_0.UnlockLevel)
		{
			P_1 = Type870_c.Method6859_A("Butuh Level {0}", P_0.UnlockLevel);
			return false;
		}
		if (Method12351_C(P_0))
		{
			P_1 = (LandBought ? Type870_c.Method6855_b("Ruang bengkel siap besok") : Type870_c.Method6855_b("Butuh ruko sebelah"));
			return false;
		}
		if (P_0.Id == "absensi" && !HasStaff)
		{
			P_1 = Type870_c.Method6855_b("Rekrut karyawan dulu");
			return false;
		}
		string text = Method11929_a(P_0);
		if (text != null)
		{
			P_1 = text;
			return false;
		}
		if (State.Money < Method12362_c(P_0))
		{
			P_1 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method12248_aG(string P_0)
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c(P_0);
		if (!Method12247_A(type1095_e, out var text))
		{
			Type814_X.Method6302_A(text ?? Type870_c.Method6855_b("Tidak bisa dibeli"), ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		long num = Method12362_c(type1095_e);
		Method12257_aY();
		State.Upgrades.Add(type1095_e.Id);
		Method12256_ax();
		Type1198_z type1198_z = Type1202_b.Method11532_a(type1095_e.Id);
		if (type1198_z != null)
		{
			Type867_b state = State;
			(state.Staff ?? (state.Staff = new Dictionary<string, Type1201_B>()))[type1198_z.Id] = Method12317_a(type1198_z);
		}
		if (type1095_e.Id == "staff_asisten" && ConflictOn)
		{
			State.Conflict.AsistenHiredDay = State.Day;
		}
		Method11659_F(type1095_e.Id);
		if (type1095_e.Id == "staff_kasir")
		{
			State.Method6805_A("kasir_rules_card");
		}
		State.Today.UpgradeCost += num;
		Method12189_b(-num, Type870_c.Method6855_b(type1095_e.Name));
		Method12241_aV();
		if (type1095_e.Id == "komputer")
		{
			Method12126_ap();
		}
		if (type1095_e.Id == "transaksi")
		{
			Method12426_BI();
		}
		if (type1095_e.Id == "lantai2")
		{
			Method11930_z();
		}
		else
		{
			Method11931_B(type1095_e);
		}
		Type814_X.Method6285_a(type1095_e.Id);
		string text2 = Type870_c.Method6855_b(type1095_e.Name);
		string text3 = ((type1095_e.Category == UpgradeCategory.Staf) ? string.Format(Type870_c.Method6861_a("staf", "{0} terpasang!"), (Type870_c.English && text2.Contains(": ")) ? text2.Substring(text2.IndexOf(": ") + 2) : text2) : Type870_c.Method6859_A("{0} terpasang!", text2));
		Type814_X.Method6302_A((type1095_e.Id == "lahan" && InKios) ? Type870_c.Method6855_b("Ruko sebelah disewa! Ruang bengkel siap besok pagi.") : ((type1095_e.Id == "lantai2") ? Type870_c.Method6859_A("Renovasi dibayar! Tukang mulai bekerja; lantai atas jadi {0} hari lagi.", LoftDaysLeft) : ((type1095_e.Id == "k_klub") ? Type870_c.Method6859_A("Kamu sekarang anggota {0}. Kolektor mulai mampir.", "Klub Antika") : text3)), ToastKind.Good);
		Type841_x.Audio?.Method561_A("purchase");
		return true;
	}

	public Type1092_d Method12249_ag(string P_0)
	{
		Type1093_E field12483_A = Type1082_a.Method10207_C(P_0);
		if (field12483_A != null && field12483_A.Buy && !State.Rintisan && !Type1082_a.field11244_A.Any((Type1090_c type1090_c) => type1090_c.EveryShop && Type1082_a.Method10202_A(type1090_c) == field12483_A))
		{
			return null;
		}
		int num = (Method12177_ad(P_0) ? Method12176_aD(P_0) : 0);
		if (field12483_A == null || num >= field12483_A.Levels.Length)
		{
			return null;
		}
		return field12483_A.Levels[num];
	}

	public bool Method12250_aH(string P_0)
	{
		Type1092_d type1092_d = Method12249_ag(P_0);
		if (type1092_d == null)
		{
			return false;
		}
		long num = Method12363_A(type1092_d);
		if (State.Money < num)
		{
			Type814_X.Method6302_A(Type870_c.Method6855_b("Uang tidak cukup!"), ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		bool flag = !Method12177_ad(P_0);
		Method12257_aY();
		State.ToolLevels[P_0] = (flag ? 1 : (Method12176_aD(P_0) + 1));
		Method12255_aX();
		State.Today.UpgradeCost += num;
		Method12189_b(-num, Type870_c.Method6855_b(type1092_d.Name));
		Type814_X.Method6286_A(P_0, State.ToolLevels[P_0]);
		Type814_X.Method6302_A(Type870_c.Method6859_A("Alat baru: {0}", Type870_c.Method6855_b(type1092_d.Name)), ToastKind.Good);
		Type841_x.Audio?.Method561_A("purchase");
		if (flag)
		{
			int num2 = 0;
			foreach (Type863_A ticket in State.Tickets)
			{
				if (ticket.State == TicketState.Queued && Type1082_a.Method10202_A(ticket.Fault, ticket.StepIndex)?.Id == P_0)
				{
					num2++;
					Type814_X.Method6298_a(ticket);
				}
			}
			if (num2 > 0)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} servisan yang menunggu alat ini sekarang bisa dikerjakan.", num2));
			}
		}
		return true;
	}

	private void Method12252_av()
	{
		Type867_b state = State;
		if (state.Inventory == null)
		{
			Dictionary<string, int> dictionary = (state.Inventory = new Dictionary<string, int>());
		}
		state = State;
		if (state.ToolLevels == null)
		{
			Dictionary<string, int> dictionary = (state.ToolLevels = new Dictionary<string, int>());
		}
		state = State;
		if (state.Upgrades == null)
		{
			List<string> list = (state.Upgrades = new List<string>());
		}
		Method12253_aW();
	}

	private void Method12253_aW()
	{
		field12309_A.Method7760_A(State.Money);
		field12310_a.Method7760_A(State.Xp);
		field12311_B.Method7760_A(State.Level);
		field12312_b.Method7760_A(BitConverter.SingleToInt32Bits(State.Reputation));
		field12313_C.Method7760_A(State.Day);
		Method12254_aw();
		Method12255_aX();
		Method12256_ax();
	}

	private void Method12254_aw()
	{
		field12314_c.Method7760_A(Method12260_A(State.Inventory));
		Method12262_A(State.Inventory, field12317_A);
	}

	private void Method12255_aX()
	{
		field12315_D.Method7760_A(Method12260_A(State.ToolLevels));
		Method12262_A(State.ToolLevels, field12318_a);
	}

	private void Method12256_ax()
	{
		field12316_d.Method7760_A(Method12261_A(State.Upgrades));
		field12319_A.Clear();
		field12319_A.AddRange(State.Upgrades);
	}

	private void Method12257_aY()
	{
		int num = 0;
		int num2 = 0;
		long money = Method12258_A(ref field12309_A, State.Money, ref num);
		long num3 = Method12258_A(ref field12310_a, State.Xp, ref num2);
		long num4 = Method12258_A(ref field12311_B, State.Level, ref num2);
		long num5 = Method12258_A(ref field12312_b, BitConverter.SingleToInt32Bits(State.Reputation), ref num2);
		long num6 = Method12258_A(ref field12313_C, State.Day, ref num2);
		bool flag = Method12259_a(ref field12314_c, Method12260_A(State.Inventory), ref num2);
		bool flag2 = Method12259_a(ref field12315_D, Method12260_A(State.ToolLevels), ref num2);
		bool flag3 = Method12259_a(ref field12316_d, Method12261_A(State.Upgrades), ref num2);
		if ((num | num2) == 0)
		{
			return;
		}
		if (!GuardLenient)
		{
			State.Money = money;
			State.Xp = (int)num3;
			State.Level = (int)num4;
			State.Reputation = BitConverter.Int32BitsToSingle((int)num5);
			State.Day = (int)num6;
			if (flag)
			{
				Method12263_a(State.Inventory, field12317_A);
			}
			if (flag2)
			{
				Method12263_a(State.ToolLevels, field12318_a);
			}
			if (flag3)
			{
				State.Upgrades.Clear();
				State.Upgrades.AddRange(field12319_A);
			}
			if (((num | num2) & 2) != 0)
			{
				Ledger.Method7821_A(Type989_s.Mark.Memory);
			}
			if ((num2 & 1) != 0)
			{
				Ledger.Method7821_A(Type989_s.Mark.State);
			}
		}
		if (num != 0)
		{
			Ledger.Method7821_A(Type989_s.Mark.Money);
		}
		Method12253_aW();
	}

	private static long Method12258_A(ref Type986_r P_0, long P_1, ref int P_2)
	{
		if (!P_0.Method7761_A(out var num))
		{
			P_2 |= 2;
			return P_1;
		}
		if (num == P_1)
		{
			return P_1;
		}
		P_2 |= 1;
		if (!GuardLenient)
		{
			return num;
		}
		return P_1;
	}

	private static bool Method12259_a(ref Type986_r P_0, long P_1, ref int P_2)
	{
		if (!P_0.Method7761_A(out var num))
		{
			P_2 |= 2;
			return false;
		}
		if (num == P_1)
		{
			return false;
		}
		P_2 |= 1;
		return true;
	}

	private static long Method12260_A(Dictionary<string, int> P_0)
	{
		long num = P_0.Count;
		foreach (KeyValuePair<string, int> item in P_0)
		{
			num += (item.Key.GetHashCode() | 1) * ((long)item.Value + 7919L);
		}
		return num;
	}

	private static long Method12261_A(List<string> P_0)
	{
		long num = (long)P_0.Count * 104729L;
		foreach (string item in P_0)
		{
			num += (item?.GetHashCode() ?? 0) | 1;
		}
		return num;
	}

	private static void Method12262_A(Dictionary<string, int> P_0, Dictionary<string, int> P_1)
	{
		P_1.Clear();
		foreach (KeyValuePair<string, int> item in P_0)
		{
			P_1[item.Key] = item.Value;
		}
	}

	private static void Method12263_a(Dictionary<string, int> P_0, Dictionary<string, int> P_1)
	{
		P_0.Clear();
		foreach (KeyValuePair<string, int> item in P_1)
		{
			P_0[item.Key] = item.Value;
		}
	}

	public bool Method12268_A(Type1198_z P_0)
	{
		if (Method12338_G(P_0) && !NightActive)
		{
			if (Ot.Active)
			{
				return Ot.Stay.Contains(P_0.Id);
			}
			return true;
		}
		return false;
	}

	private bool Method12271_s(Type863_A P_0)
	{
		TicketState state = P_0.State;
		bool flag = (uint)(state - 1) <= 1u;
		if (flag && Method12178_n(P_0) == null)
		{
			string text;
			if (P_0.IsPc)
			{
				return Method12062_A(P_0, out text);
			}
			return true;
		}
		return false;
	}

	private long Method12275_ah(string P_0)
	{
		if (!(P_0 == "kasir"))
		{
			return Method12326_D(Type1202_b.Method11531_A(P_0));
		}
		return Type1082_a.Method10208_c("staff_kasir")?.DailyCost ?? 0;
	}

	public long Method12276_aI(string P_0)
	{
		return Math.Max(1000L, Method12192_a((long)((float)Method12275_ah(P_0) / 9f * Diff.OtRate), 1000L));
	}

	public int Method12277_ai(string P_0)
	{
		if (Ot.LastDay.GetValueOrDefault(P_0) != State.Day - 1)
		{
			return 0;
		}
		return Ot.Streak.GetValueOrDefault(P_0);
	}

	public bool Method12278_aJ(string P_0)
	{
		return Method12277_ai(P_0) >= Diff.OtRefuseAfter;
	}

	public List<Type1330_c> Method12279_ay()
	{
		List<Type1330_c> list = new List<Type1330_c>();
		if (KasirOnCourse)
		{
			list.Add(new Type1330_c("kasir", "Pak Budi", Type870_c.Method6860_d("KASIR"), Method12276_aI("kasir"), false, Type870_c.Method6855_b("Sedang kursus hari ini.")));
		}
		else if (HasKasir && Method11636_d("kasir"))
		{
			list.Add(new Type1330_c("kasir", "Pak Budi", Type870_c.Method6860_d("KASIR"), Method12276_aI("kasir"), false, Method12530_aO("kasir")));
		}
		else if (HasKasir)
		{
			list.Add(Method12278_aJ("kasir") ? new Type1330_c("kasir", "Pak Budi", Type870_c.Method6860_d("KASIR"), Method12276_aI("kasir"), false, Method12529_an("kasir")) : new Type1330_c("kasir", "Pak Budi", Type870_c.Method6860_d("KASIR"), Method12276_aI("kasir"), true, Type870_c.Method6855_b("Melayani yang masih menunggu dan yang mengambil servisan.")));
		}
		foreach (Type1198_z hiredTech in HiredTechs)
		{
			long num = Method12276_aI(hiredTech.Id);
			if (Method12337_f(hiredTech))
			{
				list.Add(new Type1330_c(hiredTech.Id, hiredTech.Name, hiredTech.Role, num, false, Type870_c.Method6855_b("Sedang kursus hari ini.")));
				continue;
			}
			if (Method11636_d(hiredTech.Id))
			{
				list.Add(new Type1330_c(hiredTech.Id, hiredTech.Name, hiredTech.Role, num, false, Method12530_aO(hiredTech.Id)));
				continue;
			}
			if (Method12278_aJ(hiredTech.Id))
			{
				list.Add(new Type1330_c(hiredTech.Id, hiredTech.Name, hiredTech.Role, num, false, Method12529_an(hiredTech.Id)));
				continue;
			}
			Type863_A type863_A = Method12382_i(hiredTech);
			list.Add(new Type1330_c(hiredTech.Id, hiredTech.Name, hiredTech.Role, num, true, (type863_A != null) ? Type870_c.Method6859_A("Sedang mengerjakan {0} ({1}). Kalau pulang, diulang dari awal besok.", Type1077_y.Method10145_A(type863_A.No), Type1077_y.Method10146_B(type863_A.AssistProgress)) : Type870_c.Method6855_b("Mengambil servisan yang ia sanggup.")));
		}
		return list;
	}

	public bool Method12283_A(IEnumerable<string> P_0, bool P_1 = false)
	{
		if (!DayActive || Ot.Active || NightActive || State.Minute >= 1260f)
		{
			return false;
		}
		HashSet<string> hashSet = (from type1330_c in Method12279_ay()
			where type1330_c.Can
			select type1330_c.Id).ToHashSet();
		List<string> list = (P_0 ?? Array.Empty<string>()).Where(hashSet.Contains).Distinct().ToList();
		if (P_1)
		{
			list.Remove("kasir");
			if (list.Count == 0)
			{
				return false;
			}
		}
		Ot.Active = true;
		Ot.Start = Mathf.Max(State.Minute, 1020f);
		Ot.Stay = list;
		Ot.BossHome = P_1;
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.ByAssistant && ticket.State == TicketState.InRepair && !list.Contains(ticket.WorkerId))
			{
				ticket.State = TicketState.Queued;
				ticket.ByAssistant = false;
				ticket.Worker = null;
				ticket.AssistProgress = 0f;
				Type814_X.Method6298_a(ticket);
			}
		}
		field12298_D = true;
		if (ShopOpen)
		{
			ShopOpen = false;
			Type814_X.Method6291_A(false);
		}
		Type814_X.Method6334_e();
		if (P_1)
		{
			Method12284_aZ();
		}
		else
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("Lembur sampai {0}. Tekan Tutup Toko kalau sudah cukup.", Type1077_y.Method10143_A(1260f)), ToastKind.Info, "shop_sign");
		}
		return true;
	}

	private void Method12284_aZ()
	{
		Method12285_az();
		if (OutageNow)
		{
			State.Minute = Mathf.Min(1260f, State.Conflict.OutageUntil);
		}
		int num = 0;
		while (State.Minute < 1260f && num++ < 600)
		{
			if (!Method12531_BY())
			{
				Method12398_c(0f);
				if (!Method12531_BY())
				{
					break;
				}
			}
			State.Minute += 1f;
			Method12398_c(1f);
		}
	}

	private void Method12285_az()
	{
		foreach (Type1279_k item in field12290_A.ToList())
		{
			if (item.Ticket != null && item.Ticket.IsActive && item.Purpose == VisitPurpose.DropOff && item.Ticket.WaitInShop)
			{
				Method12203_a(item.Ticket, State.Day + 1, Rng.Method10157_A(540f, 660f));
			}
			Method12205_k(item);
		}
		field12291_a.Clear();
	}

	private long Method12286_c(Type866_B P_0)
	{
		if (!Ot.Active)
		{
			return 0L;
		}
		long overtimePay = OvertimePay;
		int overtimeHours = OvertimeHours;
		foreach (string item in Ot.Stay)
		{
			Method12533_ao(item);
		}
		if (!Ot.BossHome)
		{
			Method12533_ao("boss");
			Ot.BossHours = overtimeHours;
		}
		P_0.Overtime = overtimePay;
		P_0.OvertimeHours = overtimeHours;
		Ot.Active = false;
		Ot.Stay = new List<string>();
		Ot.BossHome = false;
		return overtimePay;
	}

	private void Method12287_BA()
	{
		Ot.Active = false;
		Ot.Stay.Clear();
		Ot.BossHome = false;
		if (TiredPct > 0f)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("Kamu lembur semalam. {0}.", TiredText));
		}
	}

	private void Method12295_Ba()
	{
		Type867_b state = State;
		if (state.Rank == null)
		{
			Type989_s type989_s = (state.Rank = Type989_s.Method7822_B(State));
		}
		if (string.IsNullOrEmpty(State.Rank.Shop))
		{
			State.Rank.Shop = Type989_s.Method7793_A();
		}
		Method12252_av();
	}

	private void Method12296_BB()
	{
		Method12257_aY();
	}

	private void Method12297_C(long P_0, string P_1)
	{
		Method12296_BB();
		Method12135_aQ();
		State.Money += P_0;
		field12309_A.Method7760_A(State.Money);
		if (P_1 != null)
		{
			Method12136_B(P_0, P_1);
		}
	}

	private void Method12298_A(Type863_A P_0, float P_1, bool P_2, bool P_3)
	{
		Type989_s ledger = Ledger;
		ledger.Jobs++;
		ledger.Career += Type989_s.Method7791_A(State, P_0, P_1, P_2, P_3);
		ledger.Method7823_A(P_0, P_1, P_2, P_3);
	}

	private void Method12299_T(Type863_A P_0)
	{
		if (!P_0.ByAssistant)
		{
			Type989_s ledger = Ledger;
			ledger.Hand++;
			bool flag = P_0.Quality >= 0.92f && !P_0.Aided;
			if (flag)
			{
				ledger.Perfects++;
			}
			ledger.Method7824_A(flag);
		}
	}

	private void Method12300_D(Type866_B P_0)
	{
		Method12296_BB();
		Type989_s ledger = Ledger;
		long bestWeek = ledger.BestWeek;
		long num = ledger.Method7826_A(P_0.Net);
		ledger.Method7825_A(P_0.Day, P_0.Net, State.PlaySeconds);
		if (num > 0 && bestWeek > 0 && !ledger.Marked)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("Rekor baru! Untung {0} hari terakhir: {1}", 7, Type1077_y.Method10139_A(num)), ToastKind.Good);
		}
	}

	public Type1331_D Method12303_Bb()
	{
		Type1331_D type1331_D = new Type1331_D
		{
			DayClosed = !DayActive,
			ShopOpen = ShopOpen,
			Preparing = (DayActive && Preparing)
		};
		if (!DayActive)
		{
			return type1331_D;
		}
		type1331_D.DataBuyers = Method12455_Bj();
		foreach (Type1279_k item in field12290_A)
		{
			bool flag = item.Purpose != VisitPurpose.DropOff;
			if (!flag)
			{
				VisitPhase phase = item.Phase;
				bool flag2 = (uint)(phase - 6) <= 1u;
				flag = flag2;
			}
			if (!flag)
			{
				Type863_A ticket = item.Ticket;
				if (ticket != null && ticket.IsWarranty && ticket.State == TicketState.Offered)
				{
					type1331_D.Claims.Add(new Type1268_H
					{
						OriginNo = ticket.OriginNo,
						DeviceId = ticket.DeviceId,
						FaultId = ticket.FaultId,
						Customer = ticket.Customer,
						OriginPrice = ticket.OriginPrice,
						OriginQuality = ticket.OriginQuality,
						Fake = ticket.FakeClaim
					});
				}
			}
		}
		return type1331_D;
	}

	public void Method12304_A(Type1331_D P_0)
	{
		if (P_0 == null)
		{
			P_0 = new Type1331_D();
		}
		float max = ((State.Loft != null && State.Loft.NightDay == State.Day && !Ot.Active) ? 1320f : DayEndMinute);
		State.Minute = Mathf.Clamp(State.Minute, 480f, max);
		if (State.Today == null || State.Today.Day != State.Day)
		{
			State.Today = new Type866_B
			{
				Day = State.Day,
				RepStart = State.Reputation
			};
		}
		Rng = new Random(State.Seed * 7919 + State.Day * 104729 + 17 + (int)State.Minute * 613);
		field12290_A.Clear();
		field12291_a.Clear();
		Array.Fill(field12292_A, value: false);
		field12295_a = 0;
		field12298_D = State.Minute >= 1020f;
		field12294_b = 0f;
		DayActive = true;
		IsGameOver = false;
		Preparing = P_0.Preparing && MorningPrepEnabled && !field12298_D;
		ShopOpen = P_0.ShopOpen && !field12298_D && !Preparing;
		InBench = false;
		ProjectOpen = false;
		foreach (Type863_A item in State.Tickets.Where((Type863_A type863_A) => type863_A.State == TicketState.InRepair && !Method12383_t(type863_A)))
		{
			item.State = TicketState.Queued;
			item.ByAssistant = false;
		}
		Method12388_BG();
		Method12343_Be();
		Method12241_aV();
		field12293_B = Rng.Method10157_A(3f, 9f);
		if (State.Day == 1 && State.Today.Accepted == 0 && State.Today.Lost == 0)
		{
			State.Method6805_A("first_customer", false);
		}
		Method12305_BC();
		if (ConflictOn && State.Conflict != null)
		{
			foreach (Type1268_H item2 in P_0.Claims ?? new List<Type1268_H>())
			{
				item2.Day = State.Day;
				item2.Minute = State.Minute + Rng.Method10157_A(5f, 25f);
				State.Conflict.Claims.Add(item2);
			}
		}
		Method11707_e();
		Method12456_a(P_0);
		Type814_X.Method6291_A(ShopOpen);
		Type814_X.Method6287_a(State.Day);
	}

	private void Method12305_BC()
	{
		Method12080_aj();
		foreach (Type863_A field12484_A in State.Tickets)
		{
			if (!field12484_A.IsActive || State.Pickups.Any((Type865_a P_0) => P_0.TicketNo == field12484_A.No))
			{
				continue;
			}
			Type1316_w pc = field12484_A.Pc;
			if (pc == null || !pc.Own || field12484_A.Customer?.ArchetypeId != null)
			{
				TicketState state = field12484_A.State;
				bool flag = (uint)(state - 3) <= 1u;
				float num = (flag ? (State.Minute + Rng.Method10157_A(8f, 20f)) : Mathf.Max((field12484_A.DueDay == State.Day) ? field12484_A.DueMinute : 0f, State.Minute + 45f));
				num = Mathf.Ceil(num / 15f) * 15f;
				if (num < 1000f)
				{
					Method12203_a(field12484_A, State.Day, num);
				}
				else
				{
					Method12203_a(field12484_A, State.Day + 1, Mathf.Round(Rng.Method10157_A(540f, 660f) / 15f) * 15f);
				}
				field12484_A.WaitInShop = false;
			}
		}
	}

	public long Method12309_d(Type866_B P_0)
	{
		if (P_0 == null)
		{
			return 0L;
		}
		return Math.Clamp(Method12192_a((long)((double)(Math.Max(0L, P_0.Income - P_0.PcDeposits) + Math.Max(0L, P_0.Tips)) * (double)SponsorShare), 1000L), SponsorFloor, SponsorCap);
	}

	public long Method12313_Bc()
	{
		if (!SponsorOpen)
		{
			return 0L;
		}
		Type866_B today = State.Today;
		long num = Method12309_d(today);
		if (num <= 0)
		{
			return 0L;
		}
		field12324_C = State.Day;
		today.Sponsor = num;
		if (State.History.Count > 0)
		{
			List<Type866_B> history = State.History;
			Type866_B type866_B = history[history.Count - 1];
			if (type866_B != null && type866_B != today && type866_B.Day == today.Day)
			{
				type866_B.Sponsor = num;
			}
		}
		Method12297_C(num, Type870_c.Method6855_b("Uang sponsor"));
		Type814_X.Method6280_A(State.Money, num, Type870_c.Method6855_b("Uang sponsor"));
		return num;
	}

	private void Method12314_BD()
	{
		field12323_b = State.Day;
	}

	private void Method12315_Bd()
	{
		if (!Type1072_X.AutoSponsor || Method12313_Bc() <= 0)
		{
			return;
		}
		State.Today.SponsorAuto = true;
		if (State.History.Count > 0)
		{
			List<Type866_B> history = State.History;
			Type866_B type866_B = history[history.Count - 1];
			if (type866_B != null && type866_B.Day == State.Today.Day)
			{
				type866_B.SponsorAuto = true;
			}
		}
	}

	private void Method12316_BE()
	{
		if (field12325_c != State.Day && !(State.Minute < 870f) && Type767_S.Configured && !Type1072_X.AutoSponsor)
		{
			field12325_c = State.Day;
			Type767_S.Method5890_B();
		}
	}

	private static Type1201_B Method12317_a(Type1198_z P_0)
	{
		return new Type1201_B
		{
			Rank = P_0.StartRank,
			Wage = P_0.Method11492_A(P_0.StartRank),
			Skills = P_0.StartSkills.ToList()
		};
	}

	private static Type1201_B Method12318_B(Type1198_z P_0)
	{
		return new Type1201_B
		{
			Rank = P_0.LegacyRank,
			Wage = P_0.LegacyWage,
			Skills = P_0.LegacySkills.ToList()
		};
	}

	public Type1201_B Method12319_b(Type1198_z P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		Type867_b state = State;
		if (state.Staff == null)
		{
			Dictionary<string, Type1201_B> dictionary = (state.Staff = new Dictionary<string, Type1201_B>());
		}
		if (State.Staff.TryGetValue(P_0.Id, out var value) && value != null)
		{
			Type1201_B type1201_B = value;
			if (type1201_B.Skills == null)
			{
				List<string> list = (type1201_B.Skills = new List<string>());
			}
			return value;
		}
		if (!Method12380_I(P_0))
		{
			return Method12317_a(P_0);
		}
		value = Method12318_B(P_0);
		State.Staff[P_0.Id] = value;
		return value;
	}

	public void Method12320_C(Type1198_z P_0)
	{
		if (Method12380_I(P_0))
		{
			Type867_b state = State;
			(state.Staff ?? (state.Staff = new Dictionary<string, Type1201_B>()))[P_0.Id] = Method12318_B(P_0);
			Type814_X.Method6337_c(P_0.Id);
		}
	}

	public int Method12321_c(Type1198_z P_0)
	{
		return Method12319_b(P_0)?.Rank ?? 1;
	}

	public bool Method12322_A(Type1198_z P_0, string P_1)
	{
		if (P_0 != null && P_1 != null)
		{
			return Method12319_b(P_0).Skills.Contains(P_1);
		}
		return false;
	}

	public int Method12323_a(Type1198_z P_0, string P_1)
	{
		if (!Method12322_A(P_0, P_1))
		{
			return P_0.MaxDifficulty;
		}
		return Type1200_a.Method11506_A(Method12321_c(P_0)).MaxDifficulty;
	}

	public float Method12324_B(Type1198_z P_0, string P_1)
	{
		if (!Method12322_A(P_0, P_1))
		{
			return P_0.Quality;
		}
		return Type1200_a.Method11506_A(Method12321_c(P_0)).Quality;
	}

	public float Method12325_b(Type1198_z P_0, string P_1)
	{
		if (!Method12322_A(P_0, P_1))
		{
			return P_0.TimeMul;
		}
		return Type1200_a.Method11506_A(Method12321_c(P_0)).TimeMul;
	}

	public long Method12326_D(Type1198_z P_0)
	{
		if (P_0 != null)
		{
			return Method12319_b(P_0).Wage + ((P_0.Id == "asisten" && Method12380_I(P_0)) ? AsistenExtraSalary : 0);
		}
		return 0L;
	}

	public int Method12329_d(Type1198_z P_0)
	{
		Type1201_B type1201_B = Method12319_b(P_0);
		if (type1201_B != null && type1201_B.Rank < P_0.MaxRank)
		{
			return Type1200_a.Method11506_A(type1201_B.Rank + 1).Hours;
		}
		return 0;
	}

	public bool Method12330_E(Type1198_z P_0)
	{
		int num = Method12329_d(P_0);
		if (num > 0)
		{
			return Method12319_b(P_0).Hours >= num;
		}
		return false;
	}

	private static long Method12331_A(Type1198_z P_0, Type1201_B P_1)
	{
		if (P_1.Rank < P_0.MaxRank)
		{
			return P_0.Method11492_A(P_1.Rank + 1) - P_0.Method11492_A(P_1.Rank);
		}
		return 0L;
	}

	public long Method12332_e(Type1198_z P_0)
	{
		return Method12326_D(P_0) + Method12331_A(P_0, Method12319_b(P_0));
	}

	public bool Method12333_A(Type1198_z P_0, out string P_1)
	{
		P_1 = null;
		if (!Method12380_I(P_0))
		{
			P_1 = Type870_c.Method6855_b("Belum direkrut");
			return false;
		}
		Type1201_B type1201_B = Method12319_b(P_0);
		if (type1201_B.Rank >= P_0.MaxRank)
		{
			P_1 = Type870_c.Method6855_b("Pangkat tertinggi");
			return false;
		}
		int num = Method12329_d(P_0);
		if (type1201_B.Hours < num)
		{
			P_1 = Type870_c.Method6859_A("Jam terbang {0}/{1}", type1201_B.Hours, num);
			return false;
		}
		if (type1201_B.Skills.Count == 0)
		{
			P_1 = Type870_c.Method6855_b("Butuh satu keahlian dulu");
			return false;
		}
		return true;
	}

	public bool Method12334_A(Type1198_z P_0, bool P_1 = false)
	{
		if (!Method12333_A(P_0, out var text))
		{
			if (!P_1)
			{
				Type814_X.Method6302_A(text ?? Type870_c.Method6855_b("Belum bisa naik pangkat"), ToastKind.Bad);
				Type841_x.Audio?.Method561_A("ui_error");
			}
			return false;
		}
		Type1201_B type1201_B = Method12319_b(P_0);
		type1201_B.Wage += Method12331_A(P_0, type1201_B);
		type1201_B.Rank++;
		type1201_B.Hours = 0;
		type1201_B.ReadyDay = 0;
		type1201_B.AskDay = 0;
		type1201_B.SulkUntil = 0;
		Type814_X.Method6337_c(P_0.Id);
		if (!P_1)
		{
			Type814_X.Method6302_A(Type870_c.Method6859_A("{0} naik pangkat: {1}!", P_0.Name, Type870_c.Method6855_b(Type1200_a.Method11506_A(type1201_B.Rank).Name)), ToastKind.Good);
			Type841_x.Audio?.Method561_A("purchase");
		}
		return true;
	}

	private void Method12335_A(Type1198_z P_0, Type863_A P_1, int P_2)
	{
		if (!Method12380_I(P_0))
		{
			return;
		}
		Type1201_B type1201_B = Method12319_b(P_0);
		type1201_B.Jobs++;
		int num = Method12329_d(P_0);
		if (num > 0 && type1201_B.Hours < num && !(P_1.Quality < 0.55f))
		{
			type1201_B.Hours = Math.Min(num, type1201_B.Hours + ((P_2 <= 0) ? 1 : 2));
			if (type1201_B.Hours >= num)
			{
				type1201_B.ReadyDay = State.Day;
				Type814_X.Method6302_A((type1201_B.Skills.Count == 0) ? Type870_c.Method6859_A("Jam terbang {0} penuh. Kursus dulu, baru naik pangkat.", P_0.Name) : Type870_c.Method6859_A("{0} siap naik pangkat! Buka Upgrade, tab Staf.", P_0.Name), ToastKind.Level);
			}
			Type814_X.Method6337_c(P_0.Id);
		}
	}

	public bool Method12336_F(Type1198_z P_0)
	{
		if (Method12380_I(P_0))
		{
			return Method12319_b(P_0).Course != null;
		}
		return false;
	}

	public bool Method12337_f(Type1198_z P_0)
	{
		if (Method12380_I(P_0))
		{
			Type1201_B type1201_B = Method12319_b(P_0);
			if (type1201_B != null && type1201_B.Course != null)
			{
				return State.Day >= type1201_B.CourseDay;
			}
		}
		return false;
	}

	public bool Method12338_G(Type1198_z P_0)
	{
		if (Method12380_I(P_0) && !Method12337_f(P_0))
		{
			return !Method11636_d(P_0.Id);
		}
		return false;
	}

	public IEnumerable<string> Method12339_g(Type1198_z P_0)
	{
		Type1201_B field12408_A = Method12319_b(P_0);
		return P_0.Learnable.Where((string item) => !field12408_A.Skills.Contains(item));
	}

	public long Method12340_aj(string P_0)
	{
		return Method12361_A(Type1200_a.Method11507_A(P_0), Diff.PriceMul, 5000L);
	}

	public bool Method12341_A(Type1198_z P_0, string P_1, out string P_2)
	{
		P_2 = null;
		if (!Method12380_I(P_0))
		{
			P_2 = Type870_c.Method6855_b("Belum direkrut");
			return false;
		}
		Type1201_B type1201_B = Method12319_b(P_0);
		Type1089_C type1089_C = Type1082_a.Method10204_a(P_1);
		if (type1201_B.Skills.Contains(P_1))
		{
			P_2 = Type870_c.Method6855_b("Sudah dikuasai");
			return false;
		}
		if (type1089_C == null || !P_0.Method11493_A(P_1))
		{
			P_2 = Type870_c.Method6855_b("Bukan bidangnya");
			return false;
		}
		if (type1201_B.Course != null)
		{
			P_2 = Type870_c.Method6859_A("Sudah terdaftar kursus {0}", Type1202_b.Method11534_B(type1201_B.Course));
			return false;
		}
		if (type1201_B.Skills.Count >= P_0.MaxSkills)
		{
			P_2 = Type870_c.Method6859_A("Keahliannya sudah penuh ({0}/{1})", type1201_B.Skills.Count, P_0.MaxSkills);
			return false;
		}
		if (State.Level < type1089_C.UnlockLevel)
		{
			P_2 = Type870_c.Method6859_A("Butuh Level {0}", type1089_C.UnlockLevel);
			return false;
		}
		Type1213_E leaveTomorrow = LeaveTomorrow;
		if (leaveTomorrow != null)
		{
			P_2 = Type870_c.Method6859_A("Besok {0} cuti", Method11627_A(leaveTomorrow.Id));
			return false;
		}
		if (PendingLeave != null)
		{
			P_2 = Type870_c.Method6855_b("Jawab pengajuan cuti dulu");
			return false;
		}
		Type1292_O kasir = State.Kasir;
		if (kasir != null && kasir.Course != null && kasir.CourseDay == State.Day + 1 && HasKasir)
		{
			P_2 = Type870_c.Method6859_A("Besok {0} kursus", "Pak Budi");
			return false;
		}
		if (State.Money < Method12340_aj(P_1))
		{
			P_2 = Type870_c.Method6855_b("Uang tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method12342_C(Type1198_z P_0, string P_1)
	{
		if (!Method12341_A(P_0, P_1, out var text))
		{
			Type814_X.Method6302_A(text ?? Type870_c.Method6855_b("Kursus tidak bisa dipesan"), ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		long num = Method12340_aj(P_1);
		Type1201_B type1201_B = Method12319_b(P_0);
		type1201_B.Course = P_1;
		type1201_B.CourseDay = State.Day + 1;
		State.Today.UpgradeCost += num;
		Method12189_b(-num, Type870_c.Method6859_A("Kursus {0}", P_0.Name));
		Type814_X.Method6337_c(P_0.Id);
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0} ikut kursus {1} besok, lusa masuk lagi.", P_0.Name, Type1202_b.Method11534_B(P_1)), ToastKind.Good);
		Type841_x.Audio?.Method561_A("purchase");
		return true;
	}

	private void Method12343_Be()
	{
		Type1198_z[] field12087_A = Type1202_b.field12087_A;
		foreach (Type1198_z field12409_A in field12087_A)
		{
			if (!Method12380_I(field12409_A))
			{
				continue;
			}
			Type1201_B type1201_B = Method12319_b(field12409_A);
			if (type1201_B.Course == null)
			{
				continue;
			}
			if (State.Day > type1201_B.CourseDay)
			{
				string course = type1201_B.Course;
				if (!type1201_B.Skills.Contains(course))
				{
					type1201_B.Skills.Add(course);
				}
				type1201_B.Course = null;
				type1201_B.CourseDay = 0;
				string text;
				bool num = Method12333_A(field12409_A, out text);
				if (num)
				{
					type1201_B.ReadyDay = State.Day;
				}
				Type814_X.Method6337_c(field12409_A.Id);
				Type814_X.Method6302_A(num ? Type870_c.Method6859_A("{0} pulang kursus: kini menguasai {1}, dan siap naik pangkat.", field12409_A.Name, Type1202_b.Method11534_B(course)) : Type870_c.Method6859_A("{0} pulang kursus: kini menguasai {1}.", field12409_A.Name, Type1202_b.Method11534_B(course)), ToastKind.Good);
			}
			else if (State.Day == type1201_B.CourseDay)
			{
				int num2 = State.Tickets.Count((Type863_A P_0) => P_0.Assign == field12409_A.Id && P_0.State == TicketState.Queued);
				Type814_X.Method6302_A((num2 > 0) ? Type870_c.Method6859_A("{0} kursus {1} hari ini. {2} nota miliknya jadi Otomatis sampai besok.", field12409_A.Name, Type1202_b.Method11534_B(type1201_B.Course), num2) : Type870_c.Method6859_A("{0} kursus {1} hari ini. Besok ia masuk lagi.", field12409_A.Name, Type1202_b.Method11534_B(type1201_B.Course)));
			}
		}
	}

	private bool Method12344_H(Type1198_z P_0)
	{
		if (Method12380_I(P_0))
		{
			return State.Day <= Method12319_b(P_0).SulkUntil;
		}
		return false;
	}

	public string Method12346_h(Type1198_z P_0)
	{
		Type1201_B type1201_B = Method12319_b(P_0);
		if (type1201_B.Rank >= P_0.MaxRank)
		{
			return "";
		}
		Type1199_A type1199_A = Type1200_a.Method11506_A(type1201_B.Rank);
		Type1199_A type1199_A2 = Type1200_a.Method11506_A(type1201_B.Rank + 1);
		List<string> list = new List<string>();
		if (type1199_A2.MaxDifficulty > type1199_A.MaxDifficulty)
		{
			list.Add(Type870_c.Method6859_A("sanggup sampai kesulitan {0}", type1199_A2.MaxDifficulty));
		}
		if (type1199_A2.Quality > type1199_A.Quality + 0.001f)
		{
			list.Add(Type870_c.Method6855_b("hasil lebih rapi"));
		}
		if (type1199_A2.TimeMul < type1199_A.TimeMul - 0.001f)
		{
			list.Add(Type870_c.Method6855_b("kerja lebih cepat"));
		}
		return string.Join(", ", list);
	}

	public bool Method12350_aK(string P_0)
	{
		if (State.Method6803_a(P_0))
		{
			return true;
		}
		if (!State.Rintisan)
		{
			Type1095_e type1095_e = Type1082_a.Method10208_c(P_0);
			if (type1095_e != null)
			{
				return type1095_e.Category == UpgradeCategory.Perabot;
			}
			return false;
		}
		return false;
	}

	public bool Method12351_C(Type1095_e P_0)
	{
		if (P_0 != null && P_0.NeedsLand)
		{
			return InKios;
		}
		return false;
	}

	private bool Method12352_A(string[] P_0, int P_1)
	{
		if (P_1 >= 0 && P_1 < P_0.Length)
		{
			if (P_0[P_1] != null)
			{
				return Method12350_aK(P_0[P_1]);
			}
			return true;
		}
		return false;
	}

	private int Method12353_A(string[] P_0)
	{
		int num = 0;
		for (int i = 0; i < P_0.Length; i++)
		{
			if (Method12352_A(P_0, i))
			{
				num++;
			}
		}
		return num;
	}

	private bool Method12357_g(int P_0)
	{
		return Method12352_A(field12326_a, P_0);
	}

	public void Method12358_A(Type2220_g P_0)
	{
		if (P_0 != null)
		{
			field12326_a = P_0.Method18706_A();
			field12327_B = P_0.Method18707_C("queue");
			field12328_b = P_0.Method18707_C("done");
			if (field12292_A.Length < field12326_a.Length)
			{
				Array.Resize(ref field12292_A, field12326_a.Length);
			}
		}
	}

	private void Method12359_BF()
	{
		Type2220_g type2220_g = null;
		try
		{
			type2220_g = Type2220_g.Method18709_c(Type2220_g.Method18695_A(State));
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Sim] cannot read the layout of the stage: " + ex.Message);
		}
		if (type2220_g != null && (!type2220_g.field17924_A || !InKios))
		{
			Method12358_A(type2220_g);
		}
		else if (InKios)
		{
			field12326_a = new string[8] { null, null, "f_kursi", "f_kursi", "f_baca", "f_baca", "chairs2", "chairs2" };
			field12327_B = new string[2];
			field12328_b = new string[4];
			if (field12292_A.Length < field12326_a.Length)
			{
				Array.Resize(ref field12292_A, field12326_a.Length);
			}
		}
	}

	public bool Method12360_Bf()
	{
		if (State.Stage != 0 || !State.Method6803_a("lahan"))
		{
			return false;
		}
		State.Stage = 1;
		Method12359_BF();
		return true;
	}

	private static long Method12361_A(long P_0, float P_1, long P_2)
	{
		if (P_1 != 1f && P_0 > 0)
		{
			return Math.Max(P_2, Method12192_a((long)((double)P_0 * (double)P_1), P_2));
		}
		return P_0;
	}

	public long Method12362_c(Type1095_e P_0)
	{
		if (P_0 != null)
		{
			return Method12361_A(P_0.Price, Diff.PriceMul, 5000L);
		}
		return 0L;
	}

	public long Method12363_A(Type1092_d P_0)
	{
		if (P_0 != null)
		{
			return Method12361_A(P_0.Price, Diff.PriceMul, 5000L);
		}
		return 0L;
	}

	public long Method12364_H(int P_0)
	{
		return Method12361_A(Type1267_g.field12485_A[P_0], Diff.DebtMul, 25000L);
	}

	public long Method12365_ak(string P_0)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null)
		{
			return 0L;
		}
		if (Diff.PartMul != 1f)
		{
			return Math.Max(500L, Method12192_a((long)((float)type1091_D.Price * Diff.PartMul), 500L));
		}
		return type1091_D.Price;
	}

	public float Method12371_aL(string P_0)
	{
		return Method12372_D(P_0, Method12176_aD(P_0));
	}

	public float Method12372_D(string P_0, int P_1)
	{
		if (Diff.ToolWobble <= 0f)
		{
			return 0f;
		}
		float toolWobble = Diff.ToolWobble;
		float num = ((P_1 <= 1) ? 1f : ((P_1 != 2) ? 0f : 0.4f));
		return toolWobble * num;
	}

	public static int Method12373_al(string P_0)
	{
		if (field12329_B == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Type1090_c[] field11244_A = Type1082_a.field11244_A;
			foreach (Type1090_c type1090_c in field11244_A)
			{
				int val = Type1082_a.Method10204_a(type1090_c.DeviceId)?.UnlockLevel ?? 1;
				foreach (string item in type1090_c.Parts.Select((Type1088_b type1088_b) => type1088_b.Id).Concat(type1090_c.Steps.Select((Type1087_B type1087_B) => type1087_B.Part)))
				{
					if (!string.IsNullOrEmpty(item))
					{
						dictionary[item] = Math.Min(val, dictionary.GetValueOrDefault(item, int.MaxValue));
					}
				}
			}
			field12329_B = dictionary;
		}
		return field12329_B.GetValueOrDefault(P_0 ?? "", 1);
	}

	public bool Method12374_a(Type1089_C P_0)
	{
		if (P_0 != null && P_0.UnlockLevel <= State.Level && (!InKios || !P_0.NeedsWorkshop))
		{
			if (P_0.Id == "pc")
			{
				return State.Rintisan;
			}
			return true;
		}
		return false;
	}

	private static bool Method12375_A(Type1090_c P_0, string P_1)
	{
		if (!P_0.Parts.Any((Type1088_b type1088_b) => type1088_b.Id == P_1))
		{
			return P_0.Steps.Any((Type1087_B type1087_B) => type1087_B.Part == P_1);
		}
		return true;
	}

	public Type1093_E Method12376_aM(string P_0)
	{
		if (!State.Rintisan || Method12378_aN(P_0))
		{
			return null;
		}
		Type1090_c[] field11244_A = Type1082_a.field11244_A;
		foreach (Type1090_c type1090_c in field11244_A)
		{
			if (Method12374_a(Type1082_a.Method10204_a(type1090_c.DeviceId)) && Method12375_A(type1090_c, P_0))
			{
				Type1093_E type1093_E = Method12179_A(type1090_c);
				if (type1093_E != null)
				{
					return type1093_E;
				}
			}
		}
		return null;
	}

	public bool Method12377_am(string P_0)
	{
		if (!InKios || Method12378_aN(P_0))
		{
			return false;
		}
		bool result = false;
		Type1090_c[] field11244_A = Type1082_a.field11244_A;
		foreach (Type1090_c type1090_c in field11244_A)
		{
			if (Method12375_A(type1090_c, P_0))
			{
				result = true;
				Type1089_C type1089_C = Type1082_a.Method10204_a(type1090_c.DeviceId);
				if (type1089_C == null || !type1089_C.NeedsWorkshop)
				{
					return false;
				}
			}
		}
		return result;
	}

	public bool Method12378_aN(string P_0)
	{
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		if (type1091_D == null || type1091_D.Retired)
		{
			return false;
		}
		if (!State.Rintisan)
		{
			if (Type1082_a.field11244_A.Any((Type1090_c type1090_c2) => Method12375_A(type1090_c2, P_0)) && !Type1082_a.field11244_A.Any((Type1090_c type1090_c2) => Method12375_A(type1090_c2, P_0) && Method12181_A(type1090_c2) > 0f))
			{
				return State.Tickets.Any((Type863_A type863_A) => type863_A.IsActive && type863_A.Fault != null && Method12375_A(type863_A.Fault, P_0));
			}
			return true;
		}
		Type1090_c[] field11244_A = Type1082_a.field11244_A;
		foreach (Type1090_c type1090_c in field11244_A)
		{
			if (Method12374_a(Type1082_a.Method10204_a(type1090_c.DeviceId)) && Method12375_A(type1090_c, P_0) && Method12179_A(type1090_c) == null)
			{
				return true;
			}
		}
		if (Diff.FreeBench)
		{
			Type1103_I[] field11571_A = Type1106_j.field11571_A;
			foreach (Type1103_I type1103_I in field11571_A)
			{
				if (Method12374_a(Type1082_a.Method10204_a(type1103_I.DeviceId)) && type1103_I.Causes.Any((Type1101_H type1101_H) => Type1106_j.Method10741_a(type1101_H.Target) == P_0 || (type1101_H.Target == "Pad" && P_0 == "part_solder")))
				{
					return true;
				}
			}
		}
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.IsActive && ticket.Fault != null && Method12375_A(ticket.Fault, P_0))
			{
				return true;
			}
		}
		return false;
	}

	public bool Method12380_I(Type1198_z P_0)
	{
		if (P_0 != null)
		{
			return State.Method6803_a(P_0.UpgradeId);
		}
		return false;
	}

	public Type863_A Method12382_i(Type1198_z P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.ByAssistant && ticket.State == TicketState.InRepair && ticket.WorkerId == P_0.Id)
			{
				return ticket;
			}
		}
		return null;
	}

	private bool Method12383_t(Type863_A P_0)
	{
		if (P_0.ByAssistant)
		{
			return Method12380_I(P_0.WorkerDef);
		}
		return false;
	}

	public static bool Method12384_U(Type863_A P_0)
	{
		if (P_0 != null && !P_0.ByAssistant)
		{
			if (P_0.StepIndex <= 0)
			{
				return P_0.Free != null;
			}
			return true;
		}
		return false;
	}

	public string Method12385_u(Type863_A P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		if (P_0.Assign == "boss")
		{
			return "boss";
		}
		if (P_0.Assign != null && Method12338_G(Type1202_b.Method11531_A(P_0.Assign)))
		{
			if (!Method12384_U(P_0))
			{
				return P_0.Assign;
			}
			return "boss";
		}
		return null;
	}

	public bool Method12386_V(Type863_A P_0)
	{
		if (P_0 == null || P_0.State != TicketState.Queued || P_0.ByAssistant)
		{
			return false;
		}
		string text = Method12385_u(P_0);
		if (text != null)
		{
			return text == "boss";
		}
		return true;
	}

	public string Method12387_v(Type863_A P_0)
	{
		string text = Method12385_u(P_0);
		if (text != null)
		{
			if (!(text == "boss"))
			{
				return Type1202_b.Method11531_A(text).Name;
			}
			return Type870_c.Method6855_b("Saya");
		}
		return Type870_c.Method6855_b("Otomatis");
	}

	private void Method12388_BG()
	{
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket.State == TicketState.Queued && ticket.ByAssistant)
			{
				ticket.ByAssistant = false;
				ticket.Worker = null;
			}
		}
	}

	private int Method12390_A(Type1198_z P_0, Type863_A P_1)
	{
		return Math.Max(0, (P_1.Fault?.Difficulty ?? 1) - Method12323_a(P_0, P_1.DeviceId));
	}

	private float Method12391_a(Type1198_z P_0, Type863_A P_1)
	{
		float num = ((P_0.Id == "asisten") ? AsistenTimeMul : 1f) * (Method12344_H(P_0) ? 1.5f : 1f);
		return (float)P_1.Fault.WorkMinutes * Method12325_b(P_0, P_1.DeviceId) * num * (1f + 0.35f * (float)Method12390_A(P_0, P_1));
	}

	private float Method12392_B(Type1198_z P_0, Type863_A P_1)
	{
		float num = ((P_0.Id == "asisten") ? AsistenQualityAdd : 0f);
		return Method12324_B(P_0, P_1.DeviceId) + num - 0.14f * (float)Method12390_A(P_0, P_1);
	}

	private int Method12393_A(string P_0, Type863_A P_1)
	{
		int num = 0;
		foreach (Type863_A ticket in State.Tickets)
		{
			if (ticket == P_1 || !ticket.ByAssistant || ticket.State != TicketState.InRepair || ticket.Fault == null)
			{
				continue;
			}
			Type1088_b[] parts = ticket.Fault.Parts;
			foreach (Type1088_b type1088_b in parts)
			{
				if (type1088_b.Id == P_0)
				{
					num += type1088_b.Qty;
				}
			}
		}
		return num;
	}

	private bool Method12394_W(Type863_A P_0)
	{
		if (Method12235_p(P_0).Count > 0)
		{
			return false;
		}
		Type1088_b[] parts = P_0.Fault.Parts;
		foreach (Type1088_b type1088_b in parts)
		{
			int num = Method12393_A(type1088_b.Id, P_0);
			if (num > 0 && State.Method6802_A(type1088_b.Id) < num + type1088_b.Qty)
			{
				return false;
			}
		}
		return true;
	}

	private bool Method12395_B(Type863_A P_0, out string P_1)
	{
		P_1 = null;
		if (P_0 == null || P_0.Fault == null)
		{
			P_1 = Type870_c.Method6855_b("Tiket tidak tersedia.");
			return false;
		}
		if (P_0.ByAssistant && P_0.State == TicketState.InRepair)
		{
			return true;
		}
		if (P_0.State != TicketState.Queued || P_0 == PlayerTicket)
		{
			P_1 = Type870_c.Method6855_b("Sedang di meja kerjamu.");
			return false;
		}
		if (P_0.StepIndex > 0)
		{
			P_1 = Type870_c.Method6855_b("Sudah kamu kerjakan sebagian.");
			return false;
		}
		if (P_0.Free != null)
		{
			P_1 = Type870_c.Method6855_b("Servis bongkar bebas hanya bisa kamu kerjakan.");
			return false;
		}
		if (P_0.IsPc)
		{
			P_1 = Type870_c.Method6855_b("Rakit PC hanya bisa kamu kerjakan.");
			return false;
		}
		Type1093_E type1093_E = Method12178_n(P_0);
		if (type1093_E != null)
		{
			P_1 = Type870_c.Method6859_A("Butuh {0}: toko belum punya.", Method12180_A(type1093_E));
			return false;
		}
		return true;
	}

	public Type1220_a Method12396_b(Type1198_z P_0, Type863_A P_1)
	{
		if (P_0 == null)
		{
			return new Type1220_a
			{
				Note = "?"
			};
		}
		if (Method12337_f(P_0))
		{
			return new Type1220_a
			{
				Note = Type870_c.Method6855_b("Sedang kursus hari ini. Besok ia masuk lagi.")
			};
		}
		if (Method11633_c(P_0.Id))
		{
			return new Type1220_a
			{
				Note = Type870_c.Method6855_b("Cuti hari ini. Besok ia masuk lagi.")
			};
		}
		if (Method11635_D(P_0.Id))
		{
			return new Type1220_a
			{
				Note = Type870_c.Method6855_b("Belum datang hari ini.")
			};
		}
		if (!Method12268_A(P_0))
		{
			return new Type1220_a
			{
				Note = Type870_c.Method6855_b("Sudah pulang. Besok ia masuk lagi.")
			};
		}
		if (!Method12395_B(P_1, out var text))
		{
			return new Type1220_a
			{
				Note = (text ?? "?")
			};
		}
		bool flag = Method12394_W(P_1) || (P_1.ByAssistant && P_1.State == TicketState.InRepair);
		return new Type1220_a
		{
			Can = true,
			Specialist = Method12322_A(P_0, P_1.DeviceId),
			Over = Method12390_A(P_0, P_1),
			Minutes = Method12391_a(P_0, P_1),
			Quality = Mathf.Clamp(Method12392_B(P_0, P_1) + 0.01f, 0f, 1f),
			WaitsForParts = !flag,
			Note = (flag ? null : Type870_c.Method6855_b("Menunggu part lengkap di laci."))
		};
	}

	public bool Method12397_A(Type863_A P_0, string P_1)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			P_1 = null;
		}
		bool flag = P_0 == null || P_0 == PlayerTicket;
		if (!flag)
		{
			TicketState state = P_0.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		if (P_1 != null && P_1 != "boss")
		{
			Type1198_z type1198_z = Type1202_b.Method11531_A(P_1);
			if (!Method12338_G(type1198_z) || !Method12395_B(P_0, out var _))
			{
				return false;
			}
		}
		if (P_0.ByAssistant && P_0.State == TicketState.InRepair && P_1 != null && P_1 != P_0.WorkerId)
		{
			P_0.State = TicketState.Queued;
			P_0.ByAssistant = false;
			P_0.Worker = null;
			P_0.AssistProgress = 0f;
		}
		P_0.Assign = P_1;
		Type814_X.Method6298_a(P_0);
		return true;
	}

	private void Method12398_c(float P_0)
	{
		field12330_A.Clear();
		Type1198_z[] field12087_A = Type1202_b.field12087_A;
		foreach (Type1198_z type1198_z in field12087_A)
		{
			if (!Method12268_A(type1198_z))
			{
				continue;
			}
			Type863_A type863_A = Method12382_i(type1198_z);
			if (type863_A == null)
			{
				field12330_A.Add(type1198_z);
			}
			else
			{
				if (OutageNow)
				{
					continue;
				}
				float b = Method12391_a(type1198_z, type863_A);
				float assistProgress = type863_A.AssistProgress;
				type863_A.AssistProgress = Mathf.Min(1f, type863_A.AssistProgress + P_0 / Mathf.Max(1f, b));
				if (Mathf.FloorToInt(assistProgress * 20f) != Mathf.FloorToInt(type863_A.AssistProgress * 20f))
				{
					Type814_X.Method6298_a(type863_A);
				}
				if (!(type863_A.AssistProgress < 1f))
				{
					Type1088_b[] parts = type863_A.Fault.Parts;
					foreach (Type1088_b type1088_b in parts)
					{
						Method12244_A(type1088_b.Id, type1088_b.Qty, type863_A);
					}
					Type1087_B[] steps = type863_A.Steps;
					float field12414_A = Method12392_B(type1198_z, type863_A);
					type863_A.StepScores = steps.Select((Type1087_B type1087_B) => field12414_A + Rng.Method10157_A(-0.06f, 0.08f)).ToList();
					type863_A.StepIndex = steps.Length;
					type863_A.Diagnosed = true;
					int num = Method12390_A(type1198_z, type863_A);
					Method12240_R(type863_A);
					Method12335_A(type1198_z, type863_A, num);
				}
			}
		}
		if (field12330_A.Count == 0 || OutageNow)
		{
			return;
		}
		for (int num2 = 0; num2 < field12330_A.Count; num2++)
		{
			Type1198_z type1198_z2 = field12330_A[num2];
			Type863_A type863_A2 = Method12399_A(type1198_z2, num2);
			if (type863_A2 != null)
			{
				type863_A2.ByAssistant = true;
				type863_A2.Worker = type1198_z2.Id;
				type863_A2.State = TicketState.InRepair;
				type863_A2.AssistProgress = 0f;
				Type814_X.Method6296_A(type1198_z2.Id, Type1207_C.Method11543_A(Rng, type1198_z2.WorkLines));
				Type814_X.Method6298_a(type863_A2);
			}
		}
	}

	private Type863_A Method12399_A(Type1198_z P_0, int P_1)
	{
		Type863_A type863_A = null;
		Type863_A type863_A2 = null;
		Type863_A type863_A3 = null;
		foreach (Type863_A queuedTicket in QueuedTickets)
		{
			if (queuedTicket.State != TicketState.Queued || queuedTicket == PlayerTicket || queuedTicket.StepIndex != 0 || queuedTicket.Free != null || queuedTicket.IsPc || Method12178_n(queuedTicket) != null)
			{
				continue;
			}
			if (queuedTicket.Assign == P_0.Id)
			{
				if (type863_A == null && Method12394_W(queuedTicket))
				{
					type863_A = queuedTicket;
				}
				continue;
			}
			if ((queuedTicket.Assign != null && (!(queuedTicket.Assign != "boss") || Method12338_G(Type1202_b.Method11531_A(queuedTicket.Assign)))) || queuedTicket.Rush || queuedTicket.Fault.Difficulty > Method12323_a(P_0, queuedTicket.DeviceId))
			{
				continue;
			}
			bool flag = Method12322_A(P_0, queuedTicket.DeviceId);
			bool num;
			if (!flag)
			{
				num = type863_A3 != null;
			}
			else
			{
				if (type863_A2 == null)
				{
					goto IL_0135;
				}
				num = type863_A2.Fault.Difficulty >= queuedTicket.Fault.Difficulty;
			}
			if (num)
			{
				continue;
			}
			goto IL_0135;
			IL_0135:
			if ((flag || !Method12400_a(P_0, queuedTicket, P_1)) && Method12394_W(queuedTicket))
			{
				if (flag)
				{
					type863_A2 = queuedTicket;
				}
				else
				{
					type863_A3 = queuedTicket;
				}
			}
		}
		return type863_A ?? type863_A2 ?? type863_A3;
	}

	private bool Method12400_a(Type1198_z P_0, Type863_A P_1, int P_2)
	{
		for (int i = 0; i < field12330_A.Count; i++)
		{
			if (i != P_2)
			{
				Type1198_z type1198_z = field12330_A[i];
				if (Method12322_A(type1198_z, P_1.DeviceId) && P_1.Fault.Difficulty <= Method12323_a(type1198_z, P_1.DeviceId))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static double Method12407_a(int P_0, int P_1)
	{
		int num = (P_0 * -1640531535) ^ (P_1 * -1028477387);
		int num2 = (num ^ (num >>> 16)) * 2146121005;
		int num3 = (num2 ^ (num2 >>> 15)) * -2073254261;
		return (double)(uint)(num3 ^ (num3 >>> 16)) / 4294967296.0;
	}

	public static float Method12408_A(Type1096_F P_0, bool P_1)
	{
		return Math.Min(0.7f, (Type1339_H.Method13407_A(P_0) ? 0.55f : 0.35f) + (P_1 ? 0.15f : 0f));
	}

	public static float[] Method12409_D(float P_0)
	{
		float num = Math.Clamp((P_0 - 1f) * 0.5f, -0.15f, 0.15f);
		float num2 = Type1349_l.field13217_A[0] - num;
		float num3 = Math.Max(0.02f, Type1349_l.field13217_A[2] + num * 0.6f);
		return new float[3]
		{
			num2,
			1f - num2 - num3,
			num3
		};
	}

	public bool Method12410_h(int P_0)
	{
		return Method12407_a(P_0, 41) < (double)Diff.TrxQris;
	}

	public static Type1340_h Method12411_A(int P_0, Type1096_F P_1)
	{
		bool flag = Type1339_H.Method13407_A(P_1);
		Type1340_h type1340_h = new Type1340_h();
		int num = 0;
		Type1338_g[] field13141_A = Type1339_H.field13141_A;
		foreach (Type1338_g type1338_g in field13141_A)
		{
			num += (flag ? type1338_g.YoungWeight : type1338_g.Weight);
		}
		double num2 = Method12407_a(P_0, 43) * (double)num;
		for (int j = 0; j < Type1339_H.field13141_A.Length; j++)
		{
			num2 -= (double)(flag ? Type1339_H.field13141_A[j].YoungWeight : Type1339_H.field13141_A[j].Weight);
			type1340_h.Provider = j;
			if (num2 < 0.0)
			{
				break;
			}
		}
		float[] array = Method12409_D(P_1?.BudgetMul ?? 1f);
		double num3 = Method12407_a(P_0, 44);
		type1340_h.Need = ((!(num3 < (double)array[0])) ? ((num3 < (double)(array[0] + array[1])) ? 1 : 2) : 0);
		type1340_h.Clue = Math.Min(Type1339_H.field13142_A[type1340_h.Need].Length - 1, (int)(Method12407_a(P_0, 45) * (double)Type1339_H.field13142_A[type1340_h.Need].Length));
		return type1340_h;
	}

	public Type1341_I Method12412_w(Type863_A P_0)
	{
		Type1341_I type1341_I = new Type1341_I();
		if (P_0 == null)
		{
			return type1341_I;
		}
		Type1096_F type1096_F = P_0.Customer?.Arch;
		type1341_I.field13147_A = Method12410_h(P_0.Seed);
		type1341_I.field13148_a = Method12407_a(P_0.Seed, 42) < (double)Method12408_A(type1096_F, P_0.Device?.IsPhone ?? false);
		type1341_I.field13149_A = Method12411_A(P_0.Seed, type1096_F);
		if (State.Trx?.Forced != null && State.Trx.Forced.TryGetValue(P_0.Seed, out var value) && value != null)
		{
			if (value.Qris >= 0)
			{
				type1341_I.field13147_A = value.Qris == 1;
			}
			if (value.Asks >= 0)
			{
				type1341_I.field13148_a = value.Asks == 1;
			}
			if (value.Provider >= 0)
			{
				type1341_I.field13149_A.Provider = Math.Clamp(value.Provider, 0, Type1339_H.field13141_A.Length - 1);
			}
			if (value.Need >= 0)
			{
				type1341_I.field13149_A.Need = Math.Clamp(value.Need, 0, 2);
				type1341_I.field13149_A.Clue = Math.Min(type1341_I.field13149_A.Clue, Type1339_H.field13142_A[type1341_I.field13149_A.Need].Length - 1);
			}
		}
		return type1341_I;
	}

	public void Method12413_A(Type863_A P_0, bool? P_1 = null, bool? P_2 = null, int P_3 = -1, int P_4 = -1)
	{
		if (P_0 != null)
		{
			if (!X.Forced.TryGetValue(P_0.Seed, out var value) || value == null)
			{
				value = (X.Forced[P_0.Seed] = new Type1342_i());
			}
			if (P_1.HasValue)
			{
				value.Qris = (P_1.Value ? 1 : 0);
			}
			if (P_2.HasValue)
			{
				value.Asks = (P_2.Value ? 1 : 0);
			}
			if (P_3 >= 0)
			{
				value.Provider = P_3;
			}
			if (P_4 >= 0)
			{
				value.Need = P_4;
			}
		}
	}

	public void Method12414_B(long P_0)
	{
		X.Saldo = Math.Max(0L, P_0);
		Type814_X.Method6340_F();
	}

	public string Method12415_A(Type1340_h P_0, bool P_1, bool P_2 = true)
	{
		if (P_0 == null)
		{
			return "";
		}
		string text = (P_1 ? Type870_c.Method6859_A("Sekalian isi paket data {0}, Mas.", P_0.Def.Name) : Type870_c.Method6859_A("Mau isi paket data {0}, Mas.", P_0.Def.Name));
		if (!P_2 || !Diff.TrxClue)
		{
			return text;
		}
		return text + " " + Type870_c.Method6855_b(P_0.ClueText);
	}

	public Type1343_J[] Method12416_A(Type1340_h P_0)
	{
		Type1343_J[] array = new Type1343_J[3];
		long trxSaldo = TrxSaldo;
		for (int i = 0; i < array.Length; i++)
		{
			Type1337_G type1337_G = Type1339_H.Method13405_A(P_0?.Provider ?? 0, i);
			bool flag = trxSaldo >= type1337_G.Cost;
			array[i] = new Type1343_J
			{
				field13154_A = i,
				field13155_A = type1337_G,
				field13156_A = flag,
				field13157_A = (flag ? null : Type870_c.Method6855_b("Saldo kurang")),
				field13158_a = (P_0 != null && Diff.TrxSuggest && i == P_0.Need)
			};
		}
		return array;
	}

	public Type1345_j Method12417_A(Type1340_h P_0, int P_1)
	{
		Type1345_j type1345_j = new Type1345_j
		{
			field13165_A = (P_0?.Provider ?? 0)
		};
		if (P_0 == null || P_1 < 0 || P_1 >= 3 || !TrxAppOn)
		{
			return type1345_j;
		}
		if (P_1 > P_0.Need)
		{
			if (!Diff.TrxCorrects)
			{
				type1345_j.field13164_A = TrxOutcome.TooBig;
				type1345_j.field13166_a = P_1;
				type1345_j.field13167_A = Type1339_H.Method13405_A(P_0.Provider, P_1);
				return type1345_j;
			}
			P_1 = P_0.Need;
			type1345_j.field13168_A = true;
		}
		type1345_j.field13166_a = P_1;
		type1345_j.field13167_A = Type1339_H.Method13405_A(P_0.Provider, P_1);
		type1345_j.field13164_A = ((TrxSaldo >= type1345_j.field13167_A.Cost) ? TrxOutcome.Sold : TrxOutcome.NoSaldo);
		return type1345_j;
	}

	private void Method12418_A(Type1345_j P_0, string P_1, int P_2, bool P_3, bool P_4)
	{
		if (P_0 != null && P_0.Sold)
		{
			Type1348_L x = X;
			long saldo = x.Saldo;
			x.Saldo = Math.Max(0L, saldo - P_0.field13167_A.Cost);
			x.Sold++;
			State.Today.DataSales += P_0.field13167_A.Price;
			State.Today.DataSold++;
			State.TotalIncome += P_0.field13167_A.Price;
			Method12420_A(new Type1346_K
			{
				Kind = 1,
				No = P_2,
				Customer = P_1,
				Provider = P_0.field13165_A,
				Pack = P_0.field13166_a,
				Qris = P_3,
				ByKasir = P_4,
				Amount = P_0.field13167_A.Price,
				Cost = P_0.field13167_A.Cost
			});
			Method12189_b(P_0.field13167_A.Price, Type870_c.Method6855_b("Paket data"));
			if (Diff.TrxSaldoWarn && saldo >= 50000 && x.Saldo < 50000)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Saldo paket data tinggal {0}. Isi di Lapak POS, Stok Part.", Type1077_y.Method10139_A(x.Saldo)), ToastKind.Info, "trx_saldo");
			}
			Type814_X.Method6340_F();
		}
	}

	public Type1345_j Method12419_A(Type1340_h P_0, int P_1, string P_2, bool P_3 = false, bool P_4 = false)
	{
		Type1345_j type1345_j = Method12417_A(P_0, P_1);
		if (!type1345_j.Sold)
		{
			return type1345_j;
		}
		Method12418_A(type1345_j, P_2, 0, P_3, P_4);
		Type841_x.Audio?.Method561_A("cash_register");
		return type1345_j;
	}

	private void Method12420_A(Type1346_K P_0)
	{
		Type1348_L x = X;
		P_0.Day = State.Day;
		P_0.Minute = State.Minute;
		x.Log.RemoveAll((Type1346_K type1346_K) => type1346_K.Day < State.Day - 1);
		x.Log.Add(P_0);
	}

	public void Method12421_A(string P_0, int P_1, Type1340_h P_2, int P_3, string P_4, bool P_5)
	{
		if (HasTransaksi && !field12333_h)
		{
			Method12420_A(new Type1346_K
			{
				Kind = 2,
				No = P_1,
				Customer = P_0,
				Provider = (P_2?.Provider ?? 0),
				Pack = Math.Clamp(P_3, 0, 2),
				ByKasir = P_5,
				Note = P_4
			});
			Type814_X.Method6340_F();
		}
	}

	public void Method12422_Bg()
	{
		if (!field12333_h)
		{
			X.DataAsked++;
			State.Today.DataAsked++;
			Type814_X.Method6340_F();
		}
	}

	public bool Method12423_c(out string P_0)
	{
		P_0 = null;
		if (field12333_h || !HasTransaksi)
		{
			P_0 = Type870_c.Method6855_b("Butuh Lapak POS: Transaksi");
			return false;
		}
		if (State.Money < 100000)
		{
			P_0 = Type870_c.Method6855_b("Uang kas tidak cukup");
			return false;
		}
		return true;
	}

	public bool Method12424_BH()
	{
		if (!Method12423_c(out var text))
		{
			Type814_X.Method6302_A(text, ToastKind.Bad);
			Type841_x.Audio?.Method561_A("ui_error");
			return false;
		}
		Method12425_Bh();
		Type841_x.Audio?.Method561_A("purchase");
		return true;
	}

	private void Method12425_Bh()
	{
		X.Saldo += 100000L;
		State.Today.DataCost += 100000L;
		Method12189_b(-100000L, Type870_c.Method6855_b("Isi saldo paket data"));
		Type814_X.Method6340_F();
	}

	private void Method12426_BI()
	{
		Type1348_L x = X;
		x.Saldo = Math.Max(x.Saldo, 100000L);
		x.PreparedDay = State.Day;
		x.Bought = true;
		Type814_X.Method6340_F();
	}

	private void Method12427_Bi()
	{
		field12334_A.Clear();
		if (!field12333_h && HasTransaksi)
		{
			Type1348_L x = X;
			x.Log.RemoveAll((Type1346_K P_0) => P_0.Day < State.Day - 1);
			bool num = x.PreparedDay != State.Day;
			x.PreparedDay = State.Day;
			if (!num && x.AutoTopUpDay == State.Day && State.Today.DataCost == 0L)
			{
				State.Today.DataCost = 100000L;
			}
			if (num && Diff.TrxAutoTopUp && x.Saldo < 50000 && State.Money >= 300000)
			{
				Method12425_Bh();
				x.AutoTopUpDay = State.Day;
				Type814_X.Method6302_A(Type870_c.Method6859_A("Saldo paket data menipis: diisi otomatis {0}. Saldo sekarang {1}.", Type1077_y.Method10139_A(100000L), Type1077_y.Method10139_A(x.Saldo)), ToastKind.Info, "trx_saldo");
			}
		}
	}

	private long Method12428_X(Type863_A P_0)
	{
		if (P_0 == null || P_0.State != TicketState.Repaired || P_0.IsWarranty)
		{
			return 0L;
		}
		if (P_0.IsPc)
		{
			return Method12069_A(P_0, false);
		}
		if (!P_0.Rush || Method11680_B(P_0))
		{
			return P_0.Price;
		}
		return Method12192_a((long)((float)P_0.Price * 0.5f), 5000L);
	}

	private void Method12429_A(Type1283_M P_0)
	{
		if (P_0?.field12753_A == null || !P_0.field12754_A || P_0.field12755_a || P_0.field12759_C)
		{
			return;
		}
		P_0.field12761_A = Method12428_X(P_0.field12753_A);
		P_0.field12762_D = P_0.field12761_A > 0;
		if (!P_0.field12762_D || !TrxActive)
		{
			return;
		}
		Type1341_I type1341_I = Method12412_w(P_0.field12753_A);
		bool flag = (P_0.field12763_d = TrxAppOn);
		P_0.field12764_E = type1341_I.field13147_A;
		P_0.field12765_e = type1341_I.field13147_A && !flag;
		P_0.field12766_F = type1341_I.field13148_a;
		if (type1341_I.field13148_a)
		{
			P_0.field12767_A = type1341_I.field13149_A;
			P_0.field12768_a = Method12415_A(type1341_I.field13149_A, true);
			if (flag)
			{
				P_0.field12769_A = Method12416_A(type1341_I.field13149_A);
			}
		}
	}

	public bool Method12430_q(Type1279_k P_0)
	{
		if (TrxAppOn && P_0 != null && P_0 == CounterVisit && P_0.Purpose == VisitPurpose.Pickup && P_0.Ticket != null)
		{
			return Method12428_X(P_0.Ticket) > 0;
		}
		return false;
	}

	private Type1332_d Method12431_a(Type863_A P_0, int P_1)
	{
		if (!TrxActive || Method12428_X(P_0) <= 0)
		{
			return null;
		}
		Type1332_d type1332_d = new Type1332_d
		{
			field13099_A = Method12412_w(P_0),
			field13100_A = TrxAppOn
		};
		if (type1332_d.field13099_A.field13147_A && !type1332_d.field13100_A)
		{
			type1332_d.field13101_a = (type1332_d.field13105_b = true);
			type1332_d.field13104_A += 0.5f;
		}
		if (!type1332_d.field13099_A.field13148_a)
		{
			return type1332_d;
		}
		if (!type1332_d.field13100_A)
		{
			type1332_d.field13102_B = true;
		}
		else if (P_1 >= 0)
		{
			type1332_d.field13103_A = Method12417_A(type1332_d.field13099_A.field13149_A, P_1);
			if (type1332_d.field13103_A.field13164_A == TrxOutcome.TooBig)
			{
				type1332_d.field13104_A += Diff.TrxTooBigStars;
			}
		}
		return type1332_d;
	}

	private void Method12432_A(Type1279_k P_0, Type863_A P_1, Type1332_d P_2, Type1284_m P_3, long P_4)
	{
		if (P_2 == null)
		{
			return;
		}
		bool servedByKasir = P_0.ServedByKasir;
		bool flag = (P_3.field12784_d = P_2.field13099_A.field13147_A && P_2.field13100_A);
		if (P_2.field13100_A)
		{
			Method12420_A(new Type1346_K
			{
				Kind = 0,
				No = P_1.No,
				Customer = P_0.Name,
				Qris = flag,
				ByKasir = servedByKasir,
				Amount = P_4
			});
		}
		if (P_2.field13101_a)
		{
			P_3.field12785_E = true;
			X.QrisRefused++;
			State.Today.QrisRefused++;
			P_3.field12786_a = (HasTransaksi ? Type870_c.Method6855_b("Maunya bayar QRIS, tapi listrik padam. Pelanggan tarik tunai dulu.") : Type870_c.Method6855_b("Maunya bayar QRIS, toko belum bisa. Pelanggan tarik tunai dulu."));
			if (servedByKasir && Diff.TrxNotice)
			{
				Type814_X.Method6302_A(HasTransaksi ? Type870_c.Method6859_A("{0} mau bayar QRIS, tapi listrik padam: bintangnya berkurang.", P_0.NameText) : Type870_c.Method6859_A("{0} mau bayar QRIS, toko belum bisa: bintangnya berkurang.", P_0.NameText), ToastKind.Bad, "trx_qris");
			}
		}
		if (P_2.field13099_A.field13148_a)
		{
			P_3.field12787_e = true;
			P_3.field12788_a = P_2.field13099_A.field13149_A.Provider;
		}
		if (P_2.field13102_B)
		{
			X.DataAsked++;
			State.Today.DataAsked++;
			P_3.field12792_B = (HasTransaksi ? Type870_c.Method6855_b("Tanya paket data, aplikasi mati selama listrik padam.") : Type870_c.Method6855_b("Tanya paket data, toko belum jual."));
		}
		else if (P_2.field13103_A != null)
		{
			P_3.field12789_A = P_2.field13103_A;
			switch (P_2.field13103_A.field13164_A)
			{
			case TrxOutcome.Sold:
				Method12418_A(P_2.field13103_A, P_0.Name, P_1.No, flag, servedByKasir);
				P_3.field12790_B = P_2.field13103_A.field13167_A.Price;
				P_3.field12792_B = (P_2.field13103_A.field13168_A ? Type870_c.Method6859_A("Ia memilih paket {0}: +{1}", Type870_c.Method6855_b(P_2.field13103_A.field13167_A.Name), Type1077_y.Method10139_A(P_2.field13103_A.field13167_A.Price)) : Type870_c.Method6859_A("Paket data +{0}", Type1077_y.Method10139_A(P_2.field13103_A.field13167_A.Price)));
				break;
			case TrxOutcome.TooBig:
				P_3.field12791_B = Diff.TrxTooBigStars;
				P_3.field12792_B = Type870_c.Method6855_b("Paket ditolak: kemahalan.");
				break;
			case TrxOutcome.NoSaldo:
				P_3.field12792_B = Type870_c.Method6855_b("Paket tidak terjual: saldo kurang.");
				break;
			}
		}
		Type814_X.Method6340_F();
	}

	private int Method12433_a(Type1283_M P_0)
	{
		if (P_0 == null || !P_0.field12766_F || !P_0.field12763_d || P_0.field12767_A == null)
		{
			return -1;
		}
		int num = (Diff.TrxKasirMatch ? P_0.field12767_A.Need : 0);
		if (TrxSaldo >= Type1339_H.Method13405_A(P_0.field12767_A.Provider, num).Cost)
		{
			return num;
		}
		Method12421_A(P_0.field12752_A?.Name, P_0.field12753_A?.No ?? 0, P_0.field12767_A, num, Type870_c.Method6860_d("Saldo habis"), true);
		return -1;
	}

	public int Method12434_a(Type1340_h P_0)
	{
		if (P_0 == null || !TrxAppOn)
		{
			return -1;
		}
		int num = (Diff.TrxKasirMatch ? P_0.Need : 0);
		if (TrxSaldo < Type1339_H.Method13405_A(P_0.Provider, num).Cost)
		{
			return -1;
		}
		return num;
	}

	public List<Type1346_K> Method12435_I(int P_0)
	{
		List<Type1346_K> list = new List<Type1346_K>();
		if (State.Trx?.Log == null)
		{
			return list;
		}
		for (int num = State.Trx.Log.Count - 1; num >= 0; num--)
		{
			Type1346_K type1346_K = State.Trx.Log[num];
			if (type1346_K != null && type1346_K.Day == P_0)
			{
				list.Add(type1346_K);
			}
		}
		return list;
	}

	public Type1347_k Method12436_i(int P_0)
	{
		Type1347_k type1347_k = new Type1347_k();
		if (State.Trx?.Log == null)
		{
			return type1347_k;
		}
		foreach (Type1346_K item in State.Trx.Log)
		{
			if (item != null && item.Day == P_0 && item.Kind != 2)
			{
				type1347_k.field13184_A++;
				if (item.Qris)
				{
					type1347_k.field13185_a++;
					type1347_k.field13188_a += item.Amount;
				}
				else
				{
					type1347_k.field13186_B++;
					type1347_k.field13187_A += item.Amount;
				}
				if (item.Kind == 1)
				{
					type1347_k.field13189_b++;
					type1347_k.field13190_B += item.Amount;
					type1347_k.field13191_b += item.Amount - item.Cost;
				}
			}
		}
		return type1347_k;
	}

	public string Method12437_BJ()
	{
		Type1347_k type1347_k = Method12436_i(State.Day);
		if (type1347_k.field13184_A != 0)
		{
			return Type870_c.Method6859_A("Hari ini {0} transaksi · QRIS {1}", type1347_k.field13184_A, type1347_k.field13185_a);
		}
		return Type870_c.Method6855_b("Belum ada transaksi hari ini");
	}

	public void Method12441_g(bool P_0 = true)
	{
		X.Bought = P_0;
	}

	private int Method12442_J(int P_0)
	{
		int num = (State.Seed * -1640531535) ^ (State.Day * -2048144789) ^ (P_0 * -1028477387);
		int num2 = (num ^ (num >>> 16)) * 2146121005;
		int num3 = (num2 ^ (num2 >>> 15)) * -2073254261;
		return ((num3 ^ (num3 >>> 16)) & 0x7FFFFFFF) | 1;
	}

	private void Method12445_d(float P_0)
	{
		if (field12333_h || TourHold)
		{
			return;
		}
		bool trxWalkInsOn = TrxWalkInsOn;
		if (!trxWalkInsOn && !TrxProblemOn && field12334_A.Count == 0)
		{
			Type1348_L trx = State.Trx;
			if (trx == null || !(trx.WalkDue > 0f))
			{
				return;
			}
		}
		Type1348_L x = X;
		if (x.WalkDay != State.Day)
		{
			x.WalkDay = State.Day;
			x.WalkMinutes = 0f;
			x.WalkRolls = 0;
			x.WalkDue = 0f;
			x.WalkSeed = 0;
		}
		if (TrxDoorOpen && (trxWalkInsOn || TrxProblemOn))
		{
			x.WalkMinutes += P_0;
			while (x.WalkRolls < (int)(x.WalkMinutes / 120f))
			{
				int num = ++x.WalkRolls;
				if (!OutageNow && !(Method12407_a(Method12442_J(60), num) >= 0.550000011920929))
				{
					if (!trxWalkInsOn)
					{
						Method12422_Bg();
						continue;
					}
					x.WalkSeed = Method12442_J(70 + num);
					x.WalkDue = State.Minute + (float)(Method12407_a(x.WalkSeed, 55) * 40.0);
				}
			}
		}
		for (int i = 0; i < field12334_A.Count; i++)
		{
			if (!TrxDoorOpen || OutageNow)
			{
				field12334_A.Clear();
				break;
			}
			if (!(State.Minute < field12334_A[i].At) && TrxRoomInLine)
			{
				Type1333_E item = field12334_A[i].Who;
				field12334_A.RemoveAt(i);
				Method12446_A(item.Seed, item.Provider, item.Need);
				break;
			}
		}
		if (!(x.WalkDue <= 0f))
		{
			if (!TrxDoorOpen || OutageNow || !HasTransaksi)
			{
				x.WalkDue = 0f;
				x.WalkSeed = 0;
			}
			else if (!(State.Minute < x.WalkDue) && TrxRoomInLine)
			{
				int walkSeed = x.WalkSeed;
				x.WalkDue = 0f;
				x.WalkSeed = 0;
				Method12446_A(walkSeed);
			}
		}
	}

	private Type1279_k Method12446_A(int P_0, int P_1 = -1, int P_2 = -1)
	{
		Type1096_F[] field11248_A = Type1082_a.field11248_A;
		float num = 0f;
		Type1096_F[] array = field11248_A;
		foreach (Type1096_F type1096_F in array)
		{
			num += type1096_F.Weight;
		}
		double num2 = Method12407_a(P_0, 51) * (double)num;
		Type1096_F type1096_F2 = field11248_A[^1];
		array = field11248_A;
		foreach (Type1096_F type1096_F3 in array)
		{
			num2 -= (double)type1096_F3.Weight;
			if (num2 < 0.0)
			{
				type1096_F2 = type1096_F3;
				break;
			}
		}
		Type1340_h type1340_h = Method12411_A(P_0, type1096_F2);
		if (P_1 >= 0)
		{
			type1340_h.Provider = Math.Clamp(P_1, 0, Type1339_H.field13141_A.Length - 1);
		}
		if (P_2 >= 0)
		{
			type1340_h.Need = Math.Clamp(P_2, 0, 2);
			type1340_h.Clue = Math.Min(type1340_h.Clue, Type1339_H.field13142_A[type1340_h.Need].Length - 1);
		}
		string[] names = type1096_F2.Names;
		string name = ((names != null && names.Length > 0) ? names[Math.Min(names.Length - 1, (int)(Method12407_a(P_0, 52) * (double)names.Length))] : Type870_c.Method6860_d("Pelanggan"));
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = new Type862_z
			{
				Id = State.NextCustomerId++,
				ArchetypeId = type1096_F2.Id,
				Name = name
			},
			Purpose = VisitPurpose.DataBuyer,
			SpawnMarker = ((Method12407_a(P_0, 53) < 0.5) ? "spawn_n" : "spawn_s"),
			CarryingDevice = false,
			Buyer = type1340_h,
			PaysQris = Method12410_h(P_0),
			Seed = P_0
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	public Type1279_k Method12447_a(int P_0 = -1, int P_1 = -1, int P_2 = 0)
	{
		if (!DayActive || !TrxRoomInLine)
		{
			return null;
		}
		if (P_2 == 0)
		{
			P_2 = Method12442_J(90 + field12297_B);
		}
		return Method12446_A(P_2, P_0, P_1);
	}

	private string Method12448_A(Type1279_k P_0, string P_1)
	{
		P_0.LastLine = P_1;
		Type814_X.Method6295_A(P_0, P_1);
		return P_1;
	}

	private static string Method12449_A(Type1279_k P_0, string[] P_1, int P_2)
	{
		return Type870_c.Method6855_b(P_1[Math.Min(P_1.Length - 1, (int)(Method12407_a(P_0.Seed, P_2) * (double)P_1.Length))]);
	}

	private void Method12450_R(Type1279_k P_0)
	{
		Method12448_A(P_0, Method12415_A(P_0.Buyer, false, false));
	}

	private void Method12451_r(Type1279_k P_0)
	{
		Method12448_A(P_0, Method12449_A(P_0, Type1336_f.field13124_b, 56));
		State.Today.Lost++;
		Method12190_B(-1f);
		Type814_X.Method6302_A(Type870_c.Method6859_A("{0} mau isi paket data, tapi pergi karena terlalu lama menunggu!", P_0.NameText), ToastKind.Bad);
		Method12214_A(P_0, true);
	}

	public Type1334_e Method12452_S(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.DataBuyer || P_0.Buyer == null)
		{
			return null;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		bool trxAppOn = TrxAppOn;
		return new Type1334_e
		{
			field13109_A = P_0,
			field13110_A = P_0.Buyer,
			field13111_A = Method12415_A(P_0.Buyer, false),
			field13112_A = (P_0.PaysQris && trxAppOn),
			field13113_a = trxAppOn,
			field13114_A = (trxAppOn ? Method12416_A(P_0.Buyer) : null)
		};
	}

	public Type1335_F Method12453_A(Type1279_k P_0, int P_1, bool P_2 = false)
	{
		Type1335_F type1335_F = new Type1335_F();
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.DataBuyer || P_0.Buyer == null)
		{
			return type1335_F;
		}
		if (!TrxAppOn)
		{
			type1335_F.field13117_a = (type1335_F.field13116_A = true);
			type1335_F.field13120_a = Type870_c.Method6855_b("Tanya paket data, aplikasi mati selama listrik padam.");
			type1335_F.field13119_A = Method12448_A(P_0, Type870_c.Method6855_b("Wah, lagi mati lampu ya. Lain kali saja, Mas."));
			Method12422_Bg();
			Method12214_A(P_0);
			return type1335_F;
		}
		if (P_1 < 0)
		{
			type1335_F.field13116_A = true;
			type1335_F.field13119_A = Method12448_A(P_0, Method12449_A(P_0, Type1336_f.field13123_B, 57));
			Method12214_A(P_0);
			return type1335_F;
		}
		Type1345_j type1345_j = (type1335_F.field13115_A = Method12419_A(P_0.Buyer, P_1, P_0.Name, P_0.PaysQris, P_2));
		switch (type1345_j.field13164_A)
		{
		case TrxOutcome.Sold:
			type1335_F.field13116_A = true;
			type1335_F.field13120_a = (type1345_j.field13168_A ? Type870_c.Method6859_A("Ia memilih paket {0}: +{1}", Type870_c.Method6855_b(type1345_j.field13167_A.Name), Type1077_y.Method10139_A(type1345_j.field13167_A.Price)) : Type870_c.Method6859_A("Paket data +{0}", Type1077_y.Method10139_A(type1345_j.field13167_A.Price)));
			type1335_F.field13119_A = Method12448_A(P_0, type1345_j.field13168_A ? Type870_c.Method6859_A("Yang {0} saja, Mas. Terima kasih.", Type870_c.Method6855_b(type1345_j.field13167_A.Name)) : Method12449_A(P_0, Type1336_f.field13121_A, 58));
			Method12214_A(P_0, false, true);
			break;
		case TrxOutcome.TooBig:
			type1335_F.field13116_A = true;
			type1335_F.field13120_a = Type870_c.Method6855_b("Paket ditolak: kemahalan.");
			type1335_F.field13119_A = Method12448_A(P_0, Method12449_A(P_0, Type1336_f.field13122_a, 59));
			if (Diff.TrxTooBigRep > 0f)
			{
				float reputation = State.Reputation;
				Method12190_B(0f - Diff.TrxTooBigRep);
				type1335_F.field13118_A = State.Reputation - reputation;
			}
			Method12214_A(P_0);
			break;
		case TrxOutcome.NoSaldo:
			type1335_F.field13120_a = Type870_c.Method6855_b("Saldo kurang untuk paket itu.");
			break;
		}
		return type1335_F;
	}

	private void Method12454_s(Type1279_k P_0)
	{
		Type1334_e type1334_e = Method12452_S(P_0);
		if (type1334_e == null)
		{
			return;
		}
		if (!type1334_e.field13113_a)
		{
			Method12453_A(P_0, -1, true);
			return;
		}
		int num = Method12434_a(P_0.Buyer);
		if (num < 0)
		{
			int num2 = (Diff.TrxKasirMatch ? P_0.Buyer.Need : 0);
			Method12421_A(P_0.Name, 0, P_0.Buyer, num2, Type870_c.Method6860_d("Saldo habis"), true);
			Type814_X.Method6296_A("kasir", Type870_c.Method6860_d("Maaf, saldo paket datanya lagi habis."));
			if (Diff.TrxSaldoWarn)
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("Saldo paket data habis: {0} pulang tanpa paket.", P_0.NameText), ToastKind.Bad, "trx_saldo");
			}
			Method12448_A(P_0, Method12449_A(P_0, Type1336_f.field13123_B, 57));
			Method12214_A(P_0);
		}
		else if (Method12453_A(P_0, num, true).Sold)
		{
			Type814_X.Method6296_A("kasir", Type870_c.Method6860_d("Paketnya sudah masuk ya."));
		}
	}

	private List<Type1333_E> Method12455_Bj()
	{
		List<Type1333_E> list = new List<Type1333_E>();
		foreach (Type1279_k item in field12290_A)
		{
			bool flag = item.Purpose == VisitPurpose.DataBuyer && item.Buyer != null;
			if (flag)
			{
				VisitPhase phase = item.Phase;
				bool flag2 = (uint)(phase - 6) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				list.Add(new Type1333_E
				{
					Seed = item.Seed,
					Provider = item.Buyer.Provider,
					Need = item.Buyer.Need
				});
			}
		}
		return list;
	}

	private void Method12456_a(Type1331_D P_0)
	{
		field12334_A.Clear();
		if (field12333_h || P_0?.DataBuyers == null)
		{
			return;
		}
		float num = State.Minute + 4f;
		foreach (Type1333_E item in P_0.DataBuyers.Where((Type1333_E type1333_E) => type1333_E != null))
		{
			field12334_A.Add((item, num));
			num += 4f;
		}
	}

	private void Method12465_BK()
	{
		if ((!Type1045_v.Active || VlogInScenarios) && DayActive && !IsGameOver && !TourHold && !Preparing)
		{
			if (VlogS.RollDay != State.Day)
			{
				Method12467_BL();
			}
			Method12466_Bk();
		}
	}

	private void Method12466_Bk()
	{
		Type1352_M vlogS = VlogS;
		if (vlogS.RollDay == State.Day && vlogS.Kind != VlogKind.None && !vlogS.Done && State.Minute >= 840f)
		{
			if (vlogS.Kind == VlogKind.Scam)
			{
				if (Scammer == null)
				{
					if (State.Minute >= 980f)
					{
						vlogS.Done = true;
					}
					else if (ShopOpen && field12291_a.Count < 3)
					{
						Method12471_Bl();
					}
				}
			}
			else if (State.Minute >= 990f)
			{
				vlogS.Done = true;
				Type814_X.Method6302_A(Type870_c.Method6855_b("Wong Baim sudah pindah lokasi. Hari ini kamu tidak sempat menemuinya."), ToastKind.Info, "vlog");
			}
		}
		bool vlogHere = VlogHere;
		if (vlogHere != field12336_i)
		{
			field12336_i = vlogHere;
			if (vlogHere)
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b("Ada yang lagi ngevlog di depan toko. Orang-orang mulai berkerumun."), ToastKind.Info, "vlog");
			}
			Type814_X.Method6343_f();
		}
	}

	private void Method12467_BL()
	{
		Type1352_M vlogS = VlogS;
		vlogS.RollDay = State.Day;
		vlogS.Kind = VlogKind.None;
		vlogS.Done = false;
		VlogKind vlogKind = Method12468_A(State.Day, vlogS.Last1, vlogS.Last2);
		if (vlogKind != VlogKind.None)
		{
			Method12470_A(vlogKind);
		}
	}

	public VlogKind Method12468_A(int P_0, VlogKind P_1, VlogKind P_2)
	{
		return Method12469_A(State.Seed, P_0, P_1, P_2);
	}

	public static VlogKind Method12469_A(int P_0, int P_1, VlogKind P_2, VlogKind P_3)
	{
		if (P_1 < 3)
		{
			return VlogKind.None;
		}
		Random random = new Random(P_0 * 31 + P_1 * 104729 + 8807);
		if (random.NextDouble() >= 0.20000000298023224)
		{
			return VlogKind.None;
		}
		VlogKind vlogKind = ((random.Next(2) == 0) ? VlogKind.Scam : VlogKind.Real);
		if (P_2 == vlogKind && P_3 == vlogKind)
		{
			vlogKind = ((vlogKind != VlogKind.Scam) ? VlogKind.Scam : VlogKind.Real);
		}
		return vlogKind;
	}

	public void Method12470_A(VlogKind P_0)
	{
		Type1352_M vlogS = VlogS;
		vlogS.RollDay = State.Day;
		vlogS.Kind = P_0;
		vlogS.Done = false;
		if (P_0 != VlogKind.None)
		{
			vlogS.Last2 = vlogS.Last1;
			vlogS.Last1 = P_0;
			Type814_X.Method6302_A(Type870_c.Method6855_b("Kabarnya Wong Baim lagi ngevlog di daerah sini hari ini."), ToastKind.Info, "vlog");
		}
	}

	public Type1279_k Method12471_Bl()
	{
		Type1279_k type1279_k = new Type1279_k
		{
			Id = field12297_B++,
			Profile = new Type862_z
			{
				Id = 0,
				Name = "Mas Jeki",
				ArchetypeId = Type1082_a.field11275_B.Id
			},
			Purpose = VisitPurpose.Scammer,
			CarryingDevice = false,
			SpawnMarker = (((State.Seed + State.Day) % 2 == 0) ? "spawn_n" : "spawn_s")
		};
		Method12204_K(type1279_k);
		Method12207_L(type1279_k);
		return type1279_k;
	}

	private void Method12472_a(Type1279_k P_0, string P_1)
	{
		P_0.LastLine = P_1;
		Type814_X.Method6295_A(P_0, P_1);
	}

	private void Method12473_T(Type1279_k P_0)
	{
		Method12472_a(P_0, Type870_c.Method6855_b("Misi, Bos! Saya dari timnya Wong Baim."));
	}

	public bool Method12474_t(Type1279_k P_0)
	{
		if (P_0 == null || P_0 != CounterVisit || P_0.Purpose != VisitPurpose.Scammer)
		{
			return false;
		}
		if (P_0.Phase == VisitPhase.AtCounter)
		{
			Method12206_A(P_0, VisitPhase.BeingServed);
		}
		return true;
	}

	public long Method12475_U(Type1279_k P_0)
	{
		if (P_0 == null || P_0.Scam != ScamStage.Coax)
		{
			return 2000000L;
		}
		return 1000000L;
	}

	public bool Method12476_u(Type1279_k P_0)
	{
		return State.Money >= Method12475_U(P_0);
	}

	public string Method12477_V(Type1279_k P_0)
	{
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.Scammer)
		{
			return null;
		}
		string text;
		if (P_0.Scam == ScamStage.Offer)
		{
			P_0.Scam = ScamStage.Coax;
			text = Type870_c.Method6859_A("Waduh, sayang banget, Bos. Gini deh, khusus hari ini saya kasih {0} aja. Kuotanya tinggal dua, besok udah nggak bisa.", Type1077_y.Method10139_A(1000000L));
			Method12472_a(P_0, text);
			return text;
		}
		P_0.Scam = ScamStage.Refused;
		VlogS.Done = true;
		text = Type870_c.Method6855_b("Ya udah. Jangan nyesel ya, Bos.");
		Method12472_a(P_0, text);
		Method12214_A(P_0);
		return text;
	}

	public string Method12478_v(Type1279_k P_0)
	{
		if (P_0 == null || P_0.Phase != VisitPhase.BeingServed || P_0.Purpose != VisitPurpose.Scammer || !Method12476_u(P_0))
		{
			return null;
		}
		Type1352_M vlogS = VlogS;
		long num = Method12475_U(P_0);
		Method11704_A(num, Type870_c.Method6855_b("Biaya admin kode"));
		vlogS.FakeCode = Type872_D.Method6870_A(vlogS.Code);
		vlogS.ScamDay = State.Day;
		vlogS.ScamPaid += num;
		vlogS.Scammed++;
		vlogS.Done = true;
		P_0.Scam = ScamStage.Paid;
		string text = Type870_c.Method6859_A("Mantap, Bos! Ini kartunya, kodenya {0}. Aktif besok pagi ya.", vlogS.FakeCode);
		Method12472_a(P_0, text);
		Method12214_A(P_0, false, true);
		return text;
	}

	private void Method12479_W(Type1279_k P_0)
	{
		VlogS.Done = true;
		Method12472_a(P_0, Type870_c.Method6855_b("Sibuk amat. Ya udah, saya ke toko sebelah aja."));
		Method12214_A(P_0);
	}

	private void Method12480_BM()
	{
		Type1352_M field12417_A = VlogS;
		if (field12417_A.ScamDay > 0 && State.Day > field12417_A.ScamDay)
		{
			long scamPaid = field12417_A.ScamPaid;
			Type1276_K type1276_K = new Type1276_K();
			type1276_K.field12662_A = "vlog_scam";
			type1276_K.field12663_a = Type870_c.Method6855_b("KABAR HARI INI");
			type1276_K.field12664_B = Type870_c.Method6855_b("Anda Kena Tipu");
			type1276_K.field12667_A = true;
			type1276_K.field12666_A = Type1472_V.Kind.Warning;
			type1276_K.field12671_c = "res://assets/models/chars/char_oknum.glb";
			type1276_K.field12672_D = "Mas Jeki";
			type1276_K.field12665_b = Type870_c.Method6859_A("Kode dari orang kemarin ternyata [b]palsu[/b]. Pagi ini akun resmi Wong Baim menulis:\n\n\"Hati-hati, guys. Tim gue [b]nggak pernah minta uang sepeser pun[/b]. Kode dari kami gratis, dan cuma gue sendiri yang kasih.\"\n\nUang {0} tidak kembali. Orangnya sudah tidak bisa dihubungi.", Type1077_y.Method10139_A(scamPaid));
			Type1276_K type1276_K2 = type1276_K;
			type1276_K2.Method12849_A(Type870_c.Method6855_b("Mengerti"), delegate
			{
				field12417_A.ScamDay = 0;
				field12417_A.ScamPaid = 0L;
				field12417_A.FakeCode = "";
				return (string)null;
			});
			Method11699_A(type1276_K2);
		}
	}

	public VlogGift Method12481_Bm()
	{
		if (!VlogHere)
		{
			return VlogGift.Gone;
		}
		Type1352_M vlogS = VlogS;
		if (HasSobatPlaque)
		{
			return VlogGift.Friend;
		}
		if (HasVlogCode)
		{
			return VlogGift.Kept;
		}
		vlogS.Code = Type872_D.Method6870_A(vlogS.FakeCode);
		return VlogGift.Code;
	}

	public void Method12482_BN()
	{
		if (VlogHere)
		{
			Type1352_M vlogS = VlogS;
			vlogS.Met++;
			vlogS.Done = true;
			Method12466_Bk();
			if (HasVlogCode)
			{
				Type814_X.Method6302_A(LetterActive ? Type870_c.Method6855_b("Kartu kode dari Wong Baim sudah di tangan. Buka surat lewat menu Jeda dan tukarkan.") : Type870_c.Method6855_b("Kartu kode dari Wong Baim sudah di tangan. Simpan sampai kurir membawa surat."), ToastKind.Good, "vlog");
			}
		}
	}

	public string Method12483_Bn()
	{
		return VlogS.Code = Type872_D.Method6870_A(VlogS.FakeCode);
	}

	[CompilerGenerated]
	private bool Method12485_J(Type1198_z P_0)
	{
		Type1201_B type1201_B = Method12319_b(P_0);
		if (type1201_B != null && type1201_B.Course != null)
		{
			return type1201_B.CourseDay == State.Day + 1;
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12486_a(Type1213_E P_0)
	{
		return P_0.AskDay == State.Day;
	}

	[CompilerGenerated]
	private bool Method12487_A(Type1212_d P_0)
	{
		return P_0.Day == State.Day;
	}

	[CompilerGenerated]
	private string Method12488_BO()
	{
		Method11703_g("debt_letter");
		return null;
	}

	[CompilerGenerated]
	private string Method12489_Bo()
	{
		Method11703_g("debt_cleared");
		return null;
	}

	[CompilerGenerated]
	private string Method12490_BP()
	{
		Method11703_g("rival_banner");
		return null;
	}

	[CompilerGenerated]
	private string Method12491_Bp()
	{
		Method11703_g("rival_open");
		return null;
	}

	[CompilerGenerated]
	private void Method12492_A(string P_0, float P_1, bool P_2, ref Type1231_G P_3)
	{
		if (P_2 && P_0 != Prop2120_C.LastEventId)
		{
			P_3.field12423_A.Add((P_0, P_1));
		}
	}

	[CompilerGenerated]
	private string Method12493_a(int P_0, string P_1)
	{
		Prop2120_C.EventChoice = P_0;
		return P_1;
	}

	[CompilerGenerated]
	private string Method12494_BQ()
	{
		Prop2120_C.Shuttle = true;
		Method11704_A(50000L, Type870_c.Method6855_b("Ojek antar-jemput"));
		return Method12493_a(0, Type870_c.Method6855_b("Kang ojek siap di depan. Barang rusak dijemput ke rumah, hujan bukan halangan."));
	}

	[CompilerGenerated]
	private string Method12495_Bq()
	{
		return Method12493_a(1, Type870_c.Method6855_b("Kamu menyeduh kopi dan menunggu. Siapa tahu ada yang nekat datang."));
	}

	[CompilerGenerated]
	private string Method12496_BR()
	{
		Prop2120_C.Genset = true;
		Method11704_A(75000L, Type870_c.Method6855_b("Sewa genset"));
		return Method12493_a(0, Type870_c.Method6855_b("Genset pinjaman menderu di teras. Berisik, tapi solder tetap panas."));
	}

	[CompilerGenerated]
	private string Method12497_Br()
	{
		return Method12493_a(1, Type870_c.Method6855_b("Kamu menyiapkan servisan yang tidak butuh listrik untuk jam padam nanti."));
	}

	[CompilerGenerated]
	private string Method12498_BS()
	{
		return Method12493_a(0, null);
	}

	[CompilerGenerated]
	private string Method12499_Bs()
	{
		Prop2120_C.PremanNextDay = State.Day + 6;
		if (Method11701_c(22).NextDouble() < 0.44999998807907104)
		{
			Prop2120_C.Damage = true;
			Method11704_A(120000L, Type870_c.Method6855_b("Perbaikan papan nama"));
			return Method12493_a(1, Type870_c.Method6859_A("Dia pergi sambil menendang papan nama sampai penyok. Memperbaikinya {0}, dan seharian orang ragu mampir.", Type1077_y.Method10139_A(120000L)));
		}
		Method12190_B(1f);
		return Method12493_a(1, Type870_c.Method6855_b("Dia menatapmu lama, lalu pergi sambil menggerutu. Tetangga yang melihat mengacungkan jempol."));
	}

	[CompilerGenerated]
	private string Method12500_BT()
	{
		Prop2120_C.PremanGone = true;
		Method12190_B(1f);
		return Method12493_a(2, Type870_c.Method6855_b("Pak RT datang bersama dua hansip. \"Sudah, Jago. Bubar! Jangan ganggu warga saya lagi.\" Sejak hari itu Bang Jago tidak pernah muncul lagi."));
	}

	[CompilerGenerated]
	private bool Method12501_j(Type1198_z P_0)
	{
		string text;
		if (Method12338_G(P_0))
		{
			return Method12333_A(P_0, out text);
		}
		return false;
	}

	[CompilerGenerated]
	private string Method12502_Bt()
	{
		return Method12493_a(0, null);
	}

	[CompilerGenerated]
	private string Method12503_BU()
	{
		return Method12493_a(0, null);
	}

	[CompilerGenerated]
	private string Method12504_Bu()
	{
		State.Method6805_A("kasir_rules_card");
		return null;
	}

	[CompilerGenerated]
	private bool Method12505_K(Type1198_z P_0)
	{
		Type1201_B type1201_B = Method12319_b(P_0);
		if (type1201_B != null && type1201_B.Course != null)
		{
			return type1201_B.CourseDay == State.Day + 1;
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12506_A(Type1113_K P_0)
	{
		return Method11848_L(P_0.Id) == null;
	}

	[CompilerGenerated]
	private bool Method12507_a(Type1113_K P_0)
	{
		return P_0.Id == Kb.LastWho;
	}

	[CompilerGenerated]
	private bool Method12508_A(Type1300_R P_0)
	{
		return P_0.DueDay <= State.Day;
	}

	[CompilerGenerated]
	private bool Method12509_B(Type1113_K P_0)
	{
		return Method11848_L(P_0.Id) == null;
	}

	[CompilerGenerated]
	private bool Method12510_b(Type1113_K P_0)
	{
		return P_0.Id == Kb.LastWho;
	}

	[CompilerGenerated]
	private bool Method12511_C(Type1113_K P_0)
	{
		return P_0.Id == Kb.NextWho;
	}

	[CompilerGenerated]
	private string Method12512_BV()
	{
		Method11865_s();
		return null;
	}

	[CompilerGenerated]
	private string Method12513_Bv()
	{
		Method11866_T();
		return null;
	}

	[CompilerGenerated]
	private string Method12514_BW()
	{
		State.Method6805_A("klub_news");
		return null;
	}

	[CompilerGenerated]
	private string Method12515_Bw()
	{
		State.Method6805_A("loft_news");
		return null;
	}

	[CompilerGenerated]
	private bool Method12516_A(Type1310_u P_0)
	{
		return P_0.Day <= State.Day;
	}

	[CompilerGenerated]
	private string Method12517_BX()
	{
		State.Method6805_A("resto_news");
		return null;
	}

	[CompilerGenerated]
	private bool Method12518_a(Type1185_x P_0)
	{
		if (P_0.Power)
		{
			return Tr.Off.Contains(P_0.Node);
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12519_B(Type1185_x P_0)
	{
		if (P_0.Legs > 0)
		{
			return Tr.Loose.Contains(P_0.Node);
		}
		return false;
	}

	[CompilerGenerated]
	private static string Method12520_A(string P_0, ref Type1253_R P_1)
	{
		if (!P_1.field12463_A)
		{
			return Type870_c.Method6855_b(P_0);
		}
		return P_0;
	}

	[CompilerGenerated]
	private static string Method12521_A(string P_0, object[] args, ref Type1253_R P_2)
	{
		return string.Format(CultureInfo.InvariantCulture, Method12520_A(P_0, ref P_2), args);
	}

	[CompilerGenerated]
	private bool Method12522_A(Type865_a P_0)
	{
		Type863_A type863_A = State.Method6806_a(P_0.TicketNo);
		if (type863_A != null)
		{
			Type1316_w pc = type863_A.Pc;
			if (pc != null && pc.Own)
			{
				Type862_z customer = type863_A.Customer;
				if (customer != null)
				{
					return customer.ArchetypeId == null;
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private string Method12523_Bx()
	{
		State.Method6805_A("lapakpos_news");
		State.Method6805_A("lapakpos_news_arrow");
		return null;
	}

	[CompilerGenerated]
	private bool Method12524_A(Type1091_D P_0)
	{
		return Method12378_aN(P_0.Id);
	}

	[CompilerGenerated]
	private bool Method12525_a(Type1091_D P_0)
	{
		if (Method12105_Y(P_0.Id) > 0)
		{
			return Method12378_aN(P_0.Id);
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12526_B(Type1091_D P_0)
	{
		if (State.Method6802_A(P_0.Id) > 0)
		{
			return !Method12378_aN(P_0.Id);
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12527_j(int P_0)
	{
		if (Method12357_g(P_0))
		{
			return !field12292_A[P_0];
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12528_x(Type863_A P_0)
	{
		TicketState state = P_0.State;
		if ((uint)(state - 1) <= 1u)
		{
			return Method12058_G(P_0);
		}
		return false;
	}

	[CompilerGenerated]
	private string Method12529_an(string P_0)
	{
		return Type870_c.Method6859_A("Sudah lembur {0} hari berturut-turut, minta pulang.", Method12277_ai(P_0));
	}

	[CompilerGenerated]
	private string Method12530_aO(string P_0)
	{
		if (!Method11633_c(P_0))
		{
			return Type870_c.Method6855_b("Tidak masuk hari ini.");
		}
		return Type870_c.Method6855_b("Cuti hari ini.");
	}

	[CompilerGenerated]
	private bool Method12531_BY()
	{
		return Type1202_b.field12087_A.Any((Type1198_z P_0) => Method12268_A(P_0) && Method12382_i(P_0) != null);
	}

	[CompilerGenerated]
	private bool Method12532_k(Type1198_z P_0)
	{
		if (Method12268_A(P_0))
		{
			return Method12382_i(P_0) != null;
		}
		return false;
	}

	[CompilerGenerated]
	private void Method12533_ao(string P_0)
	{
		Ot.Streak[P_0] = Method12277_ai(P_0) + 1;
		Ot.LastDay[P_0] = State.Day;
	}

	[CompilerGenerated]
	private bool Method12534_Y(Type863_A P_0)
	{
		if (P_0.State == TicketState.InRepair)
		{
			return !Method12383_t(P_0);
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method12535_a(Type1346_K P_0)
	{
		return P_0.Day < State.Day - 1;
	}

	[CompilerGenerated]
	private bool Method12536_B(Type1346_K P_0)
	{
		return P_0.Day < State.Day - 1;
	}
}
