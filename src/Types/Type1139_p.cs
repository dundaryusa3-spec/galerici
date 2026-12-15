using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;
using ServisJaya;

namespace Recovered_b;

public static class Type1139_p
{

	public static float Method10917_A(IReadOnlyDictionary<string, string> P_0, List<Type1128_n> P_1 = null)
	{
		Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Cpu);
		if (type1151_q == null)
		{
			return 0f;
		}
		if (P_1 == null)
		{
			P_1 = Type1133_o.Method10902_A(P_0);
		}
		float num = type1151_q.Score;
		if (P_1.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "vrm"))
		{
			num *= 0.85f;
		}
		if (P_1.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "hot"))
		{
			num *= 0.9f;
		}
		if (P_1.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "airflow"))
		{
			num *= 0.96f;
		}
		return num;
	}

	public static float Method10918_a(IReadOnlyDictionary<string, string> P_0, List<Type1128_n> P_1 = null)
	{
		Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Gpu);
		if (P_1 == null)
		{
			P_1 = Type1133_o.Method10902_A(P_0);
		}
		if (type1151_q != null)
		{
			return (float)type1151_q.Score * (P_1.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "airflow") ? 0.96f : 1f);
		}
		float num = P_0.Method10881_A(PcSlot.Cpu)?.Igpu ?? 0;
		if (P_1.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "single"))
		{
			num *= 0.75f;
		}
		return num;
	}

	public static int Method10919_A(IReadOnlyDictionary<string, string> P_0)
	{
		return P_0.Method10881_A(PcSlot.Ram)?.Gb ?? 0;
	}

	public static int Method10920_a(IReadOnlyDictionary<string, string> P_0)
	{
		return P_0.Method10885_B().Sum((Type1151_q type1151_q) => type1151_q.Gb);
	}

	public static bool Method10921_B(IReadOnlyDictionary<string, string> P_0)
	{
		return P_0.Method10885_B().Any((Type1151_q type1151_q) => type1151_q.IsSsd);
	}

	public static Type1138_P Method10922_A(IReadOnlyDictionary<string, string> P_0, Type1156_r P_1, bool P_2 = false)
	{
		Type1138_P type1138_P = new Type1138_P
		{
			field11686_A = P_1
		};
		if (P_1 == null)
		{
			return type1138_P;
		}
		List<Type1128_n> list = (P_2 ? new List<Type1128_n>() : Type1133_o.Method10902_A(P_0));
		float num = Method10917_A(P_0, list);
		float num2 = Method10918_a(P_0, list);
		int num3 = Method10919_A(P_0);
		int num4 = Method10920_a(P_0);
		bool flag = Method10921_B(P_0);
		bool flag2 = !P_1.Encoder || (P_0.Method10881_A(PcSlot.Gpu)?.Encoder ?? false);
		if (list.Any((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block))
		{
			type1138_P.field11688_a = 0;
			type1138_P.field11689_A = 0.1f;
			type1138_P.field11690_A = Type870_c.Method6855_b("Tidak menyala");
			type1138_P.field11691_a = list.First((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block).field11668_B;
			return type1138_P;
		}
		if (P_1.Game)
		{
			float num5 = 60f * MathF.Min(num / (float)Math.Max(1, P_1.CpuRec), num2 / (float)Math.Max(1, P_1.GpuRec));
			if (num3 < P_1.RamMin)
			{
				num5 *= 0.5f;
				type1138_P.field11691_a = Type870_c.Method6859_A("RAM kurang: {0} GB, minimal {1} GB", num3, P_1.RamMin);
			}
			else if (num3 < P_1.RamRec)
			{
				num5 *= 0.85f;
				type1138_P.field11691_a = Type870_c.Method6859_A("RAM pas-pasan: {0} GB, sebaiknya {1} GB", num3, P_1.RamRec);
			}
			if (list.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "single"))
			{
				num5 *= 0.9f;
			}
			if (list.Any((Type1128_n type1128_n) => type1128_n.field11663_A == "ramspeed"))
			{
				num5 *= 0.98f;
			}
			type1138_P.field11687_A = (int)MathF.Round(Math.Clamp(num5, 1f, 240f));
			type1138_P.field11688_a = ((type1138_P.field11687_A >= 60) ? 2 : ((type1138_P.field11687_A >= 30) ? 1 : 0));
			type1138_P.field11689_A = ((type1138_P.field11687_A >= 60) ? 1f : ((type1138_P.field11687_A >= 30) ? (0.6f + 0.4f * (float)(type1138_P.field11687_A - 30) / 30f) : MathF.Max(0.2f, 0.6f * (float)type1138_P.field11687_A / 30f)));
			type1138_P.field11690_A = type1138_P.field11687_A + " FPS";
			if (type1138_P.field11691_a == null && type1138_P.field11688_a < 2)
			{
				type1138_P.field11691_a = ((num / (float)Math.Max(1, P_1.CpuRec) < num2 / (float)Math.Max(1, P_1.GpuRec)) ? Type870_c.Method6859_A("CPU yang menahan (skor {0:0}, untuk 60 FPS butuh {1})", num, P_1.CpuRec) : Type870_c.Method6859_A("Grafis yang menahan (skor {0:0}, untuk 60 FPS butuh {1})", num2, P_1.GpuRec));
			}
		}
		else
		{
			bool flag3 = num >= (float)P_1.CpuRec && num2 >= (float)P_1.GpuRec && num3 >= P_1.RamRec;
			bool flag4 = num >= (float)P_1.CpuMin && num2 >= (float)P_1.GpuMin && num3 >= P_1.RamMin;
			type1138_P.field11688_a = (flag3 ? 2 : (flag4 ? 1 : 0));
			if (!flag4)
			{
				type1138_P.field11691_a = ((num < (float)P_1.CpuMin) ? Type870_c.Method6859_A("CPU kurang (skor {0:0}, minimal {1})", num, P_1.CpuMin) : ((num2 < (float)P_1.GpuMin) ? Type870_c.Method6859_A("Grafis kurang (skor {0:0}, minimal {1})", num2, P_1.GpuMin) : Type870_c.Method6859_A("RAM kurang: {0} GB, minimal {1} GB", num3, P_1.RamMin)));
			}
			else if (!flag3)
			{
				type1138_P.field11691_a = ((num < (float)P_1.CpuRec) ? Type870_c.Method6859_A("CPU pas-pasan (skor {0:0}, sebaiknya {1})", num, P_1.CpuRec) : ((num2 < (float)P_1.GpuRec) ? Type870_c.Method6859_A("Grafis pas-pasan (skor {0:0}, sebaiknya {1})", num2, P_1.GpuRec) : Type870_c.Method6859_A("RAM pas-pasan: {0} GB, sebaiknya {1} GB", num3, P_1.RamRec)));
			}
		}
		if (num4 < P_1.GbMin)
		{
			type1138_P.field11688_a = Math.Min(type1138_P.field11688_a, 1);
			type1138_P.field11691_a = Type870_c.Method6859_A("Penyimpanan kurang: {0} GB, butuh {1} GB", num4, P_1.GbMin);
			if (num4 < P_1.GbMin / 2)
			{
				type1138_P.field11688_a = 0;
			}
		}
		if (P_1.Ssd && !flag)
		{
			type1138_P.field11688_a = Math.Min(type1138_P.field11688_a, 1);
			Type1138_P type1138_P2 = type1138_P;
			if (type1138_P2.field11691_a == null)
			{
				type1138_P2.field11691_a = Type870_c.Method6855_b("Butuh SSD: di harddisk terasa lambat");
			}
		}
		if (!flag2)
		{
			type1138_P.field11688_a = Math.Min(type1138_P.field11688_a, 1);
			Type1138_P type1138_P2 = type1138_P;
			if (type1138_P2.field11691_a == null)
			{
				type1138_P2.field11691_a = Type870_c.Method6855_b("Tanpa encoder Nvidea: siaran membebani CPU");
			}
		}
		if (!P_1.Game)
		{
			type1138_P.field11689_A = ((type1138_P.field11688_a == 2) ? 1f : ((type1138_P.field11688_a == 1) ? 0.65f : 0.2f));
			type1138_P.field11690_A = ((type1138_P.field11688_a == 2) ? Type870_c.Method6855_b("Lancar") : ((type1138_P.field11688_a == 1) ? Type870_c.Method6855_b("Bisa, agak lambat") : Type870_c.Method6855_b("Tidak kuat")));
		}
		else
		{
			if (type1138_P.field11688_a == 1)
			{
				type1138_P.field11689_A = MathF.Min(type1138_P.field11689_A, 0.8f);
			}
			if (type1138_P.field11688_a == 0)
			{
				type1138_P.field11689_A = MathF.Min(type1138_P.field11689_A, 0.3f);
			}
		}
		return type1138_P;
	}

	public static float Method10923_A(IReadOnlyDictionary<string, string> P_0, IEnumerable<Type1156_r> P_1)
	{
		List<Type1156_r> list = P_1?.Where((Type1156_r type1156_r) => type1156_r != null).ToList() ?? new List<Type1156_r>();
		List<Type1128_n> source = Type1133_o.Method10902_A(P_0);
		if (source.Any((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block))
		{
			return 0.1f;
		}
		if (list.Count == 0)
		{
			return Math.Clamp(1f - 0.08f * (float)source.Count((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Warn), 0.5f, 1f);
		}
		return list.Min((Type1156_r type1156_r) => Method10922_A(P_0, type1156_r).field11689_A);
	}
}
