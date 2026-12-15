using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_C;
using Recovered_a;
using ServisJaya;

namespace Recovered_d;

public sealed class Type52_X : Actor
{
	public class Type53_A : Type6_B
	{
		public static readonly StringName field689_A = "Setup";

		public static readonly StringName field690_a = "AtPost";

		public static readonly StringName field691_B = "OnSpoke";

		public static readonly StringName field692_b = "Tick";
	}

	public class Type54_a : Type7_b
	{
		public static readonly StringName field693_A = "AmbientPartner";

		public static readonly StringName field694_a = "_atPost";

		public static readonly StringName field695_B = "_serve";

		public static readonly StringName field696_b = "_clock";
	}

	public class Type55_B : Type8_C
	{
	}

	public Actor field684_A;

	private bool field685_A;

	private float field686_A;

	private float field687_a;

	private Type1279_k field688_A;

	public void Method476_A(bool P_0)
	{
		field3_A = "Pak Budi";
		field5_a = 1.2f;
		field8_C = -18f;
		base.Rig.field369_A.field347_A = 0f;
		Type2214_d type2214_d = base.Layout.Method18698_A("kasir_stand");
		if (P_0)
		{
			Method28_A(0.5f);
			Method32_A(type2214_d.field17895_A, true);
			Method34_b(type2214_d.field17896_A);
			Method38_A(delegate
			{
				field685_A = true;
				Method477_A();
				base.Rig.Method296_A(Anim.Wave, 1.7f);
			});
		}
		else
		{
			field685_A = true;
			Method477_A();
		}
	}

	private void Method477_A()
	{
		Type2216_e type2216_e = base.Layout.Method18701_A("counter", 0);
		base.Rig.field379_c = (type2216_e?.field17901_A.Y ?? 1f) - base.Pos.Y;
		Type2217_F type2217_F = base.Layout.Method18702_B("register");
		base.Rig.field380_B = false;
		if (type2217_F != null)
		{
			Vector3 vector = type2217_F.field17906_A - base.Pos;
			float s = Mathf.DegToRad(field4_A);
			float num = Mathf.Sin(s);
			float num2 = Mathf.Cos(s);
			Vector3 field381_A = new Vector3(vector.X * num2 - vector.Z * num, vector.Y + 0.12f, vector.X * num + vector.Z * num2);
			if (field381_A.Z > 0.15f && field381_A.Z < 0.85f && Mathf.Abs(field381_A.X) < 0.6f)
			{
				base.Rig.field380_B = true;
				base.Rig.field381_A = field381_A;
			}
		}
	}

	public void Method478_a()
	{
		if (field685_A)
		{
			if (field686_A <= 0f && base.Mgr.Audible)
			{
				Type841_x.Audio?.Method561_A("typing", -13f, 1f, 0.05f, 1.5f);
			}
			field686_A = 4.4f;
		}
	}

	public override void Virtual_A(float P_0, bool P_1)
	{
		if (field685_A)
		{
			if (base.Mgr.Live)
			{
				Type1279_k type1279_k = Type841_x.Sim?.CounterVisit;
				CustomerActor customerActor = base.Mgr.Method165_a(type1279_k);
				field11_A = ((customerActor != null && !customerActor.HasPath) ? new Vector3?(customerActor.HeadAnchor) : ((Vector3?)null));
				if (type1279_k != null && type1279_k != field688_A && type1279_k.Phase == VisitPhase.AtCounter && customerActor != null && !customerActor.HasPath)
				{
					field688_A = type1279_k;
					if (field686_A <= 0f)
					{
						base.Rig.Method296_A(Anim.Wave, 1.6f);
					}
				}
				if (field686_A > 0f)
				{
					field686_A -= P_0;
					base.Rig.Method297_A();
					base.Rig.Method295_A(Anim.Cashier, 0.3f);
				}
				else
				{
					base.Rig.Method295_A(Anim.Idle, 0.35f);
				}
			}
			else
			{
				field687_a += P_0;
				float num = field687_a % 19f;
				field11_A = ((field684_A != null && num < 12f) ? new Vector3?(field684_A.HeadAnchor) : ((Vector3?)null));
				base.Rig.Method295_A((num < 6f) ? Anim.Listen : ((num < 12f) ? Anim.Talk : Anim.Cashier), 0.4f);
			}
		}
		base.Virtual_A(P_0, P_1);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type53_A.field689_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "walkIn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type53_A.field690_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type53_A.field691_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type53_A.field692_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type53_A.field689_A && P_1.Count == 1)
		{
			Method476_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type53_A.field690_a && P_1.Count == 0)
		{
			Method477_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type53_A.field691_B && P_1.Count == 0)
		{
			Method478_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type53_A.field692_b && P_1.Count == 2)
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
		if (method == Type53_A.field689_A)
		{
			return true;
		}
		if (method == Type53_A.field690_a)
		{
			return true;
		}
		if (method == Type53_A.field691_B)
		{
			return true;
		}
		if (method == Type53_A.field692_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type54_a.field693_A)
		{
			field684_A = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type54_a.field694_a)
		{
			field685_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type54_a.field695_B)
		{
			field686_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type54_a.field696_b)
		{
			field687_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type54_a.field693_A)
		{
			value = VariantUtils.CreateFrom(in field684_A);
			return true;
		}
		if (name == Type54_a.field694_a)
		{
			value = VariantUtils.CreateFrom(in field685_A);
			return true;
		}
		if (name == Type54_a.field695_B)
		{
			value = VariantUtils.CreateFrom(in field686_A);
			return true;
		}
		if (name == Type54_a.field696_b)
		{
			value = VariantUtils.CreateFrom(in field687_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type54_a.field693_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type54_a.field694_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type54_a.field695_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type54_a.field696_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type54_a.field693_A, Variant.From(in field684_A));
		P_0.AddProperty(Type54_a.field694_a, Variant.From(in field685_A));
		P_0.AddProperty(Type54_a.field695_B, Variant.From(in field686_A));
		P_0.AddProperty(Type54_a.field696_b, Variant.From(in field687_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type54_a.field693_A, out var value))
		{
			field684_A = value.As<Actor>();
		}
		if (P_0.TryGetProperty(Type54_a.field694_a, out var value2))
		{
			field685_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type54_a.field695_B, out var value3))
		{
			field686_A = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type54_a.field696_b, out var value4))
		{
			field687_a = value4.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method489_B()
	{
		field685_A = true;
		Method477_A();
		base.Rig.Method296_A(Anim.Wave, 1.7f);
	}
}
