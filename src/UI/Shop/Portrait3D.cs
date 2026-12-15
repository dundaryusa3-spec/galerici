using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;

namespace Recovered_D;

[ScriptPath("res://src/UI/Shop/Portrait3D.cs")]
public class Portrait3D : Control
{
	public class Type1952_A : MethodName
	{
		public static readonly StringName field16721_A = "BackdropFor";

		public static readonly StringName field16722_a = "FigureCoverage";

		public static readonly StringName field16723_B = "_Ready";

		public static readonly StringName field16724_b = "Report";

		public static readonly StringName field16725_C = "Build3D";

		public static readonly StringName field16726_c = "OnResized";

		public static readonly StringName field16727_D = "Nod";

		public static readonly StringName field16728_d = "ShakeHead";

		public static readonly StringName field16729_E = "Cheer";

		public static readonly StringName field16730_e = "_Process";

		public static readonly StringName field16731_F = "_Draw";
	}

	public class Type1953_a : PropertyName
	{
		public static readonly StringName field16732_A = "IsFallback";

		public static readonly StringName field16733_a = "ModelPath";

		public static readonly StringName field16734_B = "DisplayName";

		public static readonly StringName field16735_b = "Backdrop";

		public static readonly StringName field16736_C = "RenderScale";

		public static readonly StringName field16737_c = "BaseYaw";

		public static readonly StringName field16738_D = "_vp";

		public static readonly StringName field16739_d = "_view";

		public static readonly StringName field16740_E = "_pivot";

		public static readonly StringName field16741_e = "_model";

		public static readonly StringName field16742_F = "_head";

		public static readonly StringName field16743_f = "_neck";

		public static readonly StringName field16744_G = "_spine";

		public static readonly StringName field16745_g = "_cam";

		public static readonly StringName field16746_H = "_fallback";

		public static readonly StringName field16747_h = "_t";

		public static readonly StringName field16748_I = "_nod";

		public static readonly StringName field16749_i = "_shake";

		public static readonly StringName field16750_J = "_cheer";

		public static readonly StringName field16751_j = "_headRest";

		public static readonly StringName field16752_K = "_neckRest";

		public static readonly StringName field16753_k = "_spineRest";

		public static readonly StringName field16754_L = "_lookIn";

		public static readonly StringName field16755_l = "_lookedTwice";

		public static readonly StringName field16756_M = "_why";
	}

	public class Type1954_B : SignalName
	{
	}

	public string field16695_A;

	public string field16696_a = "";

	public Color field16697_A = new Color("#5B86B8");

	public float field16698_A = 2f;

	public float field16699_a = -16f;

	private SubViewport field16700_A;

	private TextureRect field16701_A;

	private Node3D field16702_A;

	private Node3D field16703_a;

	private Node3D field16704_B;

	private Node3D field16705_b;

	private Node3D field16706_C;

	private Camera3D field16707_A;

	private bool field16708_A;

	private double field16709_A;

	private float field16710_B;

	private float field16711_b;

	private float field16712_C;

	private Vector3 field16713_A;

	private Vector3 field16714_a;

	private Vector3 field16715_B;

	public const string field16716_B = "user://portrait_log.txt";

	private static readonly bool field16717_a = OS.HasFeature("android") && OS.IsDebugBuild();

	private double field16718_a = 0.7;

	private bool field16719_B;

	private string field16720_b = "";

	public bool IsFallback => field16708_A;

	public static Color Method17248_A(int P_0)
	{
		Color[] array = new Color[5]
		{
			new Color("#5B86B8"),
			new Color("#B9574C"),
			new Color("#4F8F86"),
			new Color("#7A6FA8"),
			new Color("#C08A3E")
		};
		return array[(P_0 % array.Length + array.Length) % array.Length];
	}

	public Portrait3D()
	{
	}

	public Portrait3D(Type862_z P_0, Vector2 P_1)
	{
		field16695_A = P_0?.Model;
		field16696_a = P_0?.Name ?? "";
		field16697_A = Method17248_A(P_0?.Id ?? 0);
		base.CustomMinimumSize = P_1;
	}

	public float Method17252_A()
	{
		if (field16708_A || field16700_A == null || !GodotObject.IsInstanceValid(field16700_A))
		{
			return -1f;
		}
		Image image = field16700_A.GetTexture()?.GetImage();
		if (image == null || image.GetWidth() < 8 || image.GetHeight() < 8)
		{
			return -1f;
		}
		Color pixel = image.GetPixel(2, 2);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 24; j++)
			{
				Color pixel2 = image.GetPixel((int)(((float)j + 0.5f) / 24f * (float)image.GetWidth()), (int)(((float)i + 0.5f) / 24f * (float)image.GetHeight()));
				num2++;
				if (Mathf.Abs(pixel2.R - pixel.R) + Mathf.Abs(pixel2.G - pixel.G) + Mathf.Abs(pixel2.B - pixel.B) > 0.12f)
				{
					num++;
				}
			}
		}
		return (float)num / (float)num2;
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (base.CustomMinimumSize == Vector2.Zero)
		{
			base.CustomMinimumSize = new Vector2(260f, 300f);
		}
		try
		{
			Method17255_a();
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Portrait3D] falling back to badge: " + ex.Message);
			field16708_A = true;
			field16720_b = ex.Message;
			if (field16700_A != null && GodotObject.IsInstanceValid(field16700_A))
			{
				field16700_A.QueueFree();
				field16700_A = null;
			}
			if (field16701_A != null && GodotObject.IsInstanceValid(field16701_A))
			{
				field16701_A.QueueFree();
				field16701_A = null;
			}
		}
		base.Resized += Method17256_B;
		QueueRedraw();
	}

	private void Method17254_A(string P_0)
	{
		float num = Method17252_A();
		bool flag = field16708_A || num < 0.15f;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		InlineArray14<object> buffer = default(InlineArray14<object>);
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 0) = (flag ? "BAD" : "ok");
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 1) = P_0;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 2) = field16696_a;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 3) = (string.IsNullOrEmpty(field16695_A) ? "(none)" : field16695_A.GetFile());
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 4) = field16708_A;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 5) = ((field16720_b.Length > 0) ? (" (" + field16720_b + ")") : "");
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 6) = num;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 7) = ((field16700_A != null && GodotObject.IsInstanceValid(field16700_A)) ? field16700_A.Size.ToString() : "-");
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 8) = base.Size;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 9) = IsVisibleInTree();
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 10) = Type841_x.State?.Day ?? 0;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 11) = Type841_x.State?.Minute ?? 0f;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 12) = Time.GetTicksMsec() / 1000;
		Type2251_K.Method19078_a<InlineArray14<object>, object>(ref buffer, 13) = (double)OS.GetStaticMemoryUsage() / 1048576.0;
		string text = string.Format(invariantCulture, "[Portrait3D] {0} {1} '{2}' model={3} fallback={4}{5} coverage={6:0.00} vp={7} size={8} visible={9} day={10} minute={11:0} up={12}s static={13:0}MB", Type2251_K.Method19077_A<InlineArray14<object>, object>(in buffer, 14));
		if (flag)
		{
			GD.PushWarning(text);
		}
		else
		{
			GD.Print(text);
		}
		try
		{
			bool flag2 = FileAccess.FileExists("user://portrait_log.txt");
			using FileAccess fileAccess = FileAccess.Open("user://portrait_log.txt", (FileAccess.ModeFlags)(flag2 ? 3 : 2));
			if (fileAccess == null)
			{
				return;
			}
			if (flag2 && fileAccess.GetLength() > 200000)
			{
				fileAccess.Resize(0L);
			}
			fileAccess.SeekEnd(0L);
			fileAccess.StoreLine(Time.GetDatetimeStringFromSystem() + " " + text);
		}
		catch (Exception)
		{
		}
		if (flag && !field16708_A && !field16719_B)
		{
			field16719_B = true;
			field16718_a = 2.0;
		}
	}

	private void Method17255_a()
	{
		if (string.IsNullOrEmpty(field16695_A))
		{
			field16708_A = true;
			field16720_b = "no model path";
			return;
		}
		Node3D node3D = Type1080_A.Method10167_A(field16695_A);
		if (node3D == null)
		{
			field16708_A = true;
			field16720_b = "scene not loaded";
			return;
		}
		Type2207_c.Method18656_A(node3D);
		Vector2 customMinimumSize = base.CustomMinimumSize;
		SubViewport obj = new SubViewport
		{
			OwnWorld3D = true,
			TransparentBg = false
		};
		bool num;
		if (Type2248_i.field18707_F < 0)
		{
			if (!Type976_p.PhoneBuild)
			{
				goto IL_009a;
			}
			num = (Type841_x.Settings?.Quality ?? 2) > 0;
		}
		else
		{
			num = Type2248_i.field18707_F != 0;
		}
		if (num)
		{
			goto IL_009a;
		}
		long msaa3D = 0L;
		goto IL_009c;
		IL_009a:
		msaa3D = 2L;
		goto IL_009c;
		IL_009c:
		obj.Msaa3D = (Viewport.Msaa)msaa3D;
		obj.Size = new Vector2I(Mathf.Max(16, Mathf.RoundToInt(customMinimumSize.X * field16698_A)), Mathf.Max(16, Mathf.RoundToInt(customMinimumSize.Y * field16698_A)));
		obj.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
		obj.HandleInputLocally = false;
		obj.GuiDisableInput = true;
		obj.PositionalShadowAtlasSize = 0;
		field16700_A = obj;
		AddChild(field16700_A, forceReadableName: false, InternalMode.Disabled);
		field16702_A = new Node3D
		{
			Name = "Pivot"
		};
		field16700_A.AddChild(field16702_A, forceReadableName: false, InternalMode.Disabled);
		field16703_a = node3D;
		field16702_A.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		field16702_A.RotationDegrees = new Vector3(0f, field16699_a, 0f);
		field16704_B = node3D.Method10163_a("Head");
		field16705_b = node3D.Method10163_a("Neck");
		field16706_C = node3D.Method10163_a("Spine");
		if (field16704_B != null)
		{
			field16713_A = field16704_B.Rotation;
		}
		if (field16705_b != null)
		{
			field16714_a = field16705_b.Rotation;
		}
		if (field16706_C != null)
		{
			field16715_B = field16706_C.Rotation;
		}
		float num2 = ((field16704_B != null) ? field16704_B.GlobalPosition.Y : 1.5f);
		Vector3 vector = new Vector3(0f, num2 + 0.05f, 0f);
		float num3 = 0.305f;
		float num4 = customMinimumSize.X / Mathf.Max(1f, customMinimumSize.Y);
		if (num4 < 0.86f)
		{
			num3 = 0.2623f / num4;
		}
		float z = num3 / Mathf.Tan(Mathf.DegToRad(11f));
		field16707_A = new Camera3D
		{
			Fov = 22f,
			Near = 0.05f,
			Far = 20f,
			Current = true
		};
		field16700_A.AddChild(field16707_A, forceReadableName: false, InternalMode.Disabled);
		field16707_A.LookAtFromPosition(vector + new Vector3(0f, 0.05f, z), vector, Vector3.Up);
		Godot.Environment environment = new Godot.Environment
		{
			BackgroundMode = Godot.Environment.BGMode.Color,
			BackgroundColor = field16697_A,
			AmbientLightSource = Godot.Environment.AmbientSource.Color,
			AmbientLightColor = new Color("#C7CEDF"),
			AmbientLightEnergy = 0.62f,
			TonemapMode = Godot.Environment.ToneMapper.Filmic
		};
		field16707_A.Environment = environment;
		DirectionalLight3D directionalLight3D = new DirectionalLight3D
		{
			LightColor = new Color("#FFF0DC"),
			LightEnergy = 1.25f,
			ShadowEnabled = false
		};
		field16700_A.AddChild(directionalLight3D, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D.RotationDegrees = new Vector3(-32f, -38f, 0f);
		DirectionalLight3D directionalLight3D2 = new DirectionalLight3D
		{
			LightColor = new Color("#BFD2F2"),
			LightEnergy = 0.38f,
			ShadowEnabled = false
		};
		field16700_A.AddChild(directionalLight3D2, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D2.RotationDegrees = new Vector3(-10f, 55f, 0f);
		DirectionalLight3D directionalLight3D3 = new DirectionalLight3D
		{
			LightColor = new Color("#FFE2B8"),
			LightEnergy = 0.5f,
			ShadowEnabled = false
		};
		field16700_A.AddChild(directionalLight3D3, forceReadableName: false, InternalMode.Disabled);
		directionalLight3D3.RotationDegrees = new Vector3(-25f, 165f, 0f);
		field16701_A = new TextureRect
		{
			Texture = field16700_A.GetTexture(),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.Scale,
			MouseFilter = MouseFilterEnum.Ignore,
			TextureFilter = TextureFilterEnum.Linear
		};
		Type1419_p.Method14083_A(field16701_A);
		AddChild(field16701_A, forceReadableName: false, InternalMode.Disabled);
		Type1955_O type1955_O = new Type1955_O
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(type1955_O);
		AddChild(type1955_O, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method17256_B()
	{
		if (field16700_A != null && base.Size.X > 4f && base.Size.Y > 4f)
		{
			field16700_A.Size = new Vector2I(Mathf.RoundToInt(base.Size.X * field16698_A), Mathf.RoundToInt(base.Size.Y * field16698_A));
		}
		QueueRedraw();
	}

	public void Method17257_b()
	{
		field16710_B = 1f;
	}

	public void Method17258_C()
	{
		field16711_b = 1f;
	}

	public void Method17259_c()
	{
		field16712_C = 1f;
	}

	public override void _Process(double P_0)
	{
		if (field16717_a && field16718_a > 0.0)
		{
			field16718_a -= P_0;
			if (field16718_a <= 0.0)
			{
				Method17254_A(field16719_B ? "second look" : "first look");
			}
		}
		if (!field16708_A && field16702_A != null)
		{
			float num = (float)P_0;
			field16709_A += P_0;
			float num2 = (float)field16709_A;
			field16710_B = Mathf.Max(0f, field16710_B - num * 1.25f);
			field16711_b = Mathf.Max(0f, field16711_b - num * 1.1f);
			field16712_C = Mathf.Max(0f, field16712_C - num * 1.4f);
			float num3 = Mathf.Sin(num2 * 0.8f) * 3.2f + Mathf.Sin(num2 * 0.37f + 1.3f) * 1.6f;
			float num4 = Mathf.Abs(Mathf.Sin(field16712_C * (float)Math.PI * 2.5f)) * 0.035f * field16712_C;
			field16702_A.RotationDegrees = new Vector3(0f, field16699_a + num3, Mathf.Sin(num2 * 0.6f) * 0.7f);
			field16702_A.Position = new Vector3(0f, Mathf.Sin(num2 * 1.7f) * 0.0035f + num4, 0f);
			if (field16706_C != null)
			{
				field16706_C.Rotation = field16715_B + new Vector3(Mathf.Sin(num2 * 1.7f) * 0.012f, 0f, 0f);
			}
			if (field16704_B != null)
			{
				float num5 = Mathf.Sin(field16710_B * (float)Math.PI * 3f) * 0.26f * field16710_B;
				float num6 = Mathf.Sin(field16711_b * (float)Math.PI * 5f) * 0.34f * field16711_b;
				field16704_B.Rotation = field16713_A + new Vector3(num5 + Mathf.Sin(num2 * 0.9f + 0.6f) * 0.025f, num6 + Mathf.Sin(num2 * 0.5f) * 0.06f, Mathf.Sin(num2 * 0.43f) * 0.02f);
			}
		}
	}

	public override void _Draw()
	{
		if (field16708_A)
		{
			Rect2 rect = new Rect2(Vector2.Zero, base.Size);
			DrawRect(rect, field16697_A);
			Vector2 vector = base.Size * new Vector2(0.5f, 0.56f);
			float num = Mathf.Min(base.Size.X, base.Size.Y) * 0.34f;
			DrawRect(new Rect2(0f, base.Size.Y * 0.62f, base.Size.X, base.Size.Y * 0.38f), new Color(0f, 0f, 0f, 0.08f));
			Rect2 rect2 = new Rect2(vector.X - num * 1.25f, vector.Y - num * 1.05f, num * 2.5f, num * 2.5f);
			Type1472_V.Method14352_A(this, Type1472_V.Kind.Person, rect2, new Color(1f, 1f, 1f, 0.2f));
			DrawCircle(vector + new Vector2(0f, 4f), num * 0.62f, new Color(0f, 0f, 0f, 0.18f));
			DrawCircle(vector, num * 0.62f, Type1419_p.field13936_a);
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, Type2049_R.Method17865_a(field16696_a), vector, Mathf.RoundToInt(num * 0.78f), field16697_A.Darkened(0.35f));
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type1952_A.field16721_A, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1952_A.field16722_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16723_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16724_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "stage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1952_A.field16725_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16726_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16727_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16728_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16729_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1952_A.field16730_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1952_A.field16731_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1952_A.field16721_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method17248_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1952_A.field16722_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method17252_A());
			return true;
		}
		if (method == Type1952_A.field16723_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16724_b && P_1.Count == 1)
		{
			Method17254_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16725_C && P_1.Count == 0)
		{
			Method17255_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16726_c && P_1.Count == 0)
		{
			Method17256_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16727_D && P_1.Count == 0)
		{
			Method17257_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16728_d && P_1.Count == 0)
		{
			Method17258_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16729_E && P_1.Count == 0)
		{
			Method17259_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16730_e && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1952_A.field16731_F && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17264_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1952_A.field16721_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method17248_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1952_A.field16721_A)
		{
			return true;
		}
		if (method == Type1952_A.field16722_a)
		{
			return true;
		}
		if (method == Type1952_A.field16723_B)
		{
			return true;
		}
		if (method == Type1952_A.field16724_b)
		{
			return true;
		}
		if (method == Type1952_A.field16725_C)
		{
			return true;
		}
		if (method == Type1952_A.field16726_c)
		{
			return true;
		}
		if (method == Type1952_A.field16727_D)
		{
			return true;
		}
		if (method == Type1952_A.field16728_d)
		{
			return true;
		}
		if (method == Type1952_A.field16729_E)
		{
			return true;
		}
		if (method == Type1952_A.field16730_e)
		{
			return true;
		}
		if (method == Type1952_A.field16731_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1953_a.field16733_a)
		{
			field16695_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1953_a.field16734_B)
		{
			field16696_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1953_a.field16735_b)
		{
			field16697_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type1953_a.field16736_C)
		{
			field16698_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1953_a.field16737_c)
		{
			field16699_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1953_a.field16738_D)
		{
			field16700_A = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == Type1953_a.field16739_d)
		{
			field16701_A = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == Type1953_a.field16740_E)
		{
			field16702_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16741_e)
		{
			field16703_a = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16742_F)
		{
			field16704_B = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16743_f)
		{
			field16705_b = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16744_G)
		{
			field16706_C = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16745_g)
		{
			field16707_A = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == Type1953_a.field16746_H)
		{
			field16708_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1953_a.field16747_h)
		{
			field16709_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1953_a.field16748_I)
		{
			field16710_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1953_a.field16749_i)
		{
			field16711_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1953_a.field16750_J)
		{
			field16712_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1953_a.field16751_j)
		{
			field16713_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1953_a.field16752_K)
		{
			field16714_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1953_a.field16753_k)
		{
			field16715_B = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type1953_a.field16754_L)
		{
			field16718_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1953_a.field16755_l)
		{
			field16719_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1953_a.field16756_M)
		{
			field16720_b = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1953_a.field16732_A)
		{
			value = VariantUtils.CreateFrom<bool>(IsFallback);
			return true;
		}
		if (name == Type1953_a.field16733_a)
		{
			value = VariantUtils.CreateFrom(in field16695_A);
			return true;
		}
		if (name == Type1953_a.field16734_B)
		{
			value = VariantUtils.CreateFrom(in field16696_a);
			return true;
		}
		if (name == Type1953_a.field16735_b)
		{
			value = VariantUtils.CreateFrom(in field16697_A);
			return true;
		}
		if (name == Type1953_a.field16736_C)
		{
			value = VariantUtils.CreateFrom(in field16698_A);
			return true;
		}
		if (name == Type1953_a.field16737_c)
		{
			value = VariantUtils.CreateFrom(in field16699_a);
			return true;
		}
		if (name == Type1953_a.field16738_D)
		{
			value = VariantUtils.CreateFrom(in field16700_A);
			return true;
		}
		if (name == Type1953_a.field16739_d)
		{
			value = VariantUtils.CreateFrom(in field16701_A);
			return true;
		}
		if (name == Type1953_a.field16740_E)
		{
			value = VariantUtils.CreateFrom(in field16702_A);
			return true;
		}
		if (name == Type1953_a.field16741_e)
		{
			value = VariantUtils.CreateFrom(in field16703_a);
			return true;
		}
		if (name == Type1953_a.field16742_F)
		{
			value = VariantUtils.CreateFrom(in field16704_B);
			return true;
		}
		if (name == Type1953_a.field16743_f)
		{
			value = VariantUtils.CreateFrom(in field16705_b);
			return true;
		}
		if (name == Type1953_a.field16744_G)
		{
			value = VariantUtils.CreateFrom(in field16706_C);
			return true;
		}
		if (name == Type1953_a.field16745_g)
		{
			value = VariantUtils.CreateFrom(in field16707_A);
			return true;
		}
		if (name == Type1953_a.field16746_H)
		{
			value = VariantUtils.CreateFrom(in field16708_A);
			return true;
		}
		if (name == Type1953_a.field16747_h)
		{
			value = VariantUtils.CreateFrom(in field16709_A);
			return true;
		}
		if (name == Type1953_a.field16748_I)
		{
			value = VariantUtils.CreateFrom(in field16710_B);
			return true;
		}
		if (name == Type1953_a.field16749_i)
		{
			value = VariantUtils.CreateFrom(in field16711_b);
			return true;
		}
		if (name == Type1953_a.field16750_J)
		{
			value = VariantUtils.CreateFrom(in field16712_C);
			return true;
		}
		if (name == Type1953_a.field16751_j)
		{
			value = VariantUtils.CreateFrom(in field16713_A);
			return true;
		}
		if (name == Type1953_a.field16752_K)
		{
			value = VariantUtils.CreateFrom(in field16714_a);
			return true;
		}
		if (name == Type1953_a.field16753_k)
		{
			value = VariantUtils.CreateFrom(in field16715_B);
			return true;
		}
		if (name == Type1953_a.field16754_L)
		{
			value = VariantUtils.CreateFrom(in field16718_a);
			return true;
		}
		if (name == Type1953_a.field16755_l)
		{
			value = VariantUtils.CreateFrom(in field16719_B);
			return true;
		}
		if (name == Type1953_a.field16756_M)
		{
			value = VariantUtils.CreateFrom(in field16720_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1953_a.field16733_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1953_a.field16734_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1953_a.field16735_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16736_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16737_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16738_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16739_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16740_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16741_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16742_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16743_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16744_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1953_a.field16745_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1953_a.field16746_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16747_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16748_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16749_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16750_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1953_a.field16751_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1953_a.field16752_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type1953_a.field16753_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1953_a.field16732_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1953_a.field16754_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1953_a.field16755_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1953_a.field16756_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1953_a.field16733_a, Variant.From(in field16695_A));
		P_0.AddProperty(Type1953_a.field16734_B, Variant.From(in field16696_a));
		P_0.AddProperty(Type1953_a.field16735_b, Variant.From(in field16697_A));
		P_0.AddProperty(Type1953_a.field16736_C, Variant.From(in field16698_A));
		P_0.AddProperty(Type1953_a.field16737_c, Variant.From(in field16699_a));
		P_0.AddProperty(Type1953_a.field16738_D, Variant.From(in field16700_A));
		P_0.AddProperty(Type1953_a.field16739_d, Variant.From(in field16701_A));
		P_0.AddProperty(Type1953_a.field16740_E, Variant.From(in field16702_A));
		P_0.AddProperty(Type1953_a.field16741_e, Variant.From(in field16703_a));
		P_0.AddProperty(Type1953_a.field16742_F, Variant.From(in field16704_B));
		P_0.AddProperty(Type1953_a.field16743_f, Variant.From(in field16705_b));
		P_0.AddProperty(Type1953_a.field16744_G, Variant.From(in field16706_C));
		P_0.AddProperty(Type1953_a.field16745_g, Variant.From(in field16707_A));
		P_0.AddProperty(Type1953_a.field16746_H, Variant.From(in field16708_A));
		P_0.AddProperty(Type1953_a.field16747_h, Variant.From(in field16709_A));
		P_0.AddProperty(Type1953_a.field16748_I, Variant.From(in field16710_B));
		P_0.AddProperty(Type1953_a.field16749_i, Variant.From(in field16711_b));
		P_0.AddProperty(Type1953_a.field16750_J, Variant.From(in field16712_C));
		P_0.AddProperty(Type1953_a.field16751_j, Variant.From(in field16713_A));
		P_0.AddProperty(Type1953_a.field16752_K, Variant.From(in field16714_a));
		P_0.AddProperty(Type1953_a.field16753_k, Variant.From(in field16715_B));
		P_0.AddProperty(Type1953_a.field16754_L, Variant.From(in field16718_a));
		P_0.AddProperty(Type1953_a.field16755_l, Variant.From(in field16719_B));
		P_0.AddProperty(Type1953_a.field16756_M, Variant.From(in field16720_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1953_a.field16733_a, out var value))
		{
			field16695_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16734_B, out var value2))
		{
			field16696_a = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16735_b, out var value3))
		{
			field16697_A = value3.As<Color>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16736_C, out var value4))
		{
			field16698_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16737_c, out var value5))
		{
			field16699_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16738_D, out var value6))
		{
			field16700_A = value6.As<SubViewport>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16739_d, out var value7))
		{
			field16701_A = value7.As<TextureRect>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16740_E, out var value8))
		{
			field16702_A = value8.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16741_e, out var value9))
		{
			field16703_a = value9.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16742_F, out var value10))
		{
			field16704_B = value10.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16743_f, out var value11))
		{
			field16705_b = value11.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16744_G, out var value12))
		{
			field16706_C = value12.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16745_g, out var value13))
		{
			field16707_A = value13.As<Camera3D>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16746_H, out var value14))
		{
			field16708_A = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16747_h, out var value15))
		{
			field16709_A = value15.As<double>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16748_I, out var value16))
		{
			field16710_B = value16.As<float>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16749_i, out var value17))
		{
			field16711_b = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16750_J, out var value18))
		{
			field16712_C = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16751_j, out var value19))
		{
			field16713_A = value19.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16752_K, out var value20))
		{
			field16714_a = value20.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16753_k, out var value21))
		{
			field16715_B = value21.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16754_L, out var value22))
		{
			field16718_a = value22.As<double>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16755_l, out var value23))
		{
			field16719_B = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type1953_a.field16756_M, out var value24))
		{
			field16720_b = value24.As<string>();
		}
	}
}
