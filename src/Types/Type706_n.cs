using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;
using Recovered_A;

namespace Recovered_a;

public sealed class Type706_n
{
	[CompilerGenerated]
	private Vector3[] field6560_A;

	[CompilerGenerated]
	private float field6561_A;

	[CompilerGenerated]
	private float field6562_a;

	[CompilerGenerated]
	private Vector3 field6563_A;

	[CompilerGenerated]
	private Vector2 field6564_A;

	[CompilerGenerated]
	private float field6565_B;

	[CompilerGenerated]
	private float[] field6566_A;

	public Vector3[] Prop929_P
	{
		[CompilerGenerated]
		get
		{
			return field6560_A;
		}
		[CompilerGenerated]
		private set
		{
			field6560_A = value;
		}
	}

	public float Length
	{
		[CompilerGenerated]
		get
		{
			return field6561_A;
		}
		[CompilerGenerated]
		private set
		{
			field6561_A = value;
		}
	}

	public float Step
	{
		[CompilerGenerated]
		get
		{
			return field6562_a;
		}
		[CompilerGenerated]
		private set
		{
			field6562_a = value;
		}
	}

	public Vector3 Centre
	{
		[CompilerGenerated]
		get
		{
			return field6563_A;
		}
		[CompilerGenerated]
		private set
		{
			field6563_A = value;
		}
	}

	public Vector2 HalfSize
	{
		[CompilerGenerated]
		get
		{
			return field6564_A;
		}
		[CompilerGenerated]
		private set
		{
			field6564_A = value;
		}
	}

	public float Y
	{
		[CompilerGenerated]
		get
		{
			return field6565_B;
		}
		[CompilerGenerated]
		private set
		{
			field6565_B = value;
		}
	}

	public float[] Knots
	{
		[CompilerGenerated]
		get
		{
			return field6566_A;
		}
		[CompilerGenerated]
		private set
		{
			field6566_A = value;
		}
	}

	public static Type706_n Method5396_A(Type73_F P_0, int P_1 = 192, float P_2 = 0.011f)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Node3D item in P_0.Method642_C("Seam"))
		{
			if (item != null && GodotObject.IsInstanceValid(item))
			{
				list.Add(item.GlobalPosition);
			}
		}
		if (list.Count < 3)
		{
			list.Clear();
			Aabb aabb = Type260_u.Method1930_C(P_0.Scene.DeviceHolder);
			if (aabb.Size.X < 0.01f || aabb.Size.Z < 0.01f)
			{
				aabb = new Aabb(P_0.Method630_B("device") - new Vector3(0.04f, 0f, 0.08f), new Vector3(0.08f, 0.008f, 0.16f));
			}
			float num = aabb.Position.X + aabb.Size.X * 0.04f;
			float num2 = aabb.End.X - aabb.Size.X * 0.04f;
			float x = (num + num2) * 0.5f;
			float num3 = aabb.Position.Z + aabb.Size.Z * 0.04f;
			float num4 = aabb.End.Z - aabb.Size.Z * 0.04f;
			float z = (num3 + num4) * 0.5f;
			float y = aabb.End.Y + 0.0004f;
			list.Add(new Vector3(num, y, num3));
			list.Add(new Vector3(x, y, num3));
			list.Add(new Vector3(num2, y, num3));
			list.Add(new Vector3(num2, y, z));
			list.Add(new Vector3(num2, y, num4));
			list.Add(new Vector3(x, y, num4));
			list.Add(new Vector3(num, y, num4));
			list.Add(new Vector3(num, y, z));
		}
		float num5 = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			Vector3 vector = list[i];
			Vector3 vector2 = list[(i + 1) % list.Count];
			num5 += vector.X * vector2.Z - vector2.X * vector.Z;
		}
		if (num5 < 0f)
		{
			list.Reverse();
		}
		List<Vector3> list2 = new List<Vector3>();
		int[] array = new int[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			Vector3 vector3 = list[j];
			Vector3 vector4 = list[(j + list.Count - 1) % list.Count] - vector3;
			Vector3 vector5 = list[(j + 1) % list.Count] - vector3;
			if (Mathf.RadToDeg((-vector4).Normalized().AngleTo(vector5.Normalized())) < 22f || P_2 <= 0f)
			{
				array[j] = list2.Count;
				list2.Add(vector3);
				continue;
			}
			float num6 = Mathf.Min(P_2, Mathf.Min(vector4.Length(), vector5.Length()) * 0.45f);
			Vector3 vector6 = vector3 + vector4.Normalized() * num6;
			Vector3 to = vector3 + vector5.Normalized() * num6;
			for (int k = 0; k <= 6; k++)
			{
				float weight = (float)k / 6f;
				if (k == 3)
				{
					array[j] = list2.Count;
				}
				list2.Add(vector6.Lerp(vector3, weight).Lerp(vector3.Lerp(to, weight), weight));
			}
		}
		float[] array2 = new float[list2.Count + 1];
		for (int l = 0; l < list2.Count; l++)
		{
			array2[l + 1] = array2[l] + list2[l].DistanceTo(list2[(l + 1) % list2.Count]);
		}
		float num7 = Mathf.Max(0.001f, array2[list2.Count]);
		Type706_n type706_n = new Type706_n
		{
			Length = num7,
			Step = num7 / (float)P_1,
			Prop929_P = new Vector3[P_1],
			Knots = new float[list.Count]
		};
		for (int m = 0; m < list.Count; m++)
		{
			type706_n.Knots[m] = array2[array[m]];
		}
		int n = 0;
		Vector3 vector7 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector8 = -vector7;
		for (int num8 = 0; num8 < P_1; num8++)
		{
			float num9;
			for (num9 = (float)num8 * type706_n.Step; n < list2.Count - 1 && array2[n + 1] < num9; n++)
			{
			}
			float num10 = array2[n + 1] - array2[n];
			Vector3 vector9 = list2[n].Lerp(list2[(n + 1) % list2.Count], (num10 > 1E-07f) ? ((num9 - array2[n]) / num10) : 0f);
			type706_n.Prop929_P[num8] = vector9;
			vector7 = new Vector3(Mathf.Min(vector7.X, vector9.X), Mathf.Min(vector7.Y, vector9.Y), Mathf.Min(vector7.Z, vector9.Z));
			vector8 = new Vector3(Mathf.Max(vector8.X, vector9.X), Mathf.Max(vector8.Y, vector9.Y), Mathf.Max(vector8.Z, vector9.Z));
		}
		type706_n.Centre = (vector7 + vector8) * 0.5f;
		type706_n.HalfSize = new Vector2((vector8.X - vector7.X) * 0.5f, (vector8.Z - vector7.Z) * 0.5f);
		type706_n.Y = type706_n.Centre.Y;
		return type706_n;
	}

	public float Method5397_A(float P_0)
	{
		return Mathf.PosMod(P_0, Length);
	}

	public Vector3 Method5398_a(float P_0)
	{
		float num = Method5397_A(P_0) / Step;
		int num2 = Mathf.FloorToInt(num) % Prop929_P.Length;
		return Prop929_P[num2].Lerp(Prop929_P[(num2 + 1) % Prop929_P.Length], num - Mathf.Floor(num));
	}

	public Vector3 Method5399_B(float P_0)
	{
		Vector3 vector = Method5398_a(P_0 + Step * 0.5f) - Method5398_a(P_0 - Step * 0.5f);
		if (!(vector.LengthSquared() > 1E-12f))
		{
			return Vector3.Right;
		}
		return vector.Normalized();
	}

	public float Method5400_A(float P_0, float P_1)
	{
		float num = Method5397_A(P_1 - P_0);
		if (!(num > Length * 0.5f))
		{
			return num;
		}
		return num - Length;
	}

	public float Method5401_A(Vector3 P_0, out float P_1)
	{
		float num = float.MaxValue;
		float result = 0f;
		Vector2 vector = new Vector2(P_0.X, P_0.Z);
		for (int i = 0; i < Prop929_P.Length; i++)
		{
			Vector2 vector2 = new Vector2(Prop929_P[i].X, Prop929_P[i].Z);
			Vector2 vector3 = new Vector2(Prop929_P[(i + 1) % Prop929_P.Length].X, Prop929_P[(i + 1) % Prop929_P.Length].Z) - vector2;
			float num2 = ((vector3.LengthSquared() > 1E-12f) ? Mathf.Clamp((vector - vector2).Dot(vector3) / vector3.LengthSquared(), 0f, 1f) : 0f);
			float num3 = vector.DistanceSquaredTo(vector2 + vector3 * num2);
			if (num3 < num)
			{
				num = num3;
				result = ((float)i + num2) * Step;
			}
		}
		P_1 = Mathf.Sqrt(num);
		return result;
	}

	public ArrayMesh Method5402_A(Node3D P_0, float P_1, float P_2, float P_3, float P_4, float P_5 = 0.0025f, float P_6 = float.MaxValue)
	{
		float num = ((P_3 > 1E-06f) ? Mathf.Min(1f, P_6 / (P_3 * 0.5f)) : 1f);
		int num2 = Mathf.Max(1, Mathf.CeilToInt((P_2 - P_1) / P_5));
		Vector3[] array = new Vector3[(num2 + 1) * 2];
		Vector3[] array2 = new Vector3[(num2 + 1) * 2];
		int[] array3 = new int[num2 * 6];
		Transform3D transform3D = ((P_0 != null && P_0.IsInsideTree()) ? P_0.GlobalTransform.AffineInverse() : Transform3D.Identity);
		for (int i = 0; i <= num2; i++)
		{
			float num3 = P_1 + (P_2 - P_1) * (float)i / (float)num2;
			Vector3 vector = Method5398_a(num3) + Vector3.Up * P_4;
			Vector3 vector2 = Method5399_B(num3);
			Vector3 vector3 = new Vector3(0f - vector2.Z, 0f, vector2.X).Normalized() * (P_3 * 0.5f);
			array[i * 2] = transform3D * (vector - vector3);
			array[i * 2 + 1] = transform3D * (vector + vector3 * num);
			array2[i * 2] = (array2[i * 2 + 1] = Vector3.Up);
		}
		for (int j = 0; j < num2; j++)
		{
			int num4 = j * 2;
			int num5 = j * 6;
			array3[num5] = num4;
			array3[num5 + 1] = num4 + 2;
			array3[num5 + 2] = num4 + 1;
			array3[num5 + 3] = num4 + 1;
			array3[num5 + 4] = num4 + 2;
			array3[num5 + 5] = num4 + 3;
		}
		Array array4 = new Array();
		array4.Resize(13);
		array4[0] = array;
		array4[1] = array2;
		array4[12] = array3;
		ArrayMesh arrayMesh = new ArrayMesh();
		arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, array4, null, null, (Mesh.ArrayFormat)0L);
		return arrayMesh;
	}

	public float Method5403_A(Vector3 P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = (P_0.X - Centre.X) / Mathf.Max(0.001f, HalfSize.X);
		float num2 = (P_0.Z - Centre.Z) / Mathf.Max(0.001f, HalfSize.Y);
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		if (num3 < 0.0001f)
		{
			return (P_1 + P_2) * 0.5f;
		}
		float num4 = num / num3;
		float num5 = num2 / num3;
		return ((num4 > 0f) ? P_1 : P_3) * num4 * num4 + ((num5 > 0f) ? P_2 : P_4) * num5 * num5;
	}
}
