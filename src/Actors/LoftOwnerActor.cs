using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_d;

[ScriptPath("res://src/Actors/LoftOwnerActor.cs")]
public sealed class LoftOwnerActor : Actor
{
	private struct Type40_A
	{
		public string field571_A;

		public Action field572_A;
	}

	public class Type41_a : Type6_B
	{
		public static readonly StringName field573_A = "Setup";

		public static readonly StringName field574_a = "PlaceAt";

		public static readonly StringName field575_B = "FreeWalk";

		public static readonly StringName field576_b = "OnHold";

		public static readonly StringName field577_C = "LeaveStool";

		public static readonly StringName field578_c = "StartOrder";

		public static readonly StringName field579_D = "Arrived";

		public static readonly StringName field580_d = "ApplyPose";

		public static readonly StringName field581_E = "RefreshPose";

		public static readonly StringName field582_e = "Tick";
	}

	public class Type42_B : Type7_b
	{
		public static readonly StringName field583_A = "HasOrders";

		public static readonly StringName field584_a = "AtMarker";

		public static readonly StringName field585_B = "AtDesk";

		public static readonly StringName field586_b = "DeskStands";

		public static readonly StringName field587_C = "_at";

		public static readonly StringName field588_c = "_heading";

		public static readonly StringName field589_D = "_hasStool";

		public static readonly StringName field590_d = "_stoolCentre";

		public static readonly StringName field591_E = "_deskYaw";
	}

	public class Type43_b : Type8_C
	{
	}

	public const string field560_A = "desk_spot";

	public const string field561_a = "stairs_spot";

	private readonly List<Type40_A> field562_A = new List<Type40_A>();

	private string field563_B;

	private string field564_b;

	private Vector3? field565_A;

	private Action field566_A;

	private bool field567_A;

	private Type2215_E field568_A;

	private Vector3 field569_A;

	private float field570_A;

	public bool HasOrders
	{
		get
		{
			if (field562_A.Count <= 0)
			{
				return field564_b != null;
			}
			return true;
		}
	}

	public string AtMarker
	{
		get
		{
			if (!base.HasPath && field564_b == null)
			{
				return field563_B;
			}
			return null;
		}
	}

	public bool AtDesk
	{
		get
		{
			if (field563_B == "desk_spot" && base.OnSeat)
			{
				return !base.Busy;
			}
			return false;
		}
	}

	private bool DeskStands
	{
		get
		{
			if (field567_A)
			{
				return Type841_x.Sim?.HasProjectDesk ?? false;
			}
			return false;
		}
	}

	public void Method375_A()
	{
		field3_A = "Mas Raka";
		field5_a = 1.75f;
		field7_b = 560f;
		field8_C = -15f;
		base.Rig.field369_A.field347_A = 0f;
		base.Rig.field369_A.field348_a = 1.05f;
		base.Rig.field369_A.field349_B = 1f;
		field566_A = Method384_C;
		if (base.Layout.field17935_A.TryGetValue("desk_seat", out var value) && base.Layout.Method18699_a("desk_spot"))
		{
			field567_A = true;
			field570_A = base.Layout.Method18698_A("desk_spot").field17896_A;
			field569_A = new Vector3(value.X, base.Mgr.Method196_a(value), value.Z);
			field568_A = new Type2215_E
			{
				field17897_A = "desk_seat",
				field17898_A = value,
				field17899_A = field570_A - 90f
			};
		}
	}

	public void Method377_A(string P_0)
	{
		Type2214_d type2214_d = base.Layout.Method18698_A(P_0);
		field562_A.Clear();
		field564_b = null;
		field565_A = null;
		field11_A = null;
		if (P_0 == "desk_spot" && DeskStands)
		{
			Method27_A(field568_A, Anim.Sit);
			Method41_B(field569_A, field570_A);
		}
		else
		{
			Method26_A(new Vector3(type2214_d.field17895_A.X, base.Mgr.Method196_a(type2214_d.field17895_A), type2214_d.field17895_A.Z), type2214_d.field17896_A);
		}
		field563_B = P_0;
		Method385_A(P_0, 0.01f);
		base.Rig.Method299_a();
	}

	public void Method378_A(string P_0, Action P_1)
	{
		field565_A = null;
		if (!HasOrders && !base.HasPath && !base.Busy && field563_B == P_0)
		{
			float num = ((P_0 == "desk_spot" && base.Seated) ? field570_A : base.Layout.Method18698_A(P_0).field17896_A);
			if (!base.Seated && Mathf.Abs(Type1078_Z.Method10156_A(field4_A, num)) > 3f)
			{
				Method34_b(num);
			}
			Method380_A(P_1);
		}
		else
		{
			field562_A.Add(new Type40_A
			{
				field571_A = P_0,
				field572_A = P_1
			});
		}
	}

	public void Method379_A(Vector3 P_0)
	{
		if (Method381_a() || HasOrders)
		{
			return;
		}
		if (base.InTransition)
		{
			field565_A = P_0;
			return;
		}
		field565_A = null;
		Vector3 vector = base.Layout.field17938_A?.Method18685_A(P_0) ?? new Vector3(P_0.X, 0f, P_0.Z);
		Method31_a();
		field563_B = null;
		if (base.Seated)
		{
			Method382_B();
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle);
		}
		Method32_A(vector);
	}

	private static void Method380_A(Action P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			P_0();
		}
		catch (Exception ex)
		{
			GD.PushError("[Actors] the owner's callback upstairs failed: " + ex);
		}
	}

	private bool Method381_a()
	{
		if (!Type1422_Q.AnyOpen && base.Mgr.Shop.Active)
		{
			if (Type841_x.Root != null)
			{
				return Type841_x.Root.Transitioning;
			}
			return false;
		}
		return true;
	}

	private void Method382_B()
	{
		base.Rig.Method295_A(Anim.Sit, 0.3f);
		Method40_A(field569_A, field568_A.field17899_A, 0.45f);
		Method45_B();
	}

	private void Method383_b()
	{
		Type40_A type40_A = field562_A[0];
		field564_b = type40_A.field571_A;
		field563_B = null;
		Method31_a();
		field11_A = null;
		if (base.Seated)
		{
			Method382_B();
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle);
		}
		if (type40_A.field571_A == "desk_spot" && DeskStands)
		{
			Method39_A(field568_A);
			Method40_A(field569_A, field570_A, 0.5f);
			Method38_A(field566_A);
		}
		else
		{
			Type2214_d type2214_d = base.Layout.Method18698_A(type40_A.field571_A);
			Method32_A(type2214_d.field17895_A, true);
			Method34_b(type2214_d.field17896_A);
			Method38_A(field566_A);
		}
	}

	private void Method384_C()
	{
		string text = field564_b;
		field564_b = null;
		field563_B = text;
		Method385_A(text, 0.35f);
		while (field562_A.Count > 0 && field562_A[0].field571_A == text)
		{
			Action field572_A = field562_A[0].field572_A;
			field562_A.RemoveAt(0);
			Method380_A(field572_A);
		}
	}

	private void Method385_A(string P_0, float P_1)
	{
		if (P_0 == "desk_spot" && base.Seated)
		{
			Type1308_t type1308_t = Type841_x.Sim?.Project;
			bool flag = type1308_t != null && !type1308_t.Done;
			base.Rig.field379_c = (base.Layout.Method18701_A("project", 0)?.field17901_A.Y ?? 0.82f) - base.Pos.Y;
			base.Rig.Method295_A(flag ? Anim.WorkSeated : Anim.Sit, P_1);
		}
		else
		{
			base.Rig.Method295_A(Anim.Idle, P_1);
		}
	}

	public void Method386_c()
	{
		if (field563_B == "desk_spot" && base.Seated && !base.Busy && field564_b == null)
		{
			Method385_A("desk_spot", 0.4f);
		}
	}

	public override void Virtual_A(float P_0, bool P_1)
	{
		bool flag = Method381_a();
		Vector3? vector = field565_A;
		if (vector.HasValue)
		{
			Vector3 valueOrDefault = vector.GetValueOrDefault();
			if (!base.InTransition)
			{
				field565_A = null;
				Method379_A(valueOrDefault);
			}
		}
		if (field564_b == null && field562_A.Count > 0 && !flag && !base.InTransition)
		{
			Method383_b();
		}
		base.Virtual_A(P_0, P_1);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type41_a.field573_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field574_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type41_a.field575_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type41_a.field576_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field577_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field578_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field579_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field580_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type41_a.field581_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type41_a.field582_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type41_a.field573_A && P_1.Count == 0)
		{
			Method375_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field574_a && P_1.Count == 1)
		{
			Method377_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field575_B && P_1.Count == 1)
		{
			Method379_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field576_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method381_a());
			return true;
		}
		if (method == Type41_a.field577_C && P_1.Count == 0)
		{
			Method382_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field578_c && P_1.Count == 0)
		{
			Method383_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field579_D && P_1.Count == 0)
		{
			Method384_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field580_d && P_1.Count == 2)
		{
			Method385_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field581_E && P_1.Count == 0)
		{
			Method386_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type41_a.field582_e && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type41_a.field573_A)
		{
			return true;
		}
		if (method == Type41_a.field574_a)
		{
			return true;
		}
		if (method == Type41_a.field575_B)
		{
			return true;
		}
		if (method == Type41_a.field576_b)
		{
			return true;
		}
		if (method == Type41_a.field577_C)
		{
			return true;
		}
		if (method == Type41_a.field578_c)
		{
			return true;
		}
		if (method == Type41_a.field579_D)
		{
			return true;
		}
		if (method == Type41_a.field580_d)
		{
			return true;
		}
		if (method == Type41_a.field581_E)
		{
			return true;
		}
		if (method == Type41_a.field582_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type42_B.field587_C)
		{
			field563_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type42_B.field588_c)
		{
			field564_b = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type42_B.field589_D)
		{
			field567_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type42_B.field590_d)
		{
			field569_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == Type42_B.field591_E)
		{
			field570_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type42_B.field583_A)
		{
			from = HasOrders;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type42_B.field584_a)
		{
			value = VariantUtils.CreateFrom<string>(AtMarker);
			return true;
		}
		if (name == Type42_B.field585_B)
		{
			from = AtDesk;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type42_B.field586_b)
		{
			from = DeskStands;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type42_B.field587_C)
		{
			value = VariantUtils.CreateFrom(in field563_B);
			return true;
		}
		if (name == Type42_B.field588_c)
		{
			value = VariantUtils.CreateFrom(in field564_b);
			return true;
		}
		if (name == Type42_B.field589_D)
		{
			value = VariantUtils.CreateFrom(in field567_A);
			return true;
		}
		if (name == Type42_B.field590_d)
		{
			value = VariantUtils.CreateFrom(in field569_A);
			return true;
		}
		if (name == Type42_B.field591_E)
		{
			value = VariantUtils.CreateFrom(in field570_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type42_B.field587_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type42_B.field588_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type42_B.field589_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type42_B.field590_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type42_B.field591_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type42_B.field583_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type42_B.field584_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type42_B.field585_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type42_B.field586_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type42_B.field587_C, Variant.From(in field563_B));
		P_0.AddProperty(Type42_B.field588_c, Variant.From(in field564_b));
		P_0.AddProperty(Type42_B.field589_D, Variant.From(in field567_A));
		P_0.AddProperty(Type42_B.field590_d, Variant.From(in field569_A));
		P_0.AddProperty(Type42_B.field591_E, Variant.From(in field570_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type42_B.field587_C, out var value))
		{
			field563_B = value.As<string>();
		}
		if (P_0.TryGetProperty(Type42_B.field588_c, out var value2))
		{
			field564_b = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type42_B.field589_D, out var value3))
		{
			field567_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type42_B.field590_d, out var value4))
		{
			field569_A = value4.As<Vector3>();
		}
		if (P_0.TryGetProperty(Type42_B.field591_E, out var value5))
		{
			field570_A = value5.As<float>();
		}
	}
}
