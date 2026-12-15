using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

namespace Recovered_d;

public sealed class Type2213_D
{
	[CompilerGenerated]
	private readonly float field17888_A;

	[CompilerGenerated]
	private readonly float field17889_a;

	[CompilerGenerated]
	private readonly float field17890_B;

	[CompilerGenerated]
	private readonly int field17891_A;

	[CompilerGenerated]
	private readonly int field17892_a;

	private readonly bool[] field17893_A;

	public float Cell
	{
		[CompilerGenerated]
		get
		{
			return field17888_A;
		}
	}

	public float MinX
	{
		[CompilerGenerated]
		get
		{
			return field17889_a;
		}
	}

	public float MinZ
	{
		[CompilerGenerated]
		get
		{
			return field17890_B;
		}
	}

	public int Cols
	{
		[CompilerGenerated]
		get
		{
			return field17891_A;
		}
	}

	public int Rows
	{
		[CompilerGenerated]
		get
		{
			return field17892_a;
		}
	}

	public Type2213_D(float P_0, float P_1, float P_2, int P_3, int P_4)
	{
		field17888_A = P_0;
		field17889_a = P_1;
		field17890_B = P_2;
		field17891_A = P_3;
		field17892_a = P_4;
		field17893_A = new bool[P_3 * P_4];
	}

	public static Type2213_D Method18677_A(float P_0, float P_1, float P_2, int P_3, int P_4, IReadOnlyList<string> P_5)
	{
		Type2213_D type2213_D = new Type2213_D(P_0, P_1, P_2, P_3, P_4);
		for (int i = 0; i < P_4 && i < P_5.Count; i++)
		{
			string text = P_5[i];
			for (int j = 0; j < P_3 && j < text.Length; j++)
			{
				type2213_D.field17893_A[i * P_3 + j] = text[j] == '1';
			}
		}
		return type2213_D;
	}

	public bool Method18678_A(int P_0, int P_1)
	{
		if (P_0 >= 0 && P_1 >= 0 && P_0 < Cols)
		{
			return P_1 < Rows;
		}
		return false;
	}

	public bool Method18679_a(int P_0, int P_1)
	{
		if (Method18678_A(P_0, P_1))
		{
			return field17893_A[P_1 * Cols + P_0];
		}
		return false;
	}

	public void Method18680_A(int P_0, int P_1, bool P_2)
	{
		if (Method18678_A(P_0, P_1))
		{
			field17893_A[P_1 * Cols + P_0] = P_2;
		}
	}

	public (int cx, int cz) Method18681_A(Vector3 P_0)
	{
		return (cx: Mathf.FloorToInt((P_0.X - MinX) / Cell), cz: Mathf.FloorToInt((P_0.Z - MinZ) / Cell));
	}

	public Vector3 Method18682_B(int P_0, int P_1)
	{
		return new Vector3(MinX + ((float)P_0 + 0.5f) * Cell, 0f, MinZ + ((float)P_1 + 0.5f) * Cell);
	}

	public bool Method18683_a(Vector3 P_0)
	{
		var (num, num2) = Method18681_A(P_0);
		return Method18679_a(num, num2);
	}

	public void Method18684_A(float P_0, float P_1, float P_2, float P_3, bool P_4)
	{
		(int cx, int cz) tuple = Method18681_A(new Vector3(Mathf.Min(P_0, P_2) + 0.0001f, 0f, Mathf.Min(P_1, P_3) + 0.0001f));
		int item = tuple.cx;
		int item2 = tuple.cz;
		(int cx, int cz) tuple2 = Method18681_A(new Vector3(Mathf.Max(P_0, P_2) - 0.0001f, 0f, Mathf.Max(P_1, P_3) - 0.0001f));
		int item3 = tuple2.cx;
		int item4 = tuple2.cz;
		for (int i = item2; i <= item4; i++)
		{
			for (int j = item; j <= item3; j++)
			{
				Method18680_A(j, i, P_4);
			}
		}
	}

	public Vector3 Method18685_A(Vector3 P_0, int P_1 = 24)
	{
		var (num, num2) = Method18681_A(P_0);
		if (Method18679_a(num, num2))
		{
			return new Vector3(P_0.X, 0f, P_0.Z);
		}
		float num3 = float.MaxValue;
		Vector3 result = P_0;
		bool flag = false;
		for (int i = 1; i <= P_1; i++)
		{
			for (int j = -i; j <= i; j++)
			{
				for (int k = -i; k <= i; k++)
				{
					if (Math.Max(Math.Abs(k), Math.Abs(j)) == i && Method18679_a(num + k, num2 + j))
					{
						Vector3 vector = Method18682_B(num + k, num2 + j);
						float num4 = new Vector2(vector.X - P_0.X, vector.Z - P_0.Z).LengthSquared();
						if (num4 < num3)
						{
							num3 = num4;
							result = vector;
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				return result;
			}
		}
		return new Vector3(P_0.X, 0f, P_0.Z);
	}

	public bool Method18686_A(Vector3 P_0, Vector3 P_1)
	{
		float num = new Vector2(P_1.X - P_0.X, P_1.Z - P_0.Z).Length();
		int num2 = Mathf.Max(1, Mathf.CeilToInt(num / (Cell * 0.45f)));
		for (int i = 0; i <= num2; i++)
		{
			Vector3 vector = P_0.Lerp(P_1, (float)i / (float)num2);
			if (!Method18683_a(vector))
			{
				return false;
			}
		}
		return true;
	}

	public List<Vector3> Method18687_a(Vector3 P_0, Vector3 P_1)
	{
		Vector3 vector = Method18685_A(P_0);
		Vector3 vector2 = Method18685_A(P_1);
		(int cx, int cz) tuple = Method18681_A(vector);
		int item = tuple.cx;
		int item2 = tuple.cz;
		(int cx, int cz) tuple2 = Method18681_A(vector2);
		int item3 = tuple2.cx;
		int item4 = tuple2.cz;
		List<Vector3> list = new List<Vector3>();
		if (!Method18679_a(item, item2) || !Method18679_a(item3, item4))
		{
			list.Add(vector2);
			return list;
		}
		if (item == item3 && item2 == item4)
		{
			list.Add(vector2);
			return list;
		}
		int num = Cols * Rows;
		float[] array = new float[num];
		int[] array2 = new int[num];
		bool[] array3 = new bool[num];
		Array.Fill(array, float.MaxValue);
		Array.Fill(array2, -1);
		PriorityQueue<int, float> priorityQueue = new PriorityQueue<int, float>();
		int num2 = item2 * Cols + item;
		int num3 = item4 * Cols + item3;
		array[num2] = 0f;
		priorityQueue.Enqueue(num2, 0f);
		bool flag = false;
		while (priorityQueue.Count > 0)
		{
			int num4 = priorityQueue.Dequeue();
			if (num4 == num3)
			{
				flag = true;
				break;
			}
			if (array3[num4])
			{
				continue;
			}
			array3[num4] = true;
			int num5 = num4 % Cols;
			int num6 = num4 / Cols;
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (j == 0 && i == 0)
					{
						continue;
					}
					int num7 = num5 + j;
					int num8 = num6 + i;
					if (!Method18679_a(num7, num8) || (j != 0 && i != 0 && (!Method18679_a(num5 + j, num6) || !Method18679_a(num5, num6 + i))))
					{
						continue;
					}
					int num9 = num8 * Cols + num7;
					if (!array3[num9])
					{
						float num10 = array[num4] + ((j != 0 && i != 0) ? 1.4142f : 1f);
						if (!(num10 >= array[num9]))
						{
							array[num9] = num10;
							array2[num9] = num4;
							float val = Math.Abs(num7 - item3);
							float val2 = Math.Abs(num8 - item4);
							float num11 = Math.Max(val, val2) + 0.4142f * Math.Min(val, val2);
							priorityQueue.Enqueue(num9, num10 + num11);
						}
					}
				}
			}
		}
		if (!flag)
		{
			list.Add(vector2);
			return list;
		}
		List<Vector3> list2 = new List<Vector3>();
		int num12 = num3;
		while (num12 != -1 && num12 != num2)
		{
			list2.Add(Method18682_B(num12 % Cols, num12 / Cols));
			num12 = array2[num12];
		}
		list2.Reverse();
		if (list2.Count > 0)
		{
			list2[list2.Count - 1] = vector2;
		}
		Vector3 vector3 = vector;
		int num13 = 0;
		while (num13 < list2.Count)
		{
			int num14 = num13;
			for (int num15 = list2.Count - 1; num15 > num13; num15--)
			{
				if (Method18686_A(vector3, list2[num15]))
				{
					num14 = num15;
					break;
				}
			}
			list.Add(list2[num14]);
			vector3 = list2[num14];
			num13 = num14 + 1;
		}
		return list;
	}

	public static float Method18688_A(Vector3 P_0, IReadOnlyList<Vector3> P_1)
	{
		float num = 0f;
		Vector3 vector = P_0;
		foreach (Vector3 item in P_1)
		{
			num += new Vector2(item.X - vector.X, item.Z - vector.Z).Length();
			vector = item;
		}
		return num;
	}
}
