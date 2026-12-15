using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_A;

public class Type161_L : Node3D
{
	public class Type162_A : MethodName
	{
		public static readonly StringName field1487_A = "Setup";

		public static readonly StringName field1488_a = "MakeLabel";

		public static readonly StringName field1489_B = "SetReading";

		public static readonly StringName field1490_b = "Clear";

		public static readonly StringName field1491_C = "SetDial";

		public static readonly StringName field1492_c = "SetShown";
	}

	public class Type163_a : PropertyName
	{
		public static readonly StringName field1493_A = "Model";

		public static readonly StringName field1494_a = "ScreenNode";

		public static readonly StringName field1495_B = "DialNode";

		public static readonly StringName field1496_b = "Shown";

		public static readonly StringName field1497_C = "ScreenPos";

		public static readonly StringName field1498_c = "_value";

		public static readonly StringName field1499_D = "_unit";

		public static readonly StringName field1500_d = "_home";

		public static readonly StringName field1501_E = "_away";

		public static readonly StringName field1502_e = "_tween";
	}

	public class Type164_B : SignalName
	{
	}

	[CompilerGenerated]
	private Node3D field1477_A;

	[CompilerGenerated]
	private Node3D field1478_a;

	[CompilerGenerated]
	private Node3D field1479_B;

	[CompilerGenerated]
	private bool field1480_A;

	private Label3D field1481_A;

	private Label3D field1482_a;

	private Vector3 field1483_A;

	private Vector3 field1484_a;

	private Tween field1485_A;

	private static readonly Color field1486_A = new Color("#1E2A22");

	public Node3D Model
	{
		[CompilerGenerated]
		get
		{
			return field1477_A;
		}
		[CompilerGenerated]
		private set
		{
			field1477_A = value;
		}
	}

	public Node3D ScreenNode
	{
		[CompilerGenerated]
		get
		{
			return field1478_a;
		}
		[CompilerGenerated]
		private set
		{
			field1478_a = value;
		}
	}

	public Node3D DialNode
	{
		[CompilerGenerated]
		get
		{
			return field1479_B;
		}
		[CompilerGenerated]
		private set
		{
			field1479_B = value;
		}
	}

	public bool Shown
	{
		[CompilerGenerated]
		get
		{
			return field1480_A;
		}
		[CompilerGenerated]
		private set
		{
			field1480_A = value;
		}
	}

	public Vector3 ScreenPos
	{
		get
		{
			if (field1481_A == null || !field1481_A.IsInsideTree())
			{
				return base.GlobalPosition;
			}
			return field1481_A.GlobalPosition;
		}
	}

	internal void Method1310_A(Vector3 P_0, float P_1)
	{
		base.Name = "Multimeter";
		field1483_A = P_0;
		field1484_a = P_0 + new Vector3(0.42f, 0.02f, 0.05f);
		base.Position = field1484_a;
		base.RotationDegrees = new Vector3(0f, P_1, 0f);
		base.Visible = false;
		Model = Type128_j.Method1121_A("res://assets/models/bench_tools/bench_multimeter.glb");
		if (Model == null)
		{
			MeshInstance3D meshInstance3D = new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = new Vector3(0.09f, 0.04f, 0.17f)
				},
				Position = new Vector3(0f, 0.02f, 0f)
			};
			meshInstance3D.MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = new Color("#E6AE2E"),
				Roughness = 0.7f
			};
			AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
			Model = meshInstance3D;
		}
		else
		{
			AddChild(Model, forceReadableName: false, InternalMode.Disabled);
		}
		ScreenNode = Model.Method10163_a("Screen");
		DialNode = Model.Method10163_a("Dial");
		Node3D node3D = new Node3D
		{
			Name = "LcdText"
		};
		float num = 0.052f;
		float num2 = 0.0255f;
		if (ScreenNode is MeshInstance3D { Mesh: not null } meshInstance3D2)
		{
			Aabb aabb = meshInstance3D2.Mesh.GetAabb();
			num = Mathf.Max(aabb.Size.X, 0.01f);
			num2 = Mathf.Max(aabb.Size.Z, 0.005f);
			ScreenNode.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.Position = aabb.GetCenter() + new Vector3(0f, 0.0004f, 0f);
		}
		else
		{
			AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			node3D.Position = new Vector3(0f, 0.0405f, -0.0512f);
		}
		node3D.Rotation = new Vector3(-(float)Math.PI / 2f, 0f, 0f);
		float num3 = num2 * 0.74f / 96f;
		field1481_A = Method1311_A(96, num3);
		field1481_A.HorizontalAlignment = HorizontalAlignment.Right;
		field1481_A.Position = new Vector3(num * 0.5f - num * 0.31f, (0f - num2) * 0.03f, 0f);
		node3D.AddChild(field1481_A, forceReadableName: false, InternalMode.Disabled);
		field1482_a = Method1311_A(96, num3 * 0.6f);
		field1482_a.HorizontalAlignment = HorizontalAlignment.Left;
		field1482_a.Position = new Vector3(num * 0.5f - num * 0.29f, (0f - num2) * 0.13f, 0f);
		node3D.AddChild(field1482_a, forceReadableName: false, InternalMode.Disabled);
		Method1313_A();
	}

	private static Label3D Method1311_A(int P_0, float P_1)
	{
		return new Label3D
		{
			Font = Type1419_p.FontHeavy,
			FontSize = P_0,
			PixelSize = P_1,
			Modulate = field1486_A,
			OutlineSize = 0,
			Shaded = false,
			DoubleSided = false,
			Billboard = BaseMaterial3D.BillboardModeEnum.Disabled,
			AlphaCut = Label3D.AlphaCutMode.Discard,
			TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
			VerticalAlignment = VerticalAlignment.Center,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
	}

	public void Method1312_A(string P_0, string P_1 = "")
	{
		if (field1481_A != null)
		{
			field1481_A.Text = P_0 ?? "";
			field1482_a.Text = P_1 ?? "";
		}
	}

	public void Method1313_A()
	{
		Method1312_A("----");
	}

	public void Method1314_A(float P_0)
	{
		if (DialNode != null)
		{
			DialNode.RotationDegrees = new Vector3(0f, P_0, 0f);
		}
	}

	public void Method1315_A(bool P_0, bool P_1 = false)
	{
		if (Shown == P_0 && !P_1)
		{
			return;
		}
		Shown = P_0;
		field1485_A?.Kill();
		if (P_1 || !IsInsideTree())
		{
			base.Position = (P_0 ? field1483_A : field1484_a);
			base.Visible = P_0;
			return;
		}
		base.Visible = true;
		field1485_A = CreateTween();
		field1485_A.TweenProperty(this, "position", P_0 ? field1483_A : field1484_a, P_0 ? 0.38f : 0.28f).SetTrans(Tween.TransitionType.Cubic).SetEase((Tween.EaseType)(P_0 ? 1 : 0));
		if (!P_0)
		{
			field1485_A.TweenCallback(Callable.From(() => base.Visible = false));
		}
		else
		{
			Type841_x.Audio?.Method561_A("device_place", -14f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type162_A.field1487_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "benchPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yaw", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type162_A.field1488_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label3D"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "fontSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pixelSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type162_A.field1489_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "unit", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type162_A.field1490_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type162_A.field1491_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "degrees", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type162_A.field1492_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "shown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type162_A.field1487_A && P_1.Count == 2)
		{
			Method1310_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type162_A.field1488_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Label3D>(Method1311_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		if (method == Type162_A.field1489_B && P_1.Count == 2)
		{
			Method1312_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type162_A.field1490_b && P_1.Count == 0)
		{
			Method1313_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type162_A.field1491_C && P_1.Count == 1)
		{
			Method1314_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type162_A.field1492_c && P_1.Count == 2)
		{
			Method1315_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method1318_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type162_A.field1488_a && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Label3D>(Method1311_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type162_A.field1487_A)
		{
			return true;
		}
		if (method == Type162_A.field1488_a)
		{
			return true;
		}
		if (method == Type162_A.field1489_B)
		{
			return true;
		}
		if (method == Type162_A.field1490_b)
		{
			return true;
		}
		if (method == Type162_A.field1491_C)
		{
			return true;
		}
		if (method == Type162_A.field1492_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type163_a.field1493_A)
		{
			Model = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type163_a.field1494_a)
		{
			ScreenNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type163_a.field1495_B)
		{
			DialNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type163_a.field1496_b)
		{
			Shown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type163_a.field1498_c)
		{
			field1481_A = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == Type163_a.field1499_D)
		{
			field1482_a = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == Type163_a.field1500_d)
		{
			field1483_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type163_a.field1501_E)
		{
			field1484_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type163_a.field1502_e)
		{
			field1485_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Node3D from;
		if (name == Type163_a.field1493_A)
		{
			from = Model;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type163_a.field1494_a)
		{
			from = ScreenNode;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type163_a.field1495_B)
		{
			from = DialNode;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type163_a.field1496_b)
		{
			value = VariantUtils.CreateFrom<bool>(Shown);
			return true;
		}
		if (name == Type163_a.field1497_C)
		{
			value = VariantUtils.CreateFrom<Vector3>(ScreenPos);
			return true;
		}
		if (name == Type163_a.field1498_c)
		{
			value = VariantUtils.CreateFrom(in field1481_A);
			return true;
		}
		if (name == Type163_a.field1499_D)
		{
			value = VariantUtils.CreateFrom(in field1482_a);
			return true;
		}
		if (name == Type163_a.field1500_d)
		{
			value = VariantUtils.CreateFrom(in field1483_A);
			return true;
		}
		if (name == Type163_a.field1501_E)
		{
			value = VariantUtils.CreateFrom(in field1484_a);
			return true;
		}
		if (name == Type163_a.field1502_e)
		{
			value = VariantUtils.CreateFrom(in field1485_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type163_a.field1493_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type163_a.field1494_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type163_a.field1495_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type163_a.field1496_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type163_a.field1497_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type163_a.field1498_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type163_a.field1499_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type163_a.field1500_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type163_a.field1501_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type163_a.field1502_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type163_a.field1493_A, Variant.From<Node3D>(Model));
		P_0.AddProperty(Type163_a.field1494_a, Variant.From<Node3D>(ScreenNode));
		P_0.AddProperty(Type163_a.field1495_B, Variant.From<Node3D>(DialNode));
		P_0.AddProperty(Type163_a.field1496_b, Variant.From<bool>(Shown));
		P_0.AddProperty(Type163_a.field1498_c, Variant.From(in field1481_A));
		P_0.AddProperty(Type163_a.field1499_D, Variant.From(in field1482_a));
		P_0.AddProperty(Type163_a.field1500_d, Variant.From(in field1483_A));
		P_0.AddProperty(Type163_a.field1501_E, Variant.From(in field1484_a));
		P_0.AddProperty(Type163_a.field1502_e, Variant.From(in field1485_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type163_a.field1493_A, out var value))
		{
			Model = value.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type163_a.field1494_a, out var value2))
		{
			ScreenNode = value2.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type163_a.field1495_B, out var value3))
		{
			DialNode = value3.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type163_a.field1496_b, out var value4))
		{
			Shown = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type163_a.field1498_c, out var value5))
		{
			field1481_A = value5.As<Label3D>();
		}
		if (P_0.TryGetProperty(Type163_a.field1499_D, out var value6))
		{
			field1482_a = value6.As<Label3D>();
		}
		if (P_0.TryGetProperty(Type163_a.field1500_d, out var value7))
		{
			field1483_A = value7.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type163_a.field1501_E, out var value8))
		{
			field1484_a = value8.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type163_a.field1502_e, out var value9))
		{
			field1485_A = value9.As<Tween>();
		}
	}

	[CompilerGenerated]
	private bool Method1327_a()
	{
		return base.Visible = false;
	}
}
