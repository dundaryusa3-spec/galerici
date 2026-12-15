using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;

namespace Recovered_A;

[ScriptPath("res://src/Bench/BenchFx.cs")]
public class BenchFx : Node3D
{
	private sealed class Type75_A
	{
		public StandardMaterial3D field847_A;

		public StandardMaterial3D field848_a;

		public Color field849_A;

		public float field850_A;

		public float field851_a;
	}

	public class Type76_a : MethodName
	{
		public static readonly StringName field852_A = "_Process";

		public static readonly StringName field853_a = "IsHighlighted";

		public static readonly StringName field854_B = "ClearHighlights";

		public static readonly StringName field855_b = "MarkerEdge";

		public static readonly StringName field856_C = "Blob";

		public static readonly StringName field857_c = "Track";

		public static readonly StringName field858_D = "ClearTransient";

		public static readonly StringName field859_d = "SoftDot";

		public static readonly StringName field860_E = "ParticleMat";

		public static readonly StringName field861_e = "ScaleCurve";

		public static readonly StringName field862_F = "Fade";

		public static readonly StringName field863_f = "Emitter";

		public static readonly StringName field864_G = "OneShot";

		public static readonly StringName field865_g = "GlintTex";

		public static readonly StringName field866_H = "HeatEmitter";

		public static readonly StringName field867_h = "FlyTo";

		public static readonly StringName field868_I = "Lift";

		public static readonly StringName field869_i = "Slide";

		public static readonly StringName field870_J = "DropInto";
	}

	public class Type77_B : PropertyName
	{
		public static readonly StringName field871_A = "_time";

		public static readonly StringName field872_a = "_markerEdge";
	}

	public class Type78_b : SignalName
	{
	}

	private readonly Dictionary<Color, Type75_A> field835_A = new Dictionary<Color, Type75_A>();

	private readonly Dictionary<Color, Type75_A> field836_a = new Dictionary<Color, Type75_A>();

	private readonly HashSet<Node3D> field837_A = new HashSet<Node3D>();

	private readonly List<Node> field838_A = new List<Node>();

	private readonly List<(MeshInstance3D ring, float radius)> field839_A = new List<(MeshInstance3D, float)>();

	private float field840_A;

	private static Texture2D field841_A;

	public static readonly Color field842_A = new Color("#FFC933");

	private StandardMaterial3D field843_A;

	private static SphereMesh field844_A;

	private readonly Dictionary<(Color, bool), StandardMaterial3D> field845_A = new Dictionary<(Color, bool), StandardMaterial3D>();

	private static Texture2D field846_a;

	public override void _Process(double P_0)
	{
		field840_A += (float)P_0;
		float num = 0.5f + 0.5f * Mathf.Sin(field840_A * 6.2f);
		foreach (Type75_A value in field835_A.Values)
		{
			value.field847_A.AlbedoColor = new Color(value.field849_A, value.field850_A + value.field851_a * num);
			value.field848_a.AlbedoColor = new Color(value.field849_A, 0.55f + 0.45f * num);
		}
		foreach (Type75_A value2 in field836_a.Values)
		{
			value2.field847_A.AlbedoColor = new Color(value2.field849_A, value2.field850_A + value2.field851_a * num);
		}
		for (int num2 = field839_A.Count - 1; num2 >= 0; num2--)
		{
			MeshInstance3D item = field839_A[num2].ring;
			if (!GodotObject.IsInstanceValid(item))
			{
				field839_A.RemoveAt(num2);
			}
			else
			{
				float num3 = 1f + 0.16f * num;
				item.Scale = new Vector3(num3, 0.25f, num3);
			}
		}
	}

	private Type75_A Method686_A(Color P_0)
	{
		if (field835_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		StandardMaterial3D standardMaterial3D = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = P_0,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			CullMode = BaseMaterial3D.CullModeEnum.Front,
			Grow = true,
			GrowAmount = 0.0011f
		};
		StandardMaterial3D field847_A = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = new Color(P_0, 0.3f),
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BlendMode = BaseMaterial3D.BlendModeEnum.Mix,
			NextPass = standardMaterial3D
		};
		value = new Type75_A
		{
			field847_A = field847_A,
			field848_a = standardMaterial3D,
			field849_A = P_0,
			field850_A = 0.2f,
			field851_a = 0.42f
		};
		field835_A[P_0] = value;
		return value;
	}

	public void Method687_A(Node3D P_0, bool P_1, Color? P_2 = null)
	{
		if (P_0 != null && GodotObject.IsInstanceValid(P_0))
		{
			if (P_1)
			{
				Type260_u.Method1926_a(P_0, Method686_A(P_2 ?? field842_A).field847_A);
				field837_A.Add(P_0);
			}
			else
			{
				Type260_u.Method1926_a(P_0, null);
				field837_A.Remove(P_0);
			}
		}
	}

	public bool Method688_A(Node3D P_0)
	{
		if (P_0 != null)
		{
			return field837_A.Contains(P_0);
		}
		return false;
	}

	public void Method689_A()
	{
		foreach (Node3D item in field837_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				Type260_u.Method1926_a(item, null);
			}
		}
		field837_A.Clear();
	}

	private Type75_A Method690_a(Color P_0)
	{
		if (field836_a.TryGetValue(P_0, out var value))
		{
			return value;
		}
		StandardMaterial3D field847_A = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = new Color(P_0, 0.4f),
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			CullMode = BaseMaterial3D.CullModeEnum.Back
		};
		value = new Type75_A
		{
			field847_A = field847_A,
			field849_A = P_0,
			field850_A = 0.16f,
			field851_a = 0.42f
		};
		field836_a[P_0] = value;
		return value;
	}

	public Node3D Method691_A(Node3D P_0, Transform3D? P_1 = null, Color? P_2 = null)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || P_0.GetParent() == null)
		{
			return null;
		}
		if (!(P_0.Duplicate() is Node3D node3D))
		{
			return null;
		}
		node3D.Name = string.Concat(P_0.Name, "_Ghost");
		P_0.GetParent().AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		node3D.Transform = P_1 ?? P_0.Transform;
		node3D.Visible = true;
		Type260_u.Method1926_a(node3D, null);
		Type260_u.Method1925_A(node3D, Method690_a(P_2 ?? field842_A).field847_A);
		Type260_u.Method1927_A(node3D, false);
		field838_A.Add(node3D);
		return node3D;
	}

	private StandardMaterial3D Method692_a()
	{
		StandardMaterial3D standardMaterial3D = field843_A;
		if (standardMaterial3D == null)
		{
			StandardMaterial3D obj = new StandardMaterial3D
			{
				ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
				AlbedoColor = new Color(0.07f, 0.08f, 0.11f, 0.92f),
				Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
				NoDepthTest = true,
				RenderPriority = 1
			};
			StandardMaterial3D standardMaterial3D2 = obj;
			field843_A = obj;
			standardMaterial3D = standardMaterial3D2;
		}
		return standardMaterial3D;
	}

	public Node3D Method693_A(Vector3 P_0, float P_1 = 0.008f, Color? P_2 = null)
	{
		Color c = P_2 ?? field842_A;
		float num = Mathf.Clamp(P_1 * 0.2f, 0.0011f, 0.0019f);
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = "Marker",
			Mesh = new TorusMesh
			{
				InnerRadius = Mathf.Max(0.0005f, P_1 - num),
				OuterRadius = P_1,
				Rings = ((P_1 > 0.02f) ? 56 : 32),
				RingSegments = 6
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		meshInstance3D.MaterialOverride = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoColor = new Color(c, 0.9f),
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			NoDepthTest = true,
			RenderPriority = 2
		};
		float num2 = Mathf.Clamp(num * 0.55f, 0.0006f, 0.001f);
		meshInstance3D.AddChild(new MeshInstance3D
		{
			Name = "Edge",
			Mesh = new TorusMesh
			{
				InnerRadius = Mathf.Max(0.0002f, P_1 - num - num2),
				OuterRadius = P_1 + num2,
				Rings = ((P_1 > 0.02f) ? 56 : 32),
				RingSegments = 6
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			MaterialOverride = Method692_a()
		}, forceReadableName: false, InternalMode.Disabled);
		AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		meshInstance3D.GlobalPosition = P_0;
		meshInstance3D.Scale = new Vector3(1f, 0.25f, 1f);
		field839_A.Add((meshInstance3D, P_1));
		field838_A.Add(meshInstance3D);
		return meshInstance3D;
	}

	public MeshInstance3D Method694_A(Vector3 P_0, float P_1, Color P_2, bool P_3 = true, bool P_4 = false)
	{
		if (field844_A == null)
		{
			field844_A = new SphereMesh
			{
				Radius = 1f,
				Height = 2f,
				RadialSegments = 7,
				Rings = 4
			};
		}
		if (!field845_A.TryGetValue((P_2, P_4), out var value))
		{
			value = new StandardMaterial3D
			{
				AlbedoColor = P_2,
				Roughness = 0.85f
			};
			if (P_2.A < 0.99f)
			{
				value.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
			}
			if (P_4)
			{
				value.EmissionEnabled = true;
				value.Emission = new Color(P_2);
				value.EmissionEnergyMultiplier = 1.6f;
			}
			field845_A[(P_2, P_4)] = value;
		}
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = "Blob",
			Mesh = field844_A,
			MaterialOverride = value,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		meshInstance3D.GlobalPosition = P_0;
		meshInstance3D.Scale = new Vector3(P_1, P_3 ? (P_1 * 0.38f) : P_1, P_1);
		field838_A.Add(meshInstance3D);
		return meshInstance3D;
	}

	public void Method695_A(Node P_0)
	{
		if (P_0 != null)
		{
			field838_A.Add(P_0);
		}
	}

	public void Method696_B()
	{
		Method689_A();
		foreach (Node item in field838_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.QueueFree();
			}
		}
		field838_A.Clear();
		field839_A.Clear();
	}

	private static Texture2D Method697_b()
	{
		if (field841_A != null)
		{
			return field841_A;
		}
		Gradient gradient = new Gradient();
		gradient.SetColor(0, new Color(1f, 1f, 1f));
		gradient.SetColor(1, new Color(1f, 1f, 1f, 0f));
		gradient.AddPoint(0.45f, new Color(1f, 1f, 1f, 0.7f));
		field841_A = new GradientTexture2D
		{
			Gradient = gradient,
			Width = 64,
			Height = 64,
			Fill = GradientTexture2D.FillEnum.Radial,
			FillFrom = new Vector2(0.5f, 0.5f),
			FillTo = new Vector2(1f, 0.5f)
		};
		return field841_A;
	}

	private static StandardMaterial3D Method698_A(bool P_0, bool P_1)
	{
		StandardMaterial3D standardMaterial3D = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			VertexColorUseAsAlbedo = true,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
			BillboardKeepScale = true,
			BlendMode = (BaseMaterial3D.BlendModeEnum)(P_0 ? 1 : 0),
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		if (P_1)
		{
			standardMaterial3D.AlbedoTexture = Method697_b();
		}
		return standardMaterial3D;
	}

	private static Curve Method699_A(float P_0, float P_1, float P_2)
	{
		Curve curve = new Curve();
		curve.AddPoint(new Vector2(0f, P_0), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		curve.AddPoint(new Vector2(0.35f, P_1), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		curve.AddPoint(new Vector2(1f, P_2), 0f, 0f, Curve.TangentMode.Free, Curve.TangentMode.Free);
		return curve;
	}

	private static Gradient Method700_A(Color P_0, Color P_1)
	{
		Gradient gradient = new Gradient();
		gradient.SetColor(0, P_0);
		gradient.SetColor(1, new Color(P_1, 0f));
		gradient.AddPoint(0.6f, new Color(P_1, P_1.A * 0.8f));
		return gradient;
	}

	private CpuParticles3D Method701_A(string P_0, Vector3 P_1, float P_2, bool P_3, bool P_4)
	{
		CpuParticles3D cpuParticles3D = new CpuParticles3D
		{
			Name = P_0,
			Emitting = false,
			LocalCoords = false,
			Mesh = new QuadMesh
			{
				Size = new Vector2(P_2, P_2),
				Material = Method698_A(P_3, P_4)
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		AddChild(cpuParticles3D, forceReadableName: false, InternalMode.Disabled);
		cpuParticles3D.GlobalPosition = P_1;
		return cpuParticles3D;
	}

	private void Method702_A(CpuParticles3D P_0)
	{
		P_0.OneShot = true;
		P_0.Emitting = true;
		Tween tween = P_0.CreateTween();
		tween.TweenInterval(P_0.Lifetime + 0.4);
		tween.TweenCallback(Callable.From(P_0.QueueFree));
	}

	public void Method703_A(Vector3 P_0, int P_1 = 14, Color? P_2 = null)
	{
		Color value = P_2 ?? new Color("#FFD35C");
		CpuParticles3D cpuParticles3D = Method701_A("Sparks", P_0, 0.0034f, true, true);
		cpuParticles3D.Amount = Mathf.Max(1, P_1);
		cpuParticles3D.Lifetime = 0.36;
		cpuParticles3D.Explosiveness = 0.92f;
		cpuParticles3D.Direction = Vector3.Up;
		cpuParticles3D.Spread = 72f;
		cpuParticles3D.InitialVelocityMin = 0.1f;
		cpuParticles3D.InitialVelocityMax = 0.34f;
		cpuParticles3D.Gravity = new Vector3(0f, -1.1f, 0f);
		cpuParticles3D.ScaleAmountMin = 0.55f;
		cpuParticles3D.ScaleAmountMax = 1.35f;
		cpuParticles3D.ScaleAmountCurve = Method699_A(1f, 0.75f, 0.1f);
		cpuParticles3D.ColorRamp = Method700_A(new Color(3.4f, 3f, 1.9f), new Color(value.R * 2.2f, value.G * 1.7f, value.B * 1.1f, value.A));
		Method702_A(cpuParticles3D);
		Method705_A(P_0, value, Mathf.Clamp(0.011f + (float)P_1 * 0.0009f, 0.012f, 0.028f));
	}

	private static Texture2D Method704_C()
	{
		if (field846_a != null)
		{
			return field846_a;
		}
		Image image = Image.CreateEmpty(96, 96, useMipmaps: false, Image.Format.Rgba8);
		float num = Mathf.Cos(0.38f);
		float num2 = Mathf.Sin(0.38f);
		for (int i = 0; i < 96; i++)
		{
			for (int j = 0; j < 96; j++)
			{
				float num3 = ((float)j + 0.5f) / 96f * 2f - 1f;
				float num4 = ((float)i + 0.5f) / 96f * 2f - 1f;
				float num5 = num3 * num - num4 * num2;
				float num6 = num3 * num2 + num4 * num;
				float num7 = num5 * num5 + num6 * num6;
				float num8 = Mathf.Exp((0f - num7) * 26f);
				float num9 = Mathf.Max(0f, 1f - Mathf.Abs(num5));
				float num10 = Mathf.Max(0f, 1f - Mathf.Abs(num6));
				float a = Mathf.Exp((0f - num6) * num6 * 520f) * num9 * num9;
				float b = Mathf.Exp((0f - num5) * num5 * 520f) * num10 * num10;
				float a2 = Mathf.Clamp(num8 + 0.9f * Mathf.Max(a, b), 0f, 1f) * Mathf.Clamp((1f - Mathf.Sqrt(num7)) * 6f, 0f, 1f);
				image.SetPixel(j, i, new Color(1f, 1f, 1f, a2));
			}
		}
		image.GenerateMipmaps();
		field846_a = ImageTexture.CreateFromImage(image);
		return field846_a;
	}

	public void Method705_A(Vector3 P_0, Color? P_1 = null, float P_2 = 0.022f)
	{
		Color color = P_1 ?? new Color("#FFD35C");
		StandardMaterial3D standardMaterial3D = new StandardMaterial3D
		{
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			AlbedoTexture = Method704_C(),
			AlbedoColor = new Color(1f + color.R * 1.6f, 1f + color.G * 1.3f, 0.6f + color.B * 1f),
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			BlendMode = BaseMaterial3D.BlendModeEnum.Add,
			BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
			BillboardKeepScale = true,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled,
			NoDepthTest = true,
			RenderPriority = 3
		};
		MeshInstance3D meshInstance3D = new MeshInstance3D
		{
			Name = "Glint",
			Mesh = new QuadMesh
			{
				Size = Vector2.One,
				Material = standardMaterial3D
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
		meshInstance3D.GlobalPosition = P_0;
		meshInstance3D.Scale = Vector3.One * (P_2 * 0.35f);
		Tween tween = meshInstance3D.CreateTween();
		tween.TweenProperty(meshInstance3D, "scale", Vector3.One * P_2, 0.05000000074505806).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(meshInstance3D, "scale", Vector3.One * (P_2 * 0.15f), 0.20000000298023224).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
		tween.Parallel().TweenProperty(standardMaterial3D, "albedo_color:a", 0f, 0.20000000298023224);
		tween.TweenCallback(Callable.From(meshInstance3D.QueueFree));
	}

	public void Method706_a(Vector3 P_0, int P_1 = 9, Color? P_2 = null)
	{
		CpuParticles3D cpuParticles3D = Method707_A(P_0, P_2);
		cpuParticles3D.Amount = Mathf.Max(1, P_1);
		cpuParticles3D.Explosiveness = 0.7f;
		Method702_A(cpuParticles3D);
	}

	public CpuParticles3D Method707_A(Vector3 P_0, Color? P_1 = null)
	{
		Color color = P_1 ?? new Color(0.86f, 0.86f, 0.9f, 0.34f);
		CpuParticles3D cpuParticles3D = Method701_A("Smoke", P_0, 0.011f, false, true);
		cpuParticles3D.Amount = 14;
		cpuParticles3D.Lifetime = 1.15;
		cpuParticles3D.Direction = Vector3.Up;
		cpuParticles3D.Spread = 16f;
		cpuParticles3D.InitialVelocityMin = 0.025f;
		cpuParticles3D.InitialVelocityMax = 0.06f;
		cpuParticles3D.Gravity = new Vector3(0.004f, 0.03f, 0f);
		cpuParticles3D.ScaleAmountMin = 0.7f;
		cpuParticles3D.ScaleAmountMax = 1.3f;
		cpuParticles3D.ScaleAmountCurve = Method699_A(0.35f, 1f, 1.8f);
		cpuParticles3D.ColorRamp = Method700_A(color, color);
		cpuParticles3D.AngleMin = 0f;
		cpuParticles3D.AngleMax = 360f;
		field838_A.Add(cpuParticles3D);
		return cpuParticles3D;
	}

	public void Method708_A(Vector3 P_0, int P_1 = 12, Color? P_2 = null, Vector3? P_3 = null)
	{
		Color color = P_2 ?? new Color(0.78f, 0.72f, 0.62f, 0.9f);
		CpuParticles3D cpuParticles3D = Method701_A("Dust", P_0, 0.0022f, false, true);
		cpuParticles3D.Amount = Mathf.Max(1, P_1);
		cpuParticles3D.Lifetime = 0.5;
		cpuParticles3D.Explosiveness = 0.9f;
		Vector3 vector = P_3 ?? Vector3.Up;
		cpuParticles3D.Direction = ((vector.LengthSquared() < 1E-06f) ? Vector3.Up : vector.Normalized());
		cpuParticles3D.Spread = ((!P_3.HasValue) ? 80 : 35);
		cpuParticles3D.InitialVelocityMin = 0.06f;
		cpuParticles3D.InitialVelocityMax = 0.2f;
		cpuParticles3D.Gravity = new Vector3(0f, -0.55f, 0f);
		cpuParticles3D.ScaleAmountMin = 0.6f;
		cpuParticles3D.ScaleAmountMax = 1.6f;
		cpuParticles3D.ScaleAmountCurve = Method699_A(1f, 1f, 0.3f);
		cpuParticles3D.ColorRamp = Method700_A(color, color);
		Method702_A(cpuParticles3D);
	}

	public CpuParticles3D Method709_A(Vector3 P_0)
	{
		Color color = new Color(1f, 0.62f, 0.25f, 0.22f);
		CpuParticles3D cpuParticles3D = Method701_A("Heat", P_0, 0.014f, true, true);
		cpuParticles3D.Amount = 18;
		cpuParticles3D.Lifetime = 0.7;
		cpuParticles3D.Direction = Vector3.Up;
		cpuParticles3D.Spread = 28f;
		cpuParticles3D.InitialVelocityMin = 0.03f;
		cpuParticles3D.InitialVelocityMax = 0.08f;
		cpuParticles3D.Gravity = new Vector3(0f, 0.05f, 0f);
		cpuParticles3D.ScaleAmountMin = 0.6f;
		cpuParticles3D.ScaleAmountMax = 1.4f;
		cpuParticles3D.ScaleAmountCurve = Method699_A(0.4f, 1f, 1.5f);
		cpuParticles3D.ColorRamp = Method700_A(color, new Color(1f, 0.85f, 0.5f, 0.12f));
		field838_A.Add(cpuParticles3D);
		return cpuParticles3D;
	}

	public Tween Method710_A(Node3D P_0, Vector3 P_1, float P_2 = 0.45f, float P_3 = 0.035f, float P_4 = 0f)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return null;
		}
		Vector3 field874_A = P_0.GlobalPosition;
		Vector3 field878_B = P_0.Rotation;
		Tween tween = P_0.CreateTween();
		tween.TweenMethod(Callable.From(delegate(float num2)
		{
			if (GodotObject.IsInstanceValid(P_0))
			{
				float num = Type1078_Z.Method10155_B(num2);
				P_0.GlobalPosition = field874_A.Lerp(P_1, num) + Vector3.Up * (P_3 * 4f * num2 * (1f - num2));
				if (P_4 != 0f)
				{
					P_0.Rotation = field878_B + new Vector3(0f, (float)Math.PI * 2f * P_4 * num, 0f);
				}
			}
		}), 0f, 1f, Mathf.Max(0.01f, P_2));
		return tween;
	}

	public Tween Method711_A(Node3D P_0, float P_1 = 0.02f, float P_2 = 0.25f)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return null;
		}
		Tween tween = P_0.CreateTween();
		tween.TweenProperty(P_0, "global_position:y", P_0.GlobalPosition.Y + P_1, Mathf.Max(0.01f, P_2)).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		return tween;
	}

	public Tween Method712_A(Node3D P_0, Vector3 P_1, float P_2 = 0.4f)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return null;
		}
		Tween tween = P_0.CreateTween();
		tween.TweenProperty(P_0, "global_position", P_0.GlobalPosition + P_1, Mathf.Max(0.01f, P_2)).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.InOut);
		return tween;
	}

	public Tween Method713_A(Node3D P_0, Transform3D P_1, float P_2 = 0.28f)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return null;
		}
		Transform3D field880_A = P_0.Transform;
		Tween tween = P_0.CreateTween();
		tween.TweenMethod(Callable.From(delegate(float weight)
		{
			if (GodotObject.IsInstanceValid(P_0))
			{
				P_0.Transform = field880_A.InterpolateWith(P_1, weight);
			}
		}), 0f, 1f, Mathf.Max(0.01f, P_2)).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		return tween;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(19)
		{
			new MethodInfo(Type76_a.field852_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field853_a, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type76_a.field854_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type76_a.field855_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StandardMaterial3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type76_a.field856_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MeshInstance3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "flat", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "glow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field857_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "n", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(Type76_a.field858_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type76_a.field859_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2D"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type76_a.field860_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StandardMaterial3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "additive", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "soft", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field861_e, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Curve"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "mid", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field862_F, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Gradient"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field863_f, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CPUParticles3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "additive", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "soft", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field864_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "p", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CPUParticles3D"), exported: false)
			}, null),
			new MethodInfo(Type76_a.field865_g, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2D"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type76_a.field866_H, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CPUParticles3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "world", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field867_h, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Tween"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "part", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "worldTarget", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "arc", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "spinTurns", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field868_I, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Tween"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "part", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Float, "height", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field869_i, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Tween"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "part", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "worldOffset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type76_a.field870_J, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Tween"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "part", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Transform3D, "localTarget", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type76_a.field852_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type76_a.field853_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method688_A(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type76_a.field854_B && P_1.Count == 0)
		{
			Method689_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type76_a.field855_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method692_a());
			return true;
		}
		if (method == Type76_a.field856_C && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<MeshInstance3D>(Method694_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4])));
			return true;
		}
		if (method == Type76_a.field857_c && P_1.Count == 1)
		{
			Method695_A(VariantUtils.ConvertTo<Node>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type76_a.field858_D && P_1.Count == 0)
		{
			Method696_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type76_a.field859_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method697_b());
			return true;
		}
		if (method == Type76_a.field860_E && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method698_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1])));
			return true;
		}
		if (method == Type76_a.field861_e && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Curve>(Method699_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type76_a.field862_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Gradient>(Method700_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type76_a.field863_f && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<CpuParticles3D>(Method701_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<bool>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4])));
			return true;
		}
		if (method == Type76_a.field864_G && P_1.Count == 1)
		{
			Method702_A(VariantUtils.ConvertTo<CpuParticles3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type76_a.field865_g && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method704_C());
			return true;
		}
		if (method == Type76_a.field866_H && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<CpuParticles3D>(Method709_A(VariantUtils.ConvertTo<Vector3>(in P_1[0])));
			return true;
		}
		if (method == Type76_a.field867_h && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Tween>(Method710_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4])));
			return true;
		}
		if (method == Type76_a.field868_I && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Tween>(Method711_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type76_a.field869_i && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Tween>(Method712_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type76_a.field870_J && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Tween>(Method713_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]), VariantUtils.ConvertTo<Transform3D>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method716_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type76_a.field859_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method697_b());
			return true;
		}
		if (method == Type76_a.field860_E && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StandardMaterial3D>(Method698_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1])));
			return true;
		}
		if (method == Type76_a.field861_e && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Curve>(Method699_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type76_a.field862_F && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Gradient>(Method700_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type76_a.field865_g && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Texture2D>(Method704_C());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type76_a.field852_A)
		{
			return true;
		}
		if (method == Type76_a.field853_a)
		{
			return true;
		}
		if (method == Type76_a.field854_B)
		{
			return true;
		}
		if (method == Type76_a.field855_b)
		{
			return true;
		}
		if (method == Type76_a.field856_C)
		{
			return true;
		}
		if (method == Type76_a.field857_c)
		{
			return true;
		}
		if (method == Type76_a.field858_D)
		{
			return true;
		}
		if (method == Type76_a.field859_d)
		{
			return true;
		}
		if (method == Type76_a.field860_E)
		{
			return true;
		}
		if (method == Type76_a.field861_e)
		{
			return true;
		}
		if (method == Type76_a.field862_F)
		{
			return true;
		}
		if (method == Type76_a.field863_f)
		{
			return true;
		}
		if (method == Type76_a.field864_G)
		{
			return true;
		}
		if (method == Type76_a.field865_g)
		{
			return true;
		}
		if (method == Type76_a.field866_H)
		{
			return true;
		}
		if (method == Type76_a.field867_h)
		{
			return true;
		}
		if (method == Type76_a.field868_I)
		{
			return true;
		}
		if (method == Type76_a.field869_i)
		{
			return true;
		}
		if (method == Type76_a.field870_J)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type77_B.field871_A)
		{
			field840_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type77_B.field872_a)
		{
			field843_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type77_B.field871_A)
		{
			value = VariantUtils.CreateFrom(in field840_A);
			return true;
		}
		if (name == Type77_B.field872_a)
		{
			value = VariantUtils.CreateFrom(in field843_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type77_B.field871_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type77_B.field872_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type77_B.field871_A, Variant.From(in field840_A));
		P_0.AddProperty(Type77_B.field872_a, Variant.From(in field843_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type77_B.field871_A, out var value))
		{
			field840_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type77_B.field872_a, out var value2))
		{
			field843_A = value2.As<StandardMaterial3D>();
		}
	}
}
