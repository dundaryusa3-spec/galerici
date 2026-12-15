using System.Collections.Generic;
using Godot;
using Recovered_b;

namespace Recovered_A;

public static class Type260_u
{
	private static IEnumerable<MeshInstance3D> Method1920_A(Node3D P_0)
	{
		if (P_0 == null)
		{
			yield break;
		}
		if (P_0 is MeshInstance3D meshInstance3D)
		{
			yield return meshInstance3D;
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			yield return item;
		}
	}

	public static void Method1921_A(Node3D P_0, Color P_1)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			if (item.Mesh != null)
			{
				for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
				{
					StandardMaterial3D standardMaterial3D = Method1928_A(item, i);
					standardMaterial3D.AlbedoColor = P_1;
					standardMaterial3D.VertexColorUseAsAlbedo = false;
					item.SetSurfaceOverrideMaterial(i, standardMaterial3D);
				}
			}
		}
	}

	public static void Method1922_A(Node3D P_0, Color P_1, float P_2 = -1f)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			if (item.Mesh == null)
			{
				continue;
			}
			for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
			{
				StandardMaterial3D standardMaterial3D = Method1928_A(item, i);
				Color albedoColor = standardMaterial3D.AlbedoColor;
				standardMaterial3D.AlbedoColor = new Color(albedoColor.R * P_1.R, albedoColor.G * P_1.G, albedoColor.B * P_1.B, albedoColor.A);
				if (standardMaterial3D.EmissionEnabled)
				{
					standardMaterial3D.EmissionEnergyMultiplier *= 0.15f;
				}
				if (P_2 >= 0f)
				{
					standardMaterial3D.Roughness = P_2;
				}
				item.SetSurfaceOverrideMaterial(i, standardMaterial3D);
			}
		}
	}

	public static bool Method1923_a(Node3D P_0)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			if (item.Mesh == null)
			{
				continue;
			}
			if (item.MaterialOverride != null)
			{
				return true;
			}
			for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
			{
				if (item.GetSurfaceOverrideMaterial(i) != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void Method1924_B(Node3D P_0)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			if (item.Mesh != null)
			{
				for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
				{
					item.SetSurfaceOverrideMaterial(i, null);
				}
				item.MaterialOverride = null;
			}
		}
	}

	public static void Method1925_A(Node3D P_0, Material P_1)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			item.MaterialOverride = P_1;
		}
	}

	public static void Method1926_a(Node3D P_0, Material P_1)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			item.MaterialOverlay = P_1;
		}
	}

	public static void Method1927_A(Node3D P_0, bool P_1)
	{
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			item.CastShadow = (GeometryInstance3D.ShadowCastingSetting)(P_1 ? 1 : 0);
		}
	}

	private static StandardMaterial3D Method1928_A(MeshInstance3D P_0, int P_1)
	{
		if (!(P_0.Mesh.SurfaceGetMaterial(P_1) is StandardMaterial3D standardMaterial3D))
		{
			return new StandardMaterial3D
			{
				Roughness = 0.8f
			};
		}
		return (StandardMaterial3D)standardMaterial3D.Duplicate();
	}

	public static Aabb Method1929_b(Node3D P_0)
	{
		if (P_0 == null)
		{
			return new Aabb(Vector3.Zero, Vector3.One * 0.01f);
		}
		bool flag = false;
		Aabb result = default(Aabb);
		Transform3D transform3D = P_0.GlobalTransform.AffineInverse();
		foreach (MeshInstance3D item in Method1920_A(P_0))
		{
			if (item.Mesh != null)
			{
				Aabb aabb = transform3D * item.GlobalTransform * item.Mesh.GetAabb();
				result = (flag ? result.Merge(aabb) : aabb);
				flag = true;
			}
		}
		if (!flag)
		{
			return new Aabb(Vector3.Zero, Vector3.One * 0.01f);
		}
		return result;
	}

	public static Aabb Method1930_C(Node3D P_0)
	{
		if (P_0 == null)
		{
			return default(Aabb);
		}
		return P_0.GlobalTransform * Method1929_b(P_0);
	}
}
