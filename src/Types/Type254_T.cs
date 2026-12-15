using System.Collections.Generic;
using Godot;
using Godot.Collections;
using Recovered_B;
using Recovered_b;

namespace Recovered_A;

public static class Type254_T
{
	public const float field2058_A = 0.08f;

	public const string field2059_A = "_High";

	public static bool field2060_A;

	private static readonly System.Collections.Generic.Dictionary<Mesh, (ArrayMesh Low, ArrayMesh High)> field2061_A = new System.Collections.Generic.Dictionary<Mesh, (ArrayMesh, ArrayMesh)>();

	public static bool Enabled
	{
		get
		{
			if (Type976_p.IsMobile)
			{
				return !field2060_A;
			}
			return false;
		}
	}

	public static void Method1839_A(Node3D P_0)
	{
		if (!Enabled || P_0 == null)
		{
			return;
		}
		List<MeshInstance3D> list = new List<MeshInstance3D>(P_0.Method10164_A<MeshInstance3D>());
		if (P_0 is MeshInstance3D item)
		{
			list.Add(item);
		}
		foreach (MeshInstance3D item2 in list)
		{
			if (!(item2.Mesh is ArrayMesh arrayMesh) || item2.MaterialOverride != null || item2.Skin != null || arrayMesh.GetBlendShapeCount() > 0)
			{
				continue;
			}
			if (!field2061_A.TryGetValue(arrayMesh, out (ArrayMesh, ArrayMesh) value))
			{
				value = (field2061_A[arrayMesh] = Method1842_A(arrayMesh, item2, Method1841_A(item2, P_0)));
			}
			if (value.Item2 != null && value.Item1 != null)
			{
				for (int i = 0; i < item2.GetSurfaceOverrideMaterialCount(); i++)
				{
					item2.SetSurfaceOverrideMaterial(i, null);
				}
				(item2.Mesh, _) = value;
				item2.AddChild(new MeshInstance3D
				{
					Name = string.Concat(item2.Name, "_High"),
					Mesh = value.Item2,
					CastShadow = item2.CastShadow,
					Layers = item2.Layers
				}, forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
	}

	public static List<MeshInstance3D> Method1840_a(Node3D P_0)
	{
		List<MeshInstance3D> list = new List<MeshInstance3D>();
		if (P_0 == null)
		{
			return list;
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			if (item.Name.ToString().EndsWith("_High"))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static Transform3D Method1841_A(Node3D P_0, Node3D P_1)
	{
		Transform3D transform3D = Transform3D.Identity;
		Node node = P_0;
		while (node != null && node != P_1)
		{
			if (node is Node3D node3D)
			{
				transform3D = node3D.Transform * transform3D;
			}
			node = node.GetParent();
		}
		return transform3D;
	}

	private static (ArrayMesh, ArrayMesh) Method1842_A(ArrayMesh P_0, MeshInstance3D P_1, Transform3D P_2)
	{
		ArrayMesh arrayMesh = new ArrayMesh
		{
			ResourceName = P_0.ResourceName
		};
		ArrayMesh arrayMesh2 = new ArrayMesh
		{
			ResourceName = P_0.ResourceName + "_High"
		};
		int surfaceCount = P_0.GetSurfaceCount();
		for (int i = 0; i < surfaceCount; i++)
		{
			Material material = ((i < P_1.GetSurfaceOverrideMaterialCount()) ? P_1.GetSurfaceOverrideMaterial(i) : null) ?? P_0.SurfaceGetMaterial(i);
			Array array = P_0.SurfaceGetArrays(i);
			if (P_0.SurfaceGetPrimitiveType(i) != Mesh.PrimitiveType.Triangles)
			{
				Method1843_A(arrayMesh, P_0.SurfaceGetPrimitiveType(i), array, material, P_0.SurfaceGetName(i));
				continue;
			}
			Vector3[] array2 = array[0].AsVector3Array();
			int[] array3 = ((array[12].VariantType != Variant.Type.Nil) ? array[12].AsInt32Array() : null);
			int num = ((array3 != null) ? array3.Length : array2.Length) / 3 * 3;
			bool[] array4 = new bool[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				array4[j] = (P_2 * array2[j]).Y > 0.08f;
			}
			List<int> list = new List<int>(num);
			List<int> list2 = new List<int>();
			for (int k = 0; k < num; k += 3)
			{
				int num2 = ((array3 != null) ? array3[k] : k);
				int num3 = ((array3 != null) ? array3[k + 1] : (k + 1));
				int num4 = ((array3 != null) ? array3[k + 2] : (k + 2));
				List<int> obj = ((array4[num2] || array4[num3] || array4[num4]) ? list2 : list);
				obj.Add(num2);
				obj.Add(num3);
				obj.Add(num4);
			}
			(ArrayMesh, List<int>)[] array5 = new(ArrayMesh, List<int>)[2]
			{
				(arrayMesh, list),
				(arrayMesh2, list2)
			};
			for (int l = 0; l < array5.Length; l++)
			{
				var (arrayMesh3, list3) = array5[l];
				if (list3.Count != 0)
				{
					Array array6 = array.Duplicate();
					array6[12] = list3.ToArray();
					Method1843_A(arrayMesh3, Mesh.PrimitiveType.Triangles, array6, material, P_0.SurfaceGetName(i));
				}
			}
		}
		if (arrayMesh2.GetSurfaceCount() == 0 || arrayMesh.GetSurfaceCount() == 0)
		{
			return (null, null);
		}
		GD.Print($"[Bench] desk cut at {0.08f:0.00} m: {surfaceCount} surfaces -> {arrayMesh.GetSurfaceCount()} below, {arrayMesh2.GetSurfaceCount()} standing up");
		return (arrayMesh, arrayMesh2);
	}

	private static void Method1843_A(ArrayMesh P_0, Mesh.PrimitiveType P_1, Array P_2, Material P_3, string P_4)
	{
		int surfaceCount = P_0.GetSurfaceCount();
		P_0.AddSurfaceFromArrays(P_1, P_2, null, null, (Mesh.ArrayFormat)0L);
		P_0.SurfaceSetMaterial(surfaceCount, P_3);
		P_0.SurfaceSetName(surfaceCount, P_4);
	}
}
