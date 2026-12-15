using System.Collections.Generic;
using Recovered_B;
using Recovered_b;
using ServisJaya;

namespace Recovered_C;

public static class Type1322_y
{
	private static readonly string field13057_A = Type870_c.Method6860_d("[Klik] tuas soket, [Seret] CPU ke soket (ia berputar sendiri sampai pas), lalu [Klik] tuasnya lagi untuk mengunci.");

	private static readonly string field13058_a = Type870_c.Method6860_d("[Seret] ke slot yang ditunjuk panah dan lepaskan, lalu [Tekan] sekali sampai berbunyi KLIK.");

	public static readonly Type1087_B[] field13059_A = Method13286_a(true);

	private static Type1087_B Method13279_A(bool P_0)
	{
		return new Type1087_B
		{
			Kind = StepKind.Screws,
			Tool = "obeng",
			Count = 4,
			Closing = P_0,
			Target = "CoverScrew",
			Weight = (P_0 ? 0.5f : 0.6f),
			Title = (P_0 ? Type870_c.Method6860_d("Pasang Panel Samping") : Type870_c.Method6860_d("Buka Panel Samping")),
			Instruction = (P_0 ? Type870_c.Method6860_d("[Tekan] tiap lubang sekrup: obeng memutarnya sampai kencang.") : Type870_c.Method6860_d("[Tekan] tiap sekrup panel: obeng memutarnya sampai lepas."))
		};
	}

	private static Type1087_B Method13280_A()
	{
		return new Type1087_B
		{
			Kind = StepKind.PcMount,
			Tool = "obeng",
			Target = "Board",
			Count = 4,
			Weight = 0.8f,
			Title = Type870_c.Method6860_d("Pasang Motherboard"),
			Instruction = Type870_c.Method6860_d("[Tekan] tiap lubang sekrup papan: obeng memutarnya sampai kencang.")
		};
	}

	private static Type1087_B Method13281_A(string P_0, string P_1, string P_2, float P_3 = 1f)
	{
		return new Type1087_B
		{
			Kind = StepKind.PcPlace,
			Tool = null,
			Target = P_0,
			Weight = P_3,
			Title = P_1,
			Instruction = P_2
		};
	}

	private static Type1087_B Method13282_a()
	{
		return new Type1087_B
		{
			Kind = StepKind.PcMount,
			Tool = "rakit",
			Target = "Cooler",
			Count = 4,
			Weight = 1.1f,
			Title = Type870_c.Method6860_d("Pasta Termal & Pendingin"),
			Instruction = Type870_c.Method6860_d("Pilih pola pasta, [Seret] suntikan mengikuti garis titik-titiknya, lalu [Tekan] sekrup pendingin yang ditunjuk panah.")
		};
	}

	private static Type1087_B Method13283_B()
	{
		return new Type1087_B
		{
			Kind = StepKind.PcCable,
			Tool = null,
			Weight = 1.2f,
			Title = Type870_c.Method6860_d("Pasang PSU & Kabel"),
			Instruction = Type870_c.Method6860_d("[Seret] tiap konektor ke port yang dilingkari: port itu menariknya masuk.")
		};
	}

	private static Type1087_B Method13284_b()
	{
		return new Type1087_B
		{
			Kind = StepKind.PcTest,
			Tool = null,
			Weight = 2f,
			Title = Type870_c.Method6860_d("Tes Nyala"),
			Instruction = Type870_c.Method6860_d("[Klik] tombol power di panel depan, lalu baca hasilnya di monitor tes.")
		};
	}

	public static Type1087_B[] Method13285_A(IReadOnlyDictionary<string, string> P_0)
	{
		return Method13286_a(P_0.Method10881_A(PcSlot.Gpu) != null);
	}

	private static Type1087_B[] Method13286_a(bool P_0)
	{
		List<Type1087_B> list = new List<Type1087_B>
		{
			Method13279_A(false),
			Method13280_A(),
			Method13281_A("Cpu", Type870_c.Method6860_d("Pasang CPU"), field13057_A, 1.2f),
			Method13282_a(),
			Method13281_A("Ram", Type870_c.Method6860_d("Pasang RAM"), field13058_a),
			Method13281_A("Storage", Type870_c.Method6860_d("Pasang Penyimpanan"), field13058_a, 0.8f)
		};
		if (P_0)
		{
			list.Add(Method13281_A("Gpu", Type870_c.Method6860_d("Pasang Kartu Grafis"), field13058_a));
		}
		list.Add(Method13283_B());
		list.Add(Method13284_b());
		list.Add(Method13279_A(true));
		return list.ToArray();
	}

	public static int Method13287_A(Type1087_B[] P_0, PcSlot P_1)
	{
		string text;
		switch (P_1)
		{
		case PcSlot.Mobo:
		case PcSlot.Case:
			text = "Board";
			break;
		case PcSlot.Cpu:
			text = "Cpu";
			break;
		case PcSlot.Cooler:
			text = "Cooler";
			break;
		case PcSlot.Ram:
			text = "Ram";
			break;
		case PcSlot.Storage:
		case PcSlot.Storage2:
			text = "Storage";
			break;
		case PcSlot.Gpu:
			text = "Gpu";
			break;
		default:
			text = null;
			break;
		}
		string text2 = text;
		for (int i = 0; i < P_0.Length; i++)
		{
			if (text2 != null && P_0[i].Target == text2)
			{
				return i;
			}
			if (text2 == null && P_0[i].Kind == StepKind.PcCable)
			{
				return i;
			}
		}
		return 0;
	}

	public static int Method13288_A(Type1087_B[] P_0, string P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			Type1087_B type1087_B = P_0[i];
			if (type1087_B.Target == P_1)
			{
				return i;
			}
			if (P_1 == "Cable" && type1087_B.Kind == StepKind.PcCable)
			{
				return i;
			}
			if (P_1 == "Test" && type1087_B.Kind == StepKind.PcTest)
			{
				return i;
			}
		}
		return -1;
	}
}
