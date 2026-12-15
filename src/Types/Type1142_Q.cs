using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ServisJaya;

namespace Recovered_b;

public static class Type1142_Q
{

	public static string Method10942_A(Dictionary<string, string> P_0, PcSlot P_1, Func<Type1151_q, long> P_2 = null)
	{
		if (P_2 == null)
		{
			P_2 = (Type1151_q type1151_q2) => type1151_q2.Price;
		}
		string result = null;
		long num = long.MaxValue;
		foreach (Type1151_q item in Type1152_R.Method11067_A(P_1))
		{
			if (P_1 == PcSlot.Psu && item.RealWatt > 0)
			{
				continue;
			}
			if (P_1 == PcSlot.Cooler && item.Id == "cool_box")
			{
				Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Cpu);
				if (type1151_q == null || type1151_q.BoxCooler == 0)
				{
					continue;
				}
			}
			List<Type1128_n> source = Type1133_o.Method10904_A(P_0, P_1, item.Id);
			if (!source.Any((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block) && !source.Any(delegate(Type1128_n type1128_n)
			{
				switch (type1128_n.field11663_A)
				{
				case "headroom":
				case "hot":
				case "abal":
				case "airflow":
					return true;
				default:
					return false;
				}
			}))
			{
				long num2 = P_2(item);
				if (num2 < num)
				{
					result = item.Id;
					num = num2;
				}
			}
		}
		return result;
	}

	public static void Method10943_A(Dictionary<string, string> P_0, IReadOnlyCollection<PcSlot> P_1, Func<Type1151_q, long> P_2 = null)
	{
		if (P_0.Method10881_A(PcSlot.Mobo) == null || P_0.Method10881_A(PcSlot.Cpu) == null)
		{
			return;
		}
		PcSlot[] array = new PcSlot[4]
		{
			PcSlot.Cooler,
			PcSlot.Case,
			PcSlot.Fan,
			PcSlot.Psu
		};
		foreach (PcSlot pcSlot in array)
		{
			if (!P_1.Contains(pcSlot))
			{
				if (pcSlot == PcSlot.Fan)
				{
					Type1151_q type1151_q = P_0.Method10881_A(PcSlot.Case);
					P_0.Method10882_A(pcSlot, (type1151_q != null && type1151_q.Fans == 0) ? "fan_1" : null);
				}
				else
				{
					P_0.Method10882_A(pcSlot, null);
					P_0.Method10882_A(pcSlot, Method10942_A(P_0, pcSlot, P_2));
				}
			}
		}
	}

	public static long Method10944_A(IReadOnlyDictionary<string, string> P_0, Func<Type1151_q, long> P_1 = null)
	{
		if (P_1 == null)
		{
			P_1 = (Type1151_q type1151_q) => type1151_q.Price;
		}
		return P_0.Method10883_A().Sum(P_1);
	}

	public static Dictionary<string, string> Method10945_A(IReadOnlyList<Type1156_r> P_0, long P_1, string P_2 = null, Func<Type1151_q, long> P_3 = null)
	{
		if (P_3 == null)
		{
			P_3 = (Type1151_q type1151_q2) => type1151_q2.Price;
		}
		if (P_0 == null || P_0.Count == 0)
		{
			return null;
		}
		Dictionary<string, string> dictionary = null;
		(float, int, long) tuple = (-1f, 0, 0L);
		int num = P_0.Max((Type1156_r type1156_r) => type1156_r.MinCpu);
		int field11725_a = P_0.Max((Type1156_r type1156_r) => type1156_r.MinGpu);
		int field11726_B = P_0.Max((Type1156_r type1156_r) => type1156_r.RamMin);
		int field11724_A = P_0.Max((Type1156_r type1156_r) => type1156_r.GbMin);
		foreach (Type1151_q item in Type1152_R.Method11067_A(PcSlot.Cpu))
		{
			if (item.Score < num || (P_2 != null && item.Brand != P_2))
			{
				continue;
			}
			foreach (Type1151_q field11729_A in Type1152_R.Method11067_A(PcSlot.Mobo))
			{
				if (field11729_A.Socket != item.Socket)
				{
					continue;
				}
				Type1151_q type1151_q = (from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Storage)
					where type1151_q2.Gb >= field11724_A && type1151_q2.IsSsd
					select type1151_q2).OrderBy(P_3).FirstOrDefault();
				if (type1151_q == null)
				{
					continue;
				}
				List<Type1151_q> list = new List<Type1151_q>();
				if (item.Igpu > 0 && item.Igpu >= field11725_a)
				{
					list.Add(null);
				}
				list.AddRange(from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Gpu)
					where type1151_q2.Score >= field11725_a
					select type1151_q2);
				foreach (Type1151_q item2 in from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Ram)
					where type1151_q2.RamType == field11729_A.RamType && type1151_q2.Gb >= field11726_B
					select type1151_q2)
				{
					foreach (Type1151_q item3 in list)
					{
						Dictionary<string, string> field11732_A = new Dictionary<string, string>();
						field11732_A.Method10882_A(PcSlot.Mobo, field11729_A.Id);
						field11732_A.Method10882_A(PcSlot.Cpu, item.Id);
						field11732_A.Method10882_A(PcSlot.Ram, item2.Id);
						field11732_A.Method10882_A(PcSlot.Storage, type1151_q.Id);
						if (item3 != null)
						{
							field11732_A.Method10882_A(PcSlot.Gpu, item3.Id);
						}
						Method10943_A(field11732_A, (IReadOnlyCollection<PcSlot>)(object)Array.Empty<PcSlot>(), P_3);
						long num2 = Method10944_A(field11732_A, P_3);
						if (num2 > P_1 || Type1133_o.Method10905_a(field11732_A).Count > 0)
						{
							continue;
						}
						List<Type1128_n> source = Type1133_o.Method10902_A(field11732_A);
						if (!source.Any((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Block) && !P_0.Any((Type1156_r type1156_r) => Type1139_p.Method10922_A(field11732_A, type1156_r).field11688_a < 1))
						{
							(float, int, long) tuple2 = (Type1139_p.Method10923_A(field11732_A, P_0), source.Count((Type1128_n type1128_n) => type1128_n.field11664_A == PcSeverity.Warn), num2);
							if (dictionary == null || tuple2.Item1 > tuple.Item1 + 0.001f || (Math.Abs(tuple2.Item1 - tuple.Item1) <= 0.001f && (tuple2.Item2 < tuple.Item2 || (tuple2.Item2 == tuple.Item2 && num2 < tuple.Item3))))
							{
								dictionary = field11732_A;
								tuple = tuple2;
							}
						}
					}
				}
			}
		}
		return dictionary;
	}

	public static Dictionary<string, string> Method10946_A(IReadOnlyList<Type1156_r> P_0, bool P_1, string P_2 = null, Func<Type1151_q, long> P_3 = null)
	{
		if (P_3 == null)
		{
			P_3 = (Type1151_q type1151_q2) => type1151_q2.Price;
		}
		if (P_0 == null || P_0.Count == 0)
		{
			return null;
		}
		int num = P_0.Max((Type1156_r type1156_r) => (!P_1) ? type1156_r.MinCpu : type1156_r.CpuRec);
		int field11737_B = P_0.Max((Type1156_r type1156_r) => (!P_1) ? type1156_r.MinGpu : type1156_r.GpuRec);
		int field11736_a = P_0.Max((Type1156_r type1156_r) => (!P_1) ? type1156_r.RamMin : type1156_r.RamRec);
		int field11734_A = P_0.Max((Type1156_r type1156_r) => type1156_r.GbMin);
		bool field11735_a = P_0.Any((Type1156_r type1156_r) => type1156_r.Ssd) || P_1;
		bool field11738_B = P_1 && P_0.Any((Type1156_r type1156_r) => type1156_r.Encoder);
		Dictionary<string, string> result = null;
		long num2 = long.MaxValue;
		foreach (Type1151_q item in Type1152_R.Method11067_A(PcSlot.Cpu))
		{
			if (item.Score < num || (P_2 != null && item.Brand != P_2))
			{
				continue;
			}
			foreach (Type1151_q field11741_A in Type1152_R.Method11067_A(PcSlot.Mobo))
			{
				if (field11741_A.Socket != item.Socket || field11741_A.Vrm < item.Vrm)
				{
					continue;
				}
				Type1151_q type1151_q = (from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Storage)
					where type1151_q2.Gb >= field11734_A && (!field11735_a || type1151_q2.IsSsd)
					select type1151_q2).OrderBy(P_3).FirstOrDefault();
				if (type1151_q == null)
				{
					continue;
				}
				List<Type1151_q> list = (from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Ram)
					where type1151_q2.RamType == field11741_A.RamType && type1151_q2.Gb >= field11736_a
					select type1151_q2).ToList();
				List<Type1151_q> list2 = new List<Type1151_q>();
				if (item.Igpu > 0 && item.Igpu >= field11737_B && !field11738_B)
				{
					list2.Add(null);
				}
				list2.AddRange(from type1151_q2 in Type1152_R.Method11067_A(PcSlot.Gpu)
					where type1151_q2.Score >= field11737_B && (!field11738_B || type1151_q2.Encoder)
					select type1151_q2);
				foreach (Type1151_q item2 in list)
				{
					foreach (Type1151_q item3 in list2)
					{
						Dictionary<string, string> field11743_A = new Dictionary<string, string>();
						field11743_A.Method10882_A(PcSlot.Mobo, field11741_A.Id);
						field11743_A.Method10882_A(PcSlot.Cpu, item.Id);
						field11743_A.Method10882_A(PcSlot.Ram, item2.Id);
						field11743_A.Method10882_A(PcSlot.Storage, type1151_q.Id);
						if (item3 != null)
						{
							field11743_A.Method10882_A(PcSlot.Gpu, item3.Id);
						}
						Method10943_A(field11743_A, (IReadOnlyCollection<PcSlot>)(object)Array.Empty<PcSlot>(), P_3);
						long num3 = Method10944_A(field11743_A, P_3);
						if (num3 < num2 && Type1133_o.Method10905_a(field11743_A).Count <= 0 && !P_0.Any((Type1156_r type1156_r) => Type1139_p.Method10922_A(field11743_A, type1156_r).field11688_a < ((!P_1) ? 1 : 2)))
						{
							result = field11743_A;
							num2 = num3;
						}
					}
				}
			}
		}
		return result;
	}
}
