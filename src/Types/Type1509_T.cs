using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_k;

public class Type1509_T : Type1422_Q
{
	public class Type1510_A : Type1423_A
	{
		public static readonly StringName field14348_A = "Build";

		public static readonly StringName field14349_a = "Answer";

		public static readonly StringName field14350_B = "Remember";

		public static readonly StringName field14351_b = "SignIn";
	}

	public class Type1511_a : Type1424_a
	{
		public static readonly StringName field14352_A = "_answered";
	}

	public class Type1512_B : Type1425_B
	{
	}

	private bool field14347_A;

	public static bool Due
	{
		get
		{
			if (Type841_x.Settings != null && !Type841_x.Settings.SignInAsked && Type924_h.Active && !Type898_F.field8128_A && !Type898_F.SignedIn && !Type898_F.Working && Type924_h.Method7175_a("akun"))
			{
				return Type921_H.Provider != null;
			}
			return false;
		}
	}

	public Type1509_T()
	{
		field13976_A = 860f;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("SIMPAN TOKOMU DI CLOUD"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Masuk supaya ketiga slot tokomu tersimpan di cloud dan bisa dilanjutkan di perangkat lain. Sebagai tamu, toko hanya tersimpan di perangkat ini."), 25, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(12);
		vBoxContainer.Name = "Actions";
		Type1446_h type1446_h = Type1613_A.Method15099_A(Type921_H.Provider, 30, delegate
		{
			Method14521_a();
			Method14523_b();
		});
		type1446_h.Name = "SignIn";
		vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Main sebagai Tamu"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h2.Name = "Guest";
		type1446_h2.field14069_A = null;
		vBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Bisa masuk kapan saja nanti lewat tombol Cloud di layar judul."), 20, Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		A(Method14522_B);
	}

	private void Method14521_a()
	{
		field14347_A = true;
		field13980_a = null;
		Method14116_C();
	}

	private void Method14522_B()
	{
		if (Type841_x.Settings != null && !Type841_x.Settings.SignInAsked)
		{
			Type841_x.Settings.SignInAsked = true;
			if (!Type1045_v.Active)
			{
				Type841_x.Settings.Method9903_B();
			}
			GD.Print("[Account] the first question was answered: " + (field14347_A ? "sign in" : "guest"));
		}
	}

	public static void Method14523_b()
	{
		Type1478_q type1478_q = new Type1478_q();
		type1478_q.Method14110_B();
		type1478_q.Method14380_C();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1510_A.field14348_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1510_A.field14349_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1510_A.field14350_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1510_A.field14351_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1510_A.field14348_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1510_A.field14349_a && P_1.Count == 0)
		{
			Method14521_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1510_A.field14350_B && P_1.Count == 0)
		{
			Method14522_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1510_A.field14351_b && P_1.Count == 0)
		{
			Method14523_b();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14526_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1510_A.field14351_b && P_1.Count == 0)
		{
			Method14523_b();
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1510_A.field14348_A)
		{
			return true;
		}
		if (method == Type1510_A.field14349_a)
		{
			return true;
		}
		if (method == Type1510_A.field14350_B)
		{
			return true;
		}
		if (method == Type1510_A.field14351_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1511_a.field14352_A)
		{
			field14347_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1511_a.field14352_A)
		{
			value = VariantUtils.CreateFrom(in field14347_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1511_a.field14352_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1511_a.field14352_A, Variant.From(in field14347_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1511_a.field14352_A, out var value))
		{
			field14347_A = value.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14533_C()
	{
		Method14521_a();
		Method14523_b();
	}
}
