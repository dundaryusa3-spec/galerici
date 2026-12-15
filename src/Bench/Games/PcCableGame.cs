using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using ServisJaya;

namespace Recovered_o;

[Type730_o(StepKind.PcCable)]
[ScriptPath("res://src/Bench/Games/PcCableGame.cs")]
public class PcCableGame : Type426_N
{
	private sealed class Type390_A
	{
		public string field3332_A;

		public Node3D field3333_A;

		public Vector3 field3334_A;

		public Vector3 field3335_a;

		public Vector3 field3336_B;

		public MeshInstance3D field3337_A;

		public bool field3338_A;
	}

	public class Type391_a : Type427_A
	{
		public static readonly StringName field3339_A = "IsIn";

		public static readonly StringName field3340_a = "PlugPos";

		public static readonly StringName field3341_B = "PortPos";

		public static readonly StringName field3342_b = "Begin";

		public static readonly StringName field3343_C = "Marks";

		public static readonly StringName field3344_c = "Tick";

		public static readonly StringName field3345_D = "Drop";

		public static readonly StringName field3346_d = "End";
	}

	public class Type392_B : Type428_a
	{
		public static readonly StringName field3347_A = "Started";

		public static readonly StringName field3348_a = "PickRadius";

		public static readonly StringName field3349_B = "_wasDown";

		public static readonly StringName field3350_b = "_inMagnet";

		public static readonly StringName field3351_C = "_doneIn";

		public static readonly StringName field3352_c = "_start";
	}

	public class Type393_b : Type429_B
	{
	}

	private const float field3321_A = 0.034f;

	private readonly List<Type390_A> field3322_A = new List<Type390_A>();

	private readonly List<Node3D> field3323_A = new List<Node3D>();

	private readonly List<Control> field3324_A = new List<Control>();

	private Type390_A field3325_A;

	private bool field3326_A;

	private bool field3327_a;

	private float field3328_a = -1f;

	private float field3329_B = 0.55f;

	private Type1128_n field3330_A;

	private static readonly Color[] field3331_A = new Color[6]
	{
		new Color("#2B2B2E"),
		new Color("#2B2B2E"),
		new Color("#3A3A40"),
		new Color("#3A3A40"),
		new Color("#55565C"),
		new Color("#6A4A3A")
	};

	public IReadOnlyList<string> Ids => field3322_A.Select((Type390_A P_0) => P_0.field3332_A).ToList();

	public bool Started => field3329_B < 0f;

	private static string TipText => Type870_c.Method6859_A("{0} tiap konektor ke port yang dilingkari: port itu menariknya masuk. Bentuk dan jumlah pin tiap konektor berbeda, jadi masing-masing hanya punya satu tempat.", BenchHud.Method874_A(Type870_c.Method6855_b("Seret"), Type1419_p.field13943_E));

	private float PickRadius => 70f * (Type976_p.IsMobile ? 1.7f : 1f);

	public bool Method2943_a(string P_0)
	{
		return field3322_A.FirstOrDefault((Type390_A type390_A) => type390_A.field3332_A == P_0)?.field3338_A ?? false;
	}

	public Vector3 Method2944_B(string P_0)
	{
		return field3322_A.First((Type390_A type390_A) => type390_A.field3332_A == P_0).field3333_A.GlobalPosition;
	}

	public Vector3 Method2945_b(string P_0)
	{
		return field3322_A.First((Type390_A type390_A) => type390_A.field3332_A == P_0).field3334_A;
	}

	public override void Virtual_A()
	{
		base.Ctx.Hud.Method929_B(false);
		base.Ctx.Hands.Right.Method771_A();
		base.Ctx.Hands.Right.Visible = false;
		field3330_A = Type1133_o.Method10906_A(base.Build, "Cable");
		Node3D node3D = Method3139_a("Psu");
		if (node3D != null)
		{
			node3D.Visible = true;
			base.Rig.Method1877_B(node3D);
			node3D.Position += Vector3.Up * 0.1f;
			base.Ctx.Method670_A(node3D, 0.45f);
			base.Ctx.Method663_A("device_place", -5f);
		}
		Aabb aabb = Method3147_b();
		List<string> list = Type424_C.Method3124_a(base.Ctx.Ticket);
		if (field3330_A?.field11663_A == "pcie")
		{
			list.Remove("PCIE");
		}
		for (int i = 0; i < list.Count; i++)
		{
			Node3D node3D2 = Method3139_a("Plug_" + list[i]);
			if (node3D2 != null)
			{
				base.Rig.Method1877_B(node3D2);
				node3D2.Visible = true;
				Type390_A type390_A = new Type390_A
				{
					field3332_A = list[i],
					field3333_A = node3D2,
					field3334_A = node3D2.GlobalPosition
				};
				type390_A.field3336_B = Method3139_a("CableOut_" + i)?.GlobalPosition ?? Method3146_B("Psu");
				type390_A.field3335_a = new Vector3(aabb.End.X + 0.065f + 0.03f * (float)(i % 2), base.Ctx.DeskY + 0.012f, aabb.GetCenter().Z - 0.11f + 0.05f * (float)i);
				node3D2.GlobalPosition = type390_A.field3335_a;
				type390_A.field3337_A = new MeshInstance3D
				{
					Mesh = new ImmediateMesh(),
					CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
				};
				MeshInstance3D field3337_A = type390_A.field3337_A;
				StandardMaterial3D standardMaterial3D = new StandardMaterial3D();
				Color[] array = field3331_A;
				int num = Array.IndexOf(Type424_C.field3516_A, type390_A.field3332_A);
				standardMaterial3D.AlbedoColor = array[(num >= 0) ? num : 0];
				standardMaterial3D.Roughness = 0.8f;
				standardMaterial3D.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
				field3337_A.MaterialOverride = standardMaterial3D;
				AddChild(type390_A.field3337_A, forceReadableName: false, InternalMode.Disabled);
				field3322_A.Add(type390_A);
			}
		}
		foreach (string field3360_A in Type424_C.Method3125_A(base.Ctx.Ticket, "Cable"))
		{
			if (field3360_A.StartsWith("Plug_") && field3322_A.All((Type390_A P_0) => "Plug_" + P_0.field3332_A != field3360_A) && (!(field3330_A?.field11663_A == "pcie") || !(field3360_A == "Plug_PCIE")))
			{
				Node3D node3D3 = Method3139_a(field3360_A);
				if (node3D3 != null)
				{
					base.Rig.Method1877_B(node3D3);
					node3D3.Visible = true;
				}
			}
		}
		if (field3322_A.Count == 0)
		{
			Method5656_A(1f);
			return;
		}
		Method3150_c();
		Method3148_A(new Vector3(aabb.End.X - 0.05f, base.Ctx.DeskY + 0.05f, aabb.GetCenter().Z), 1.22f);
		base.Ctx.Hud.Method919_C(TipText);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Kabel: {0} dari {1}", 0, field3322_A.Count));
		foreach (Type390_A item in field3322_A)
		{
			Method2950_A(item);
		}
	}

	private void Method2949_b()
	{
		foreach (Node3D item in field3323_A)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.QueueFree();
			}
		}
		field3323_A.Clear();
		foreach (Control item2 in field3324_A)
		{
			if (GodotObject.IsInstanceValid(item2))
			{
				base.Ctx.Hud.Method897_A(item2);
			}
		}
		field3324_A.Clear();
		if (field3325_A == null)
		{
			Type390_A type390_A = field3322_A.FirstOrDefault((Type390_A P_0) => !P_0.field3338_A);
			if (type390_A == null)
			{
				Method3152_D();
				return;
			}
			Node3D field3362_A = type390_A.field3333_A;
			Method3151_A(() => field3362_A.GlobalPosition, Type870_c.Method6855_b("Seret"));
		}
		else
		{
			Vector3 field3361_A = field3325_A.field3334_A;
			field3323_A.Add(base.Ctx.Method650_A(field3361_A, 0.011f, Type1419_p.field13943_E));
			Method3151_A(() => field3361_A, Type870_c.Method6855_b("Ke sini"));
			Label label = Type1419_p.Method14072_A(Type424_C.Method3122_A(field3325_A.field3332_A), 19, Type1419_p.field13943_E, true, 6);
			field3324_A.Add(base.Ctx.Hud.Method899_A(label, () => field3361_A, new Vector2(0f, 34f)));
		}
	}

	private void Method2950_A(Type390_A P_0)
	{
		if (P_0.field3337_A?.Mesh is ImmediateMesh immediateMesh)
		{
			immediateMesh.ClearSurfaces();
			Transform3D transform3D = base.GlobalTransform.AffineInverse();
			Vector3 vector = transform3D * P_0.field3336_B;
			Vector3 vector2 = transform3D * P_0.field3333_A.GlobalPosition;
			float num = Mathf.Clamp(vector.DistanceTo(vector2) * 0.25f, 0.01f, 0.05f);
			Vector3 to = (vector + vector2) * 0.5f + Vector3.Up * num;
			immediateMesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
			for (int i = 0; i <= 14; i++)
			{
				float num2 = (float)i / 14f;
				Vector3 vector3 = vector.Lerp(to, num2).Lerp(to.Lerp(vector2, num2), num2);
				Vector3 vector4 = vector.Lerp(to, Mathf.Min(1f, num2 + 0.02f)).Lerp(to.Lerp(vector2, Mathf.Min(1f, num2 + 0.02f)), Mathf.Min(1f, num2 + 0.02f)) - vector3;
				Vector3 vector5 = new Vector3(0f - vector4.Z, 0f, vector4.X);
				vector5 = ((vector5.LengthSquared() < 1E-10f) ? (Vector3.Right * 0.0022f) : (vector5.Normalized() * 0.0022f));
				immediateMesh.SurfaceSetNormal(Vector3.Up);
				immediateMesh.SurfaceAddVertex(vector3 - vector5);
				immediateMesh.SurfaceSetNormal(Vector3.Up);
				immediateMesh.SurfaceAddVertex(vector3 + vector5);
			}
			immediateMesh.SurfaceEnd();
		}
	}

	public override void Virtual_A(double P_0)
	{
		if (base.Blocked)
		{
			return;
		}
		float num = (float)P_0;
		if (field3328_a >= 0f)
		{
			field3328_a -= num;
			if (field3328_a < 0f)
			{
				Method5656_A(1f);
			}
			return;
		}
		if (field3329_B >= 0f)
		{
			field3329_B -= num;
			if (field3329_B < 0f)
			{
				Method2949_b();
			}
			return;
		}
		Method3153_A(num);
		bool mouseDown = base.Ctx.MouseDown;
		bool flag = mouseDown && !field3326_A;
		bool flag2 = !mouseDown && field3326_A;
		field3326_A = mouseDown;
		if (field3325_A == null && flag)
		{
			Type390_A type390_A = null;
			float num2 = PickRadius;
			foreach (Type390_A item in field3322_A)
			{
				if (!item.field3338_A)
				{
					float num3 = base.Ctx.Method639_b(item.field3333_A.GlobalPosition);
					if (num3 < num2)
					{
						num2 = num3;
						type390_A = item;
					}
				}
			}
			if (type390_A != null)
			{
				field3325_A = type390_A;
				field3327_a = false;
				Method3157_d();
				base.Ctx.Method663_A("part_pick", -6f);
				base.Ctx.Hud.Method921_c(Type870_c.Method6859_A("Konektor {0}: seret ke port yang dilingkari", BenchHud.Method874_A(Type424_C.Method3122_A(type390_A.field3332_A), Type1419_p.field13943_E)));
				Method2949_b();
			}
		}
		if (field3325_A != null)
		{
			if (mouseDown)
			{
				Method3157_d();
				Vector3 vector = base.Ctx.Method637_A(base.Ctx.Scene.WorkScreen, field3325_A.field3334_A.Y - base.Ctx.DeskY + 0.025f);
				bool flag3 = new Vector2(vector.X - field3325_A.field3334_A.X, vector.Z - field3325_A.field3334_A.Z).Length() < 0.034f;
				if (flag3 && !field3327_a)
				{
					base.Ctx.Method663_A("part_pick", -8f, 1.5f);
					if (Type976_p.IsMobile)
					{
						Input.VibrateHandheld(8);
					}
				}
				field3327_a = flag3;
				Vector3 to = (flag3 ? (field3325_A.field3334_A + Vector3.Up * 0.01f) : vector);
				field3325_A.field3333_A.GlobalPosition = field3325_A.field3333_A.GlobalPosition.Lerp(to, Mathf.Min(1f, num * (flag3 ? 16f : 22f)));
			}
			else if (flag2 || !mouseDown)
			{
				Method2953_C();
			}
		}
		foreach (Type390_A item2 in field3322_A)
		{
			if (!item2.field3338_A)
			{
				Method2950_A(item2);
			}
		}
	}

	private void Method2953_C()
	{
		Type390_A field3363_A = field3325_A;
		field3325_A = null;
		base.Ctx.PointerLift = Vector2.Zero;
		base.Ctx.Hud.Method919_C(TipText);
		if (!field3327_a)
		{
			Type390_A type390_A = (from P_0 in field3322_A
				where P_0 != field3363_A && !P_0.field3338_A
				orderby field3363_A.field3333_A.GlobalPosition.DistanceTo(P_0.field3334_A)
				select P_0).FirstOrDefault();
			if (type390_A != null && new Vector2(field3363_A.field3333_A.GlobalPosition.X - type390_A.field3334_A.X, field3363_A.field3333_A.GlobalPosition.Z - type390_A.field3334_A.Z).Length() < 0.034f)
			{
				base.Ctx.Method655_A(Type870_c.Method6859_A("Itu port {0}", Type424_C.Method3122_A(type390_A.field3332_A)), Type1419_p.field13943_E, type390_A.field3334_A + Vector3.Back * 0.02f, 24);
			}
			Method2954_a(field3363_A);
			Method2949_b();
			return;
		}
		field3327_a = false;
		if (field3363_A.field3332_A == "CPU8" && field3330_A?.field11663_A == "cpu8")
		{
			Method2954_a(field3363_A);
			Method2950_A(field3363_A);
			Method3159_A("Cable", field3363_A.field3334_A);
			return;
		}
		field3363_A.field3338_A = true;
		base.Rig.Method1877_B(field3363_A.field3333_A);
		Method2950_A(field3363_A);
		Method3158_a(field3363_A.field3334_A);
		base.Ctx.Method656_A(Hit.Perfect, field3363_A.field3334_A, Type870_c.Method6855_b("KLIK!"));
		int num = field3322_A.Count((Type390_A P_0) => P_0.field3338_A);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Kabel: {0} dari {1}", num, field3322_A.Count));
		Method2949_b();
		if (num >= field3322_A.Count)
		{
			if (field3330_A != null)
			{
				Method3159_A("Cable", Method3146_B("Port_PCIE"));
			}
			else
			{
				field3328_a = 0.7f;
			}
		}
	}

	private void Method2954_a(Type390_A P_0)
	{
		base.Ctx.Method668_A(P_0.field3333_A, P_0.field3335_a, 0.28f, 0.03f);
		base.Ctx.Method663_A("device_place", -12f);
	}

	public override void Virtual_a()
	{
		base.Ctx.PointerLift = Vector2.Zero;
		base.Ctx.Hands.Right.Visible = true;
		Method3149_C();
		if (base.Finished)
		{
			return;
		}
		foreach (Type390_A item in field3322_A)
		{
			base.Rig.Method1877_B(item.field3333_A);
			item.field3333_A.Visible = false;
		}
		Node3D node3D = Method3139_a("Psu");
		if (node3D != null)
		{
			base.Rig.Method1877_B(node3D);
			node3D.Visible = false;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type391_a.field3339_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type391_a.field3340_a, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type391_a.field3341_B, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type391_a.field3342_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type391_a.field3343_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type391_a.field3344_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type391_a.field3345_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type391_a.field3346_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type391_a.field3339_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2943_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type391_a.field3340_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2944_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type391_a.field3341_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2945_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type391_a.field3342_b && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type391_a.field3343_C && P_1.Count == 0)
		{
			Method2949_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type391_a.field3344_c && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type391_a.field3345_D && P_1.Count == 0)
		{
			Method2953_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type391_a.field3346_d && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type391_a.field3339_A)
		{
			return true;
		}
		if (method == Type391_a.field3340_a)
		{
			return true;
		}
		if (method == Type391_a.field3341_B)
		{
			return true;
		}
		if (method == Type391_a.field3342_b)
		{
			return true;
		}
		if (method == Type391_a.field3343_C)
		{
			return true;
		}
		if (method == Type391_a.field3344_c)
		{
			return true;
		}
		if (method == Type391_a.field3345_D)
		{
			return true;
		}
		if (method == Type391_a.field3346_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type392_B.field3349_B)
		{
			field3326_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type392_B.field3350_b)
		{
			field3327_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type392_B.field3351_C)
		{
			field3328_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type392_B.field3352_c)
		{
			field3329_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type392_B.field3347_A)
		{
			value = VariantUtils.CreateFrom<bool>(Started);
			return true;
		}
		if (name == Type392_B.field3348_a)
		{
			value = VariantUtils.CreateFrom<float>(PickRadius);
			return true;
		}
		if (name == Type392_B.field3349_B)
		{
			value = VariantUtils.CreateFrom(in field3326_A);
			return true;
		}
		if (name == Type392_B.field3350_b)
		{
			value = VariantUtils.CreateFrom(in field3327_a);
			return true;
		}
		if (name == Type392_B.field3351_C)
		{
			value = VariantUtils.CreateFrom(in field3328_a);
			return true;
		}
		if (name == Type392_B.field3352_c)
		{
			value = VariantUtils.CreateFrom(in field3329_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type392_B.field3349_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type392_B.field3350_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type392_B.field3351_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type392_B.field3352_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type392_B.field3347_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type392_B.field3348_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type392_B.field3349_B, Variant.From(in field3326_A));
		P_0.AddProperty(Type392_B.field3350_b, Variant.From(in field3327_a));
		P_0.AddProperty(Type392_B.field3351_C, Variant.From(in field3328_a));
		P_0.AddProperty(Type392_B.field3352_c, Variant.From(in field3329_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type392_B.field3349_B, out var value))
		{
			field3326_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type392_B.field3350_b, out var value2))
		{
			field3327_a = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type392_B.field3351_C, out var value3))
		{
			field3328_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type392_B.field3352_c, out var value4))
		{
			field3329_B = value4.As<float>();
		}
	}
}
