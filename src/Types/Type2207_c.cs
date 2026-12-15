using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;
using Godot.Collections;
using Recovered_B;
using Recovered_b;

namespace Recovered_d;

public static class Type2207_c
{
	private sealed class Type2208_A
	{
		public ArrayMesh field17866_A;

		public GeometryInstance3D.ShadowCastingSetting field17867_A;

		public uint field17868_A;
	}

	private sealed class Type2209_a
	{
		public readonly List<Type2208_A> field17869_A = new List<Type2208_A>();

		public readonly List<NodePath> field17870_A = new List<NodePath>();
	}

	private sealed class Type2210_B
	{
		private struct Type2211_A
		{
			public Vector3[] field17878_A;

			public Vector3[] field17879_a;

			public Vector2[] field17880_A;

			public float[] field17881_A;

			public int[] field17882_A;

			public Transform3D field17883_A;

			public bool field17884_A;

			public Color field17885_A;
		}

		public Material field17871_A;

		public bool field17872_A;

		private readonly List<Type2211_A> field17873_A = new List<Type2211_A>();

		private bool field17874_a = true;

		private bool field17875_B = true;

		private int field17876_A;

		private int field17877_a;

		public void Method18665_A(Godot.Collections.Array P_0, Transform3D P_1, bool P_2, Color P_3)
		{
			Type2211_A item = new Type2211_A
			{
				field17878_A = P_0[0].AsVector3Array(),
				field17883_A = P_1,
				field17884_A = P_2,
				field17885_A = P_3
			};
			if (item.field17878_A.Length == 0)
			{
				return;
			}
			if (Method18653_A(P_0, Mesh.ArrayType.Normal))
			{
				item.field17879_a = P_0[1].AsVector3Array();
			}
			if (item.field17879_a != null && item.field17879_a.Length != item.field17878_A.Length)
			{
				item.field17879_a = null;
			}
			if (Method18653_A(P_0, Mesh.ArrayType.Index))
			{
				item.field17882_A = P_0[12].AsInt32Array();
			}
			if (!field17872_A)
			{
				if (field17874_a && Method18653_A(P_0, Mesh.ArrayType.TexUV))
				{
					item.field17880_A = P_0[4].AsVector2Array();
				}
				if (item.field17880_A == null || item.field17880_A.Length != item.field17878_A.Length)
				{
					field17874_a = false;
				}
				if (field17875_B && Method18653_A(P_0, Mesh.ArrayType.Tangent))
				{
					item.field17881_A = P_0[2].AsFloat32Array();
				}
				if (item.field17881_A == null || item.field17881_A.Length != item.field17878_A.Length * 4)
				{
					field17875_B = false;
				}
			}
			field17876_A += item.field17878_A.Length;
			int num = field17877_a;
			int[] field17882_A = item.field17882_A;
			field17877_a = num + ((field17882_A != null) ? field17882_A.Length : item.field17878_A.Length) / 3 * 3;
			field17873_A.Add(item);
		}

		public void Method18666_A(ArrayMesh P_0)
		{
			if (field17876_A == 0 || field17877_a == 0)
			{
				return;
			}
			Vector3[] array = new Vector3[field17876_A];
			Vector3[] array2 = new Vector3[field17876_A];
			Color[] array3 = (field17872_A ? new Color[field17876_A] : null);
			Vector2[] array4 = ((!field17872_A && field17874_a) ? new Vector2[field17876_A] : null);
			float[] array5 = ((!field17872_A && field17875_B) ? new float[field17876_A * 4] : null);
			int[] array6 = new int[field17877_a];
			int num = 0;
			int num2 = 0;
			foreach (Type2211_A item in field17873_A)
			{
				int num3 = item.field17878_A.Length;
				bool flag = !item.field17884_A && item.field17883_A.Basis.Determinant() < 0f;
				if (item.field17884_A)
				{
					System.Array.Copy(item.field17878_A, 0, array, num, num3);
					if (item.field17879_a != null)
					{
						System.Array.Copy(item.field17879_a, 0, array2, num, num3);
					}
					else
					{
						System.Array.Fill(array2, Vector3.Up, num, num3);
					}
				}
				else
				{
					Basis basis = item.field17883_A.Basis.Inverse().Transposed();
					for (int i = 0; i < num3; i++)
					{
						array[num + i] = item.field17883_A * item.field17878_A[i];
						array2[num + i] = ((item.field17879_a != null) ? (basis * item.field17879_a[i]).Normalized() : Vector3.Up);
					}
				}
				if (array3 != null)
				{
					System.Array.Fill(array3, item.field17885_A, num, num3);
				}
				if (array4 != null)
				{
					System.Array.Copy(item.field17880_A, 0, array4, num, num3);
				}
				if (array5 != null)
				{
					if (item.field17884_A)
					{
						System.Array.Copy(item.field17881_A, 0, array5, num * 4, num3 * 4);
					}
					else
					{
						for (int j = 0; j < num3; j++)
						{
							Vector3 vector = (item.field17883_A.Basis * new Vector3(item.field17881_A[j * 4], item.field17881_A[j * 4 + 1], item.field17881_A[j * 4 + 2])).Normalized();
							int num4 = (num + j) * 4;
							array5[num4] = vector.X;
							array5[num4 + 1] = vector.Y;
							array5[num4 + 2] = vector.Z;
							array5[num4 + 3] = (flag ? (0f - item.field17881_A[j * 4 + 3]) : item.field17881_A[j * 4 + 3]);
						}
					}
				}
				int[] field17882_A = item.field17882_A;
				int num5 = ((field17882_A != null) ? field17882_A.Length : num3) / 3 * 3;
				if (item.field17882_A != null && !flag)
				{
					for (int k = 0; k < num5; k++)
					{
						array6[num2 + k] = num + item.field17882_A[k];
					}
				}
				else
				{
					for (int l = 0; l < num5; l += 3)
					{
						int num6 = ((item.field17882_A != null) ? item.field17882_A[l] : l);
						int num7 = ((item.field17882_A != null) ? item.field17882_A[l + 1] : (l + 1));
						int num8 = ((item.field17882_A != null) ? item.field17882_A[l + 2] : (l + 2));
						array6[num2 + l] = num + num6;
						array6[num2 + l + 1] = num + (flag ? num8 : num7);
						array6[num2 + l + 2] = num + (flag ? num7 : num8);
					}
				}
				num += num3;
				num2 += num5;
			}
			field17873_A.Clear();
			Godot.Collections.Array array7 = new Godot.Collections.Array();
			array7.Resize(13);
			array7[0] = array;
			array7[1] = array2;
			if (array3 != null)
			{
				array7[3] = array3;
			}
			if (array4 != null)
			{
				array7[4] = array4;
			}
			if (array5 != null)
			{
				array7[2] = array5;
			}
			array7[12] = array6;
			int surfaceCount = P_0.GetSurfaceCount();
			P_0.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, array7, null, null, (Mesh.ArrayFormat)0L);
			P_0.SurfaceSetMaterial(surfaceCount, field17871_A);
			P_0.SurfaceSetName(surfaceCount, field17871_A?.ResourceName ?? "");
		}
	}

	private static readonly System.Collections.Generic.Dictionary<Material, string> field17861_A = new System.Collections.Generic.Dictionary<Material, string>();

	private static readonly System.Collections.Generic.Dictionary<string, StandardMaterial3D> field17862_A = new System.Collections.Generic.Dictionary<string, StandardMaterial3D>();

	private static readonly System.Collections.Generic.Dictionary<Mesh, Mesh> field17863_A = new System.Collections.Generic.Dictionary<Mesh, Mesh>();

	private static readonly System.Collections.Generic.Dictionary<string, (Mesh mesh, Material[] overrides)> field17864_A = new System.Collections.Generic.Dictionary<string, (Mesh, Material[])>();

	private static readonly System.Collections.Generic.Dictionary<string, Type2209_a> field17865_A = new System.Collections.Generic.Dictionary<string, Type2209_a>();

	public static bool Enabled
	{
		get
		{
			if (Type2248_i.field18708_f < 0)
			{
				return Type976_p.PhoneBuild;
			}
			return Type2248_i.field18708_f != 0;
		}
	}

	private static string Method18651_A(Material P_0)
	{
		if (!(P_0 is StandardMaterial3D standardMaterial3D))
		{
			return null;
		}
		if (field17861_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		object obj;
		if (standardMaterial3D.Transparency != BaseMaterial3D.TransparencyEnum.Disabled || standardMaterial3D.BlendMode != BaseMaterial3D.BlendModeEnum.Mix || standardMaterial3D.ShadingMode != BaseMaterial3D.ShadingModeEnum.PerPixel || standardMaterial3D.DepthDrawMode != BaseMaterial3D.DepthDrawModeEnum.OpaqueOnly || !(standardMaterial3D.AlbedoColor.A >= 0.999f) || standardMaterial3D.AlbedoTexture != null || standardMaterial3D.VertexColorUseAsAlbedo || standardMaterial3D.EmissionEnabled || standardMaterial3D.NormalEnabled || standardMaterial3D.RoughnessTexture != null || standardMaterial3D.MetallicTexture != null || standardMaterial3D.RimEnabled || standardMaterial3D.ClearcoatEnabled || standardMaterial3D.AnisotropyEnabled || standardMaterial3D.AOEnabled || standardMaterial3D.HeightmapEnabled || standardMaterial3D.SubsurfScatterEnabled || standardMaterial3D.BacklightEnabled || standardMaterial3D.RefractionEnabled || standardMaterial3D.DetailEnabled || standardMaterial3D.NoDepthTest || standardMaterial3D.DisableReceiveShadows || standardMaterial3D.DisableAmbientLight || standardMaterial3D.DisableFog || standardMaterial3D.ShadowToOpacity || standardMaterial3D.BillboardMode != BaseMaterial3D.BillboardModeEnum.Disabled || standardMaterial3D.Grow || standardMaterial3D.FixedSize || standardMaterial3D.UsePointSize || standardMaterial3D.ProximityFadeEnabled || standardMaterial3D.DistanceFadeMode != BaseMaterial3D.DistanceFadeModeEnum.Disabled || standardMaterial3D.StencilMode != BaseMaterial3D.StencilModeEnum.Disabled || standardMaterial3D.NextPass != null || standardMaterial3D.RenderPriority != 0)
		{
			obj = null;
		}
		else
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			InlineArray6<object> buffer = default(InlineArray6<object>);
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 0) = standardMaterial3D.Roughness;
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 1) = standardMaterial3D.Metallic;
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 2) = standardMaterial3D.MetallicSpecular;
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 3) = (int)standardMaterial3D.CullMode;
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 4) = (int)standardMaterial3D.DiffuseMode;
			Type2251_K.Method19078_a<InlineArray6<object>, object>(ref buffer, 5) = (int)standardMaterial3D.SpecularMode;
			obj = string.Format(invariantCulture, "r{0:0.###} m{1:0.###} s{2:0.###} c{3} d{4} p{5}", Type2251_K.Method19077_A<InlineArray6<object>, object>(in buffer, 6));
		}
		value = (string)obj;
		field17861_A[P_0] = value;
		return value;
	}

	private static StandardMaterial3D Method18652_A(string P_0, StandardMaterial3D P_1)
	{
		if (field17862_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		value = (StandardMaterial3D)P_1.Duplicate();
		value.ResourceName = "merged " + P_0;
		value.AlbedoColor = Colors.White;
		value.VertexColorUseAsAlbedo = true;
		value.VertexColorIsSrgb = true;
		field17862_A[P_0] = value;
		return value;
	}

	private static bool Method18653_A(Godot.Collections.Array P_0, Mesh.ArrayType P_1)
	{
		if (P_0.Count > (int)P_1)
		{
			return P_0[(int)P_1].VariantType != Variant.Type.Nil;
		}
		return false;
	}

	private static Type2210_B Method18654_A(System.Collections.Generic.Dictionary<string, Type2210_B> P_0, List<Type2210_B> P_1, Material P_2, string P_3)
	{
		string text = Method18651_A(P_2);
		string key = P_3 + ((text != null) ? ("k " + text) : ("m " + P_2.GetInstanceId()));
		if (!P_0.TryGetValue(key, out var value))
		{
			value = (P_0[key] = new Type2210_B
			{
				field17872_A = (text != null),
				field17871_A = ((text != null) ? Method18652_A(text, (StandardMaterial3D)P_2) : P_2)
			});
			P_1.Add(value);
		}
		return value;
	}

	private static bool Method18655_a(Material P_0)
	{
		if (P_0 is BaseMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled } baseMaterial3D)
		{
			return baseMaterial3D.BlendMode == BaseMaterial3D.BlendModeEnum.Mix;
		}
		return false;
	}

	public static void Method18656_A(Node P_0)
	{
		if (!Enabled || P_0 == null)
		{
			return;
		}
		if (P_0 is MeshInstance3D meshInstance3D)
		{
			Method18657_A(meshInstance3D);
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			Method18657_A(item);
		}
	}

	private static void Method18657_A(MeshInstance3D P_0)
	{
		if (!(P_0.Mesh is ArrayMesh arrayMesh) || P_0.MaterialOverride != null || P_0.Skin != null)
		{
			return;
		}
		int surfaceCount = arrayMesh.GetSurfaceCount();
		if (surfaceCount < 2)
		{
			return;
		}
		Material[] array = null;
		for (int i = 0; i < surfaceCount && i < P_0.GetSurfaceOverrideMaterialCount(); i++)
		{
			Material surfaceOverrideMaterial = P_0.GetSurfaceOverrideMaterial(i);
			if (surfaceOverrideMaterial != null)
			{
				(array ?? (array = new Material[surfaceCount]))[i] = surfaceOverrideMaterial;
			}
		}
		Mesh value;
		if (array == null)
		{
			if (!field17863_A.TryGetValue(arrayMesh, out value))
			{
				value = (field17863_A[arrayMesh] = Method18658_A(arrayMesh, null));
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder().Append(arrayMesh.GetInstanceId());
			Material[] array2 = array;
			foreach (Material material in array2)
			{
				stringBuilder.Append(' ').Append(material?.GetInstanceId() ?? 0);
			}
			string key = stringBuilder.ToString();
			if (field17864_A.TryGetValue(key, out (Mesh, Material[]) value2))
			{
				(value, _) = value2;
			}
			else
			{
				field17864_A[key] = (value = Method18658_A(arrayMesh, array), array);
			}
		}
		if (value == arrayMesh)
		{
			return;
		}
		if (array != null)
		{
			for (int k = 0; k < surfaceCount; k++)
			{
				P_0.SetSurfaceOverrideMaterial(k, null);
			}
		}
		P_0.Mesh = value;
	}

	private static Mesh Method18658_A(ArrayMesh P_0, Material[] P_1)
	{
		int surfaceCount = P_0.GetSurfaceCount();
		if (P_0.GetBlendShapeCount() > 0)
		{
			return P_0;
		}
		System.Collections.Generic.Dictionary<string, Type2210_B> dictionary = new System.Collections.Generic.Dictionary<string, Type2210_B>();
		List<Type2210_B> list = new List<Type2210_B>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < surfaceCount; i++)
		{
			Material material = ((P_1 != null) ? P_1[i] : null) ?? P_0.SurfaceGetMaterial(i);
			if (Method18651_A(material) == null || P_0.SurfaceGetPrimitiveType(i) != Mesh.PrimitiveType.Triangles)
			{
				list2.Add(i);
				continue;
			}
			Godot.Collections.Array array = P_0.SurfaceGetArrays(i);
			if (Method18653_A(array, Mesh.ArrayType.Bones))
			{
				list2.Add(i);
			}
			else
			{
				Method18654_A(dictionary, list, material, "").Method18665_A(array, Transform3D.Identity, true, ((StandardMaterial3D)material).AlbedoColor);
			}
		}
		if (list.Count + list2.Count >= surfaceCount)
		{
			return P_0;
		}
		ArrayMesh arrayMesh = new ArrayMesh
		{
			ResourceName = P_0.ResourceName
		};
		foreach (Type2210_B item in list)
		{
			item.Method18666_A(arrayMesh);
		}
		foreach (int item2 in list2)
		{
			int surfaceCount2 = arrayMesh.GetSurfaceCount();
			arrayMesh.AddSurfaceFromArrays(P_0.SurfaceGetPrimitiveType(item2), P_0.SurfaceGetArrays(item2), null, null, (Mesh.ArrayFormat)0L);
			arrayMesh.SurfaceSetMaterial(surfaceCount2, ((P_1 != null) ? P_1[item2] : null) ?? P_0.SurfaceGetMaterial(item2));
			arrayMesh.SurfaceSetName(surfaceCount2, P_0.SurfaceGetName(item2));
		}
		return arrayMesh;
	}

	public static void Method18659_A(Node3D P_0, string P_1)
	{
		if (!Enabled || P_0 == null)
		{
			return;
		}
		if (!field17865_A.TryGetValue(P_1, out var value))
		{
			ulong ticksMsec = Time.GetTicksMsec();
			value = Method18661_A(P_0, out var value2, out var value3);
			field17865_A[P_1] = value;
			GD.Print($"[Merge] {P_1}: {value2} surfaces of {value.field17870_A.Count} meshes drawn as {value3} in {value.field17869_A.Count} meshes ({Time.GetTicksMsec() - ticksMsec} ms)");
		}
		foreach (NodePath item in value.field17870_A)
		{
			if (P_0.GetNodeOrNull(item) is MeshInstance3D meshInstance3D)
			{
				meshInstance3D.Visible = false;
			}
		}
		for (int i = 0; i < value.field17869_A.Count; i++)
		{
			Type2208_A type2208_A = value.field17869_A[i];
			P_0.AddChild(new MeshInstance3D
			{
				Name = "Merged_" + i,
				Mesh = type2208_A.field17866_A,
				CastShadow = type2208_A.field17867_A,
				Layers = type2208_A.field17868_A
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
	}

	private static Transform3D Method18660_A(Node3D P_0, Node3D P_1)
	{
		Transform3D transform3D = P_0.Transform;
		Node parent = P_0.GetParent();
		while (parent != null && parent != P_1)
		{
			if (parent is Node3D node3D)
			{
				transform3D = node3D.Transform * transform3D;
			}
			parent = parent.GetParent();
		}
		return transform3D;
	}

	private static Type2209_a Method18661_A(Node3D P_0, out int P_1, out int P_2)
	{
		Type2209_a type2209_a = new Type2209_a();
		System.Collections.Generic.Dictionary<string, Type2210_B> dictionary = new System.Collections.Generic.Dictionary<string, Type2210_B>();
		System.Collections.Generic.Dictionary<string, (Type2208_A, List<Type2210_B>)> dictionary2 = new System.Collections.Generic.Dictionary<string, (Type2208_A, List<Type2210_B>)>();
		P_1 = 0;
		P_2 = 0;
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			if (!(item.Mesh is ArrayMesh arrayMesh) || !item.Visible || item.MaterialOverride != null || item.Skin != null || arrayMesh.GetBlendShapeCount() > 0)
			{
				continue;
			}
			int surfaceCount = arrayMesh.GetSurfaceCount();
			bool flag = surfaceCount > 0;
			for (int i = 0; i < surfaceCount && flag; i++)
			{
				flag = arrayMesh.SurfaceGetPrimitiveType(i) == Mesh.PrimitiveType.Triangles && item.GetSurfaceOverrideMaterial(i) == null && Method18655_a(arrayMesh.SurfaceGetMaterial(i));
			}
			if (flag)
			{
				string text = $"{item.CastShadow} {item.Layers} ";
				if (!dictionary2.TryGetValue(text, out var value))
				{
					value = (dictionary2[text] = (new Type2208_A
					{
						field17866_A = new ArrayMesh(),
						field17867_A = item.CastShadow,
						field17868_A = item.Layers
					}, new List<Type2210_B>()));
					type2209_a.field17869_A.Add(value.Item1);
				}
				Transform3D transform3D = Method18660_A(item, P_0);
				bool flag2 = transform3D.IsEqualApprox(Transform3D.Identity);
				for (int j = 0; j < surfaceCount; j++)
				{
					Material material = arrayMesh.SurfaceGetMaterial(j);
					Color color = ((material is StandardMaterial3D standardMaterial3D) ? standardMaterial3D.AlbedoColor : Colors.White);
					Method18654_A(dictionary, value.Item2, material, text).Method18665_A(arrayMesh.SurfaceGetArrays(j), transform3D, flag2, color);
				}
				P_1 += surfaceCount;
				type2209_a.field17870_A.Add(P_0.GetPathTo(item));
			}
		}
		foreach (var value2 in dictionary2.Values)
		{
			foreach (Type2210_B item2 in value2.Item2)
			{
				item2.Method18666_A(value2.Item1.field17866_A);
			}
			P_2 += value2.Item1.field17866_A.GetSurfaceCount();
		}
		type2209_a.field17869_A.RemoveAll((Type2208_A type2208_A) => type2208_A.field17866_A.GetSurfaceCount() == 0);
		return type2209_a;
	}
}
