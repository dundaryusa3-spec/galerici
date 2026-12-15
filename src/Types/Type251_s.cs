using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_b;

namespace Recovered_A;

public static class Type251_s
{
	private sealed class Type252_A
	{
		public MeshInstance3D field2054_A;

		public readonly List<StandardMaterial3D> field2055_A = new List<StandardMaterial3D>();

		public float field2056_A = 1f;
	}

	private static readonly Dictionary<ulong, Type252_A> field2053_A = new Dictionary<ulong, Type252_A>();

	public static void Method1832_A(Node3D P_0, float P_1)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0))
		{
			return;
		}
		P_1 = Mathf.Clamp(P_1, 0.05f, 1f);
		if (P_0 is MeshInstance3D meshInstance3D)
		{
			Method1833_A(meshInstance3D, P_1);
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			Method1833_A(item, P_1);
		}
	}

	private static void Method1833_A(MeshInstance3D P_0, float P_1)
	{
		if (P_0.Mesh == null)
		{
			return;
		}
		ulong field2057_A = P_0.GetInstanceId();
		if (!field2053_A.TryGetValue(field2057_A, out var value) || !GodotObject.IsInstanceValid(value.field2054_A))
		{
			if (P_1 >= 0.995f)
			{
				return;
			}
			value = new Type252_A
			{
				field2054_A = P_0
			};
			for (int i = 0; i < P_0.Mesh.GetSurfaceCount(); i++)
			{
				StandardMaterial3D standardMaterial3D = ((P_0.Mesh.SurfaceGetMaterial(i) is StandardMaterial3D standardMaterial3D2) ? ((StandardMaterial3D)standardMaterial3D2.Duplicate()) : new StandardMaterial3D
				{
					AlbedoColor = new Color("#8A8F99")
				});
				standardMaterial3D.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
				standardMaterial3D.DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Always;
				standardMaterial3D.SetMeta("solid_alpha", standardMaterial3D.AlbedoColor.A);
				value.field2055_A.Add(standardMaterial3D);
			}
			field2053_A[field2057_A] = value;
			P_0.TreeExiting += delegate
			{
				field2053_A.Remove(field2057_A);
			};
		}
		if (Mathf.IsEqualApprox(value.field2056_A, P_1))
		{
			return;
		}
		value.field2056_A = P_1;
		bool flag = P_1 >= 0.995f;
		for (int num = 0; num < value.field2055_A.Count && num < P_0.Mesh.GetSurfaceCount(); num++)
		{
			if (flag)
			{
				P_0.SetSurfaceOverrideMaterial(num, null);
				continue;
			}
			StandardMaterial3D standardMaterial3D3 = value.field2055_A[num];
			Color albedoColor = standardMaterial3D3.AlbedoColor;
			standardMaterial3D3.AlbedoColor = new Color(albedoColor.R, albedoColor.G, albedoColor.B, standardMaterial3D3.GetMeta("solid_alpha").AsSingle() * P_1);
			P_0.SetSurfaceOverrideMaterial(num, standardMaterial3D3);
		}
	}
}
