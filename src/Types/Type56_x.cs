using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_C;
using Recovered_b;
using ServisJaya;

namespace Recovered_d;

public sealed class Type56_x : Actor
{
	public class Type57_A : Type6_B
	{
		public static readonly StringName field714_A = "Settle";

		public static readonly StringName field715_a = "NextSpot";

		public static readonly StringName field716_B = "FindStool";

		public static readonly StringName field717_b = "Dir";

		public static readonly StringName field718_C = "ClearLine";

		public static readonly StringName field719_c = "LeaveStool";

		public static readonly StringName field720_D = "SyncStool";

		public static readonly StringName field721_d = "_ExitTree";

		public static readonly StringName field722_E = "GoWork";

		public static readonly StringName field723_e = "Tick";
	}

	public class Type58_a : Type7_b
	{
		public static readonly StringName field724_A = "HasDesk";

		public static readonly StringName field725_a = "WorksSeated";

		public static readonly StringName field726_B = "_spots";

		public static readonly StringName field727_b = "_spot";

		public static readonly StringName field728_C = "_stay";

		public static readonly StringName field729_c = "_poll";

		public static readonly StringName field730_D = "_working";

		public static readonly StringName field731_d = "_settled";

		public static readonly StringName field732_E = "_stool";

		public static readonly StringName field733_e = "_stoolHome";

		public static readonly StringName field734_F = "_stoolVia";

		public static readonly StringName field735_f = "_stoolTurn";

		public static readonly StringName field736_G = "_stoolYaw";

		public static readonly StringName field737_g = "_jobs";
	}

	public class Type59_B : Type8_C
	{
	}

	private static readonly string[] field697_A = new string[3] { "asisten_shelf_front", "asisten_shelf_work", "asisten_idle" };

	private const float field698_A = 0.8f;

	[CompilerGenerated]
	private Type1198_z field699_A = Type1202_b.Yoga;

	private string[] field700_a = field697_A;

	private int field701_A = -1;

	private float field702_a;

	private float field703_B;

	private bool field704_A;

	private bool field705_a;

	private const float field706_b = 0.5f;

	private const float field707_C = 1.6f;

	private Node3D field708_A;

	private Vector3 field709_A;

	private Vector3 field710_a;

	private bool field711_B;

	private float field712_c;

	private int field713_a;

	public Type1198_z Def
	{
		[CompilerGenerated]
		get
		{
			return field699_A;
		}
		[CompilerGenerated]
		private set
		{
			field699_A = value;
		}
	}

	public bool HasDesk
	{
		get
		{
			if (Def.WorkMarker != null)
			{
				return base.Layout.Method18699_a(Def.WorkMarker);
			}
			return false;
		}
	}

	public bool WorksSeated
	{
		get
		{
			if (base.Seated)
			{
				return field704_A;
			}
			return false;
		}
	}

	public void Method499_A(bool P_0, Type1198_z P_1 = null)
	{
		Def = P_1 ?? Type1202_b.Yoga;
		field3_A = Def.Name;
		field5_a = ((Def.Id == "slamet") ? 1.1f : 1.3f);
		field8_C = -18f;
		base.Rig.field369_A.field347_A = ((Def.Id == "slamet") ? 3f : 0f);
		if (HasDesk)
		{
			field700_a = new string[3] { Def.WorkMarker, Def.WorkMarker, "asisten_shelf_work" };
		}
		if (P_0)
		{
			Method28_A(0.5f);
			field701_A = -1;
			Method501_A();
		}
		else
		{
			field701_A = 0;
			Method500_A(0);
		}
	}

	private void Method500_A(int P_0)
	{
		field705_a = true;
		field702_a = 8f + 7f * Type46_E.Method438_A(P_0 + (int)(base.Rig.field373_A * 3f), base.Rig.Seed);
		bool flag = (HasDesk ? (P_0 == 2) : (P_0 != 2));
		base.Rig.Method295_A(flag ? Anim.ReachShelf : Anim.Idle, 0.4f);
	}

	private void Method501_A()
	{
		int field739_A = ((field701_A >= 0) ? ((field701_A + 1 + ((Type46_E.Method438_A((int)(base.Rig.field373_A * 7f), base.Rig.Seed) < 0.3f) ? 1 : 0)) % field700_a.Length) : 0);
		field701_A = field739_A;
		field705_a = false;
		Method31_a();
		base.Rig.Method295_A(Anim.Idle, 0.3f);
		Method506_B();
		Type2214_d type2214_d = base.Layout.Method18698_A(field700_a[field739_A]);
		Method32_A(base.Mgr.Method198_A(this, type2214_d.field17895_A), true);
		Method34_b(type2214_d.field17896_A);
		Method38_A(delegate
		{
			Method500_A(field739_A);
		});
	}

	private bool Method502_a()
	{
		if (field708_A != null && GodotObject.IsInstanceValid(field708_A))
		{
			return true;
		}
		field708_A = null;
		int num = base.Layout.field17933_A.FindIndex((Type2218_f P_0) => P_0.field17910_A == Def.UpgradeId && P_0.field17911_a != null && P_0.field17911_a.EndsWith("/stool.glb"));
		if (num < 0)
		{
			return false;
		}
		field708_A = base.Mgr.Shop.GetNodeOrNull<Node3D>("Props/Up_" + Def.UpgradeId + "_" + num);
		if (field708_A == null)
		{
			return false;
		}
		Vector3 field17912_A = base.Layout.field17933_A[num].field17912_A;
		field709_A = new Vector3(field17912_A.X, base.Mgr.Method196_a(field17912_A), field17912_A.Z);
		return true;
	}

	private static Vector3 Method503_A(float P_0)
	{
		float s = Mathf.DegToRad(P_0);
		return new Vector3(Mathf.Sin(s), 0f, Mathf.Cos(s));
	}

	private bool Method504_A(Vector3 P_0, Vector3 P_1)
	{
		Type2213_D field17938_A = base.Layout.field17938_A;
		if (field17938_A == null)
		{
			return true;
		}
		for (int i = 1; i <= 8; i++)
		{
			Vector3 vector = P_0.Lerp(P_1, (float)i / 8f);
			if (!(new Vector2(vector.X - field709_A.X, vector.Z - field709_A.Z).Length() < 0.5f) && !field17938_A.Method18683_a(vector))
			{
				return false;
			}
		}
		return true;
	}

	private bool Method505_A(Vector3 P_0, float P_1, Action P_2)
	{
		field713_a++;
		if (field713_a % 4 == 0 || !Method502_a())
		{
			return false;
		}
		P_0.Y = field709_A.Y;
		if (field709_A.DistanceTo(P_0) > 1.6f)
		{
			return false;
		}
		Vector3 globalPosition = field708_A.GlobalPosition;
		if (new Vector2(globalPosition.X - field709_A.X, globalPosition.Z - field709_A.Z).Length() > 0.05f)
		{
			return false;
		}
		Type2213_D field17938_A = base.Layout.field17938_A;
		field711_B = false;
		if (!Method504_A(field709_A, P_0))
		{
			Vector3 vector = new Vector3(P_0.X, P_0.Y, field709_A.Z);
			Vector3 vector2 = new Vector3(field709_A.X, P_0.Y, P_0.Z);
			if (field17938_A.Method18683_a(vector) && Method504_A(field709_A, vector) && Method504_A(vector, P_0))
			{
				field710_a = vector;
			}
			else
			{
				if (!field17938_A.Method18683_a(vector2) || !Method504_A(field709_A, vector2) || !Method504_A(vector2, P_0))
				{
					return false;
				}
				field710_a = vector2;
			}
			field711_B = true;
		}
		Vector3 to = (field711_B ? field710_a : P_0);
		float num = float.MaxValue;
		bool flag = false;
		float[] array = new float[4] { 90f, -90f, 180f, 0f };
		foreach (float num2 in array)
		{
			Vector3 vector3 = field709_A + Method503_A(P_1 + num2) * 0.5f;
			if (field17938_A == null || field17938_A.Method18683_a(vector3))
			{
				float num3 = vector3.DistanceTo(to);
				if (num3 < num)
				{
					num = num3;
					field712_c = P_1 + num2;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		Method39_A(new Type2215_E
		{
			field17897_A = "stool_" + Def.Id,
			field17898_A = field709_A + Vector3.Up * 0.5f,
			field17899_A = field712_c
		});
		if (field711_B)
		{
			Method40_A(field710_a, field712_c, 0.45f);
		}
		Method40_A(P_0, P_1);
		Method38_A(P_2);
		return true;
	}

	private void Method506_B()
	{
		if (base.Seated)
		{
			base.Rig.Method295_A(Anim.Sit, 0.3f);
			if (field711_B)
			{
				Method40_A(field710_a, field712_c, 0.5f);
			}
			Method40_A(field709_A, field712_c, 0.5f);
			Method45_B();
		}
	}

	private void Method507_a(float P_0)
	{
		if (field708_A == null)
		{
			return;
		}
		if (!GodotObject.IsInstanceValid(field708_A))
		{
			field708_A = null;
			return;
		}
		Vector3 globalPosition = field708_A.GlobalPosition;
		Vector3 vector = globalPosition;
		if (base.OnSeat)
		{
			Vector3 seatCentre = base.SeatCentre;
			vector = new Vector3(seatCentre.X, globalPosition.Y, seatCentre.Z);
		}
		else if (!base.Seated)
		{
			vector = globalPosition.MoveToward(new Vector3(field709_A.X, globalPosition.Y, field709_A.Z), 2.5f * P_0);
		}
		if (vector != globalPosition)
		{
			field708_A.GlobalPosition = vector;
		}
	}

	public override void _ExitTree()
	{
		if (field708_A != null && GodotObject.IsInstanceValid(field708_A) && field708_A.IsInsideTree())
		{
			field708_A.GlobalPosition = new Vector3(field709_A.X, field708_A.GlobalPosition.Y, field709_A.Z);
		}
	}

	private void Method509_b()
	{
		field705_a = false;
		Method31_a();
		base.Rig.Method295_A(Anim.Idle, 0.3f);
		if (base.Seated)
		{
			Method506_B();
			field713_a--;
		}
		if (HasDesk)
		{
			Type2214_d type2214_d = base.Layout.Method18698_A(Def.WorkMarker);
			if (base.Seated || !Method505_A(type2214_d.field17895_A + Method503_A(type2214_d.field17896_A) * (0.075f + base.SeatBack), type2214_d.field17896_A, delegate
			{
				base.Rig.field379_c = 0.8f - base.Pos.Y;
				base.Rig.Method295_A(Anim.WorkSeated, 0.4f);
			}))
			{
				Method32_A(type2214_d.field17895_A, true);
				Method34_b(type2214_d.field17896_A);
				Method38_A(delegate
				{
					base.Rig.field379_c = 0.8f - base.Pos.Y;
					base.Rig.Method295_A(Anim.WorkBench, 0.4f);
				});
			}
			return;
		}
		Type2214_d type2214_d2 = base.Layout.Method18698_A("bench_stand");
		Vector3 vector = Method510_A(type2214_d2);
		if (base.Seated || !Method505_A(vector + Method503_A(type2214_d2.field17896_A) * base.SeatBack, type2214_d2.field17896_A, delegate
		{
			Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
			base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 0.8f) - base.Pos.Y;
			base.Rig.Method295_A(Anim.WorkSeated, 0.4f);
		}))
		{
			Method32_A(vector, true);
			Method34_b(type2214_d2.field17896_A);
			Method38_A(delegate
			{
				Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
				base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 0.8f) - base.Pos.Y;
				base.Rig.Method295_A(Anim.WorkBench, 0.4f);
			});
		}
	}

	private Vector3 Method510_A(Type2214_d P_0)
	{
		float s = Mathf.DegToRad(P_0.field17896_A);
		Vector3 vector = new Vector3(Mathf.Cos(s), 0f, 0f - Mathf.Sin(s));
		Type2213_D field17938_A = base.Layout.field17938_A;
		Type2217_F type2217_F = base.Layout.Method18702_B("office_chair");
		float[] array = new float[4] { 0.95f, 1.25f, -0.95f, -1.25f };
		foreach (float num in array)
		{
			Vector3 vector2 = P_0.field17895_A + vector * num;
			if ((type2217_F == null || !(new Vector2(vector2.X - type2217_F.field17906_A.X, vector2.Z - type2217_F.field17906_A.Z).Length() < 0.62f)) && !base.Mgr.Method204_B(this, vector2) && (field17938_A == null || field17938_A.Method18683_a(vector2)))
			{
				return vector2;
			}
		}
		return base.Mgr.Method198_A(this, P_0.field17895_A);
	}

	public override void Virtual_A(float P_0, bool P_1)
	{
		field703_B -= P_0;
		if (field703_B <= 0f)
		{
			field703_B = 0.5f;
			bool flag = base.Mgr.Live && base.Mgr.Method203_c(Def.Id);
			if (flag != field704_A && !base.InTransition)
			{
				field704_A = flag;
				if (flag)
				{
					Method509_b();
				}
				else
				{
					Method501_A();
				}
			}
		}
		if (!field704_A && field705_a && !base.Busy)
		{
			field702_a -= P_0;
			if (field702_a <= 0f)
			{
				Method501_A();
			}
		}
		base.Virtual_A(P_0, P_1);
		Method507_a(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type57_A.field714_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "spot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type57_A.field715_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type57_A.field716_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type57_A.field717_b, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "yawDeg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type57_A.field718_C, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type57_A.field719_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type57_A.field720_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type57_A.field721_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type57_A.field722_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type57_A.field723_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type57_A.field714_A && P_1.Count == 1)
		{
			Method500_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field715_a && P_1.Count == 0)
		{
			Method501_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field716_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method502_a());
			return true;
		}
		if (method == Type57_A.field717_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method503_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type57_A.field718_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method504_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type57_A.field719_c && P_1.Count == 0)
		{
			Method506_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field720_D && P_1.Count == 1)
		{
			Method507_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field721_d && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field722_E && P_1.Count == 0)
		{
			Method509_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type57_A.field723_e && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method514_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type57_A.field717_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method503_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type57_A.field714_A)
		{
			return true;
		}
		if (method == Type57_A.field715_a)
		{
			return true;
		}
		if (method == Type57_A.field716_B)
		{
			return true;
		}
		if (method == Type57_A.field717_b)
		{
			return true;
		}
		if (method == Type57_A.field718_C)
		{
			return true;
		}
		if (method == Type57_A.field719_c)
		{
			return true;
		}
		if (method == Type57_A.field720_D)
		{
			return true;
		}
		if (method == Type57_A.field721_d)
		{
			return true;
		}
		if (method == Type57_A.field722_E)
		{
			return true;
		}
		if (method == Type57_A.field723_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type58_a.field726_B)
		{
			field700_a = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		if (name == Type58_a.field727_b)
		{
			field701_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type58_a.field728_C)
		{
			field702_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type58_a.field729_c)
		{
			field703_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type58_a.field730_D)
		{
			field704_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type58_a.field731_d)
		{
			field705_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type58_a.field732_E)
		{
			field708_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == Type58_a.field733_e)
		{
			field709_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type58_a.field734_F)
		{
			field710_a = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type58_a.field735_f)
		{
			field711_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type58_a.field736_G)
		{
			field712_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type58_a.field737_g)
		{
			field713_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type58_a.field724_A)
		{
			from = HasDesk;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type58_a.field725_a)
		{
			from = WorksSeated;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type58_a.field726_B)
		{
			value = VariantUtils.CreateFrom(in field700_a);
			return true;
		}
		if (name == Type58_a.field727_b)
		{
			value = VariantUtils.CreateFrom(in field701_A);
			return true;
		}
		if (name == Type58_a.field728_C)
		{
			value = VariantUtils.CreateFrom(in field702_a);
			return true;
		}
		if (name == Type58_a.field729_c)
		{
			value = VariantUtils.CreateFrom(in field703_B);
			return true;
		}
		if (name == Type58_a.field730_D)
		{
			value = VariantUtils.CreateFrom(in field704_A);
			return true;
		}
		if (name == Type58_a.field731_d)
		{
			value = VariantUtils.CreateFrom(in field705_a);
			return true;
		}
		if (name == Type58_a.field732_E)
		{
			value = VariantUtils.CreateFrom(in field708_A);
			return true;
		}
		if (name == Type58_a.field733_e)
		{
			value = VariantUtils.CreateFrom(in field709_A);
			return true;
		}
		if (name == Type58_a.field734_F)
		{
			value = VariantUtils.CreateFrom(in field710_a);
			return true;
		}
		if (name == Type58_a.field735_f)
		{
			value = VariantUtils.CreateFrom(in field711_B);
			return true;
		}
		if (name == Type58_a.field736_G)
		{
			value = VariantUtils.CreateFrom(in field712_c);
			return true;
		}
		if (name == Type58_a.field737_g)
		{
			value = VariantUtils.CreateFrom(in field713_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type58_a.field724_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedStringArray, Type58_a.field726_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type58_a.field727_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type58_a.field728_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type58_a.field729_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type58_a.field730_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type58_a.field731_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type58_a.field732_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type58_a.field733_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type58_a.field734_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type58_a.field735_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type58_a.field736_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type58_a.field737_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type58_a.field725_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type58_a.field726_B, Variant.From(in field700_a));
		P_0.AddProperty(Type58_a.field727_b, Variant.From(in field701_A));
		P_0.AddProperty(Type58_a.field728_C, Variant.From(in field702_a));
		P_0.AddProperty(Type58_a.field729_c, Variant.From(in field703_B));
		P_0.AddProperty(Type58_a.field730_D, Variant.From(in field704_A));
		P_0.AddProperty(Type58_a.field731_d, Variant.From(in field705_a));
		P_0.AddProperty(Type58_a.field732_E, Variant.From(in field708_A));
		P_0.AddProperty(Type58_a.field733_e, Variant.From(in field709_A));
		P_0.AddProperty(Type58_a.field734_F, Variant.From(in field710_a));
		P_0.AddProperty(Type58_a.field735_f, Variant.From(in field711_B));
		P_0.AddProperty(Type58_a.field736_G, Variant.From(in field712_c));
		P_0.AddProperty(Type58_a.field737_g, Variant.From(in field713_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type58_a.field726_B, out var value))
		{
			field700_a = value.As<string[]>();
		}
		if (P_0.TryGetProperty(Type58_a.field727_b, out var value2))
		{
			field701_A = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type58_a.field728_C, out var value3))
		{
			field702_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type58_a.field729_c, out var value4))
		{
			field703_B = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type58_a.field730_D, out var value5))
		{
			field704_A = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type58_a.field731_d, out var value6))
		{
			field705_a = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type58_a.field732_E, out var value7))
		{
			field708_A = value7.As<Node3D>();
		}
		if (P_0.TryGetProperty(Type58_a.field733_e, out var value8))
		{
			field709_A = value8.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type58_a.field734_F, out var value9))
		{
			field710_a = value9.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type58_a.field735_f, out var value10))
		{
			field711_B = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type58_a.field736_G, out var value11))
		{
			field712_c = value11.As<float>();
		}
		if (P_0.TryGetProperty(Type58_a.field737_g, out var value12))
		{
			field713_a = value12.As<int>();
		}
	}

	[CompilerGenerated]
	private bool Method523_A(Type2218_f P_0)
	{
		if (P_0.field17910_A == Def.UpgradeId && P_0.field17911_a != null)
		{
			return P_0.field17911_a.EndsWith("/stool.glb");
		}
		return false;
	}

	[CompilerGenerated]
	private void Method524_C()
	{
		base.Rig.field379_c = 0.8f - base.Pos.Y;
		base.Rig.Method295_A(Anim.WorkSeated, 0.4f);
	}

	[CompilerGenerated]
	private void Method525_c()
	{
		base.Rig.field379_c = 0.8f - base.Pos.Y;
		base.Rig.Method295_A(Anim.WorkBench, 0.4f);
	}

	[CompilerGenerated]
	private void Method526_D()
	{
		Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
		base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 0.8f) - base.Pos.Y;
		base.Rig.Method295_A(Anim.WorkSeated, 0.4f);
	}

	[CompilerGenerated]
	private void Method527_d()
	{
		Type2216_e type2216_e = base.Layout.Method18701_A("bench", 0);
		base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 0.8f) - base.Pos.Y;
		base.Rig.Method295_A(Anim.WorkBench, 0.4f);
	}
}
