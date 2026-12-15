using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1543_b : Type1422_Q
{
	public class Type1544_A : Type1423_A
	{
		public static readonly StringName field14568_A = "Build";
	}

	public class Type1545_a : Type1424_a
	{
		public static readonly StringName field14569_A = "Facts";

		public static readonly StringName field14570_a = "TrailName";

		public static readonly StringName field14571_B = "_facts";
	}

	public class Type1546_B : Type1425_B
	{
	}

	private readonly string field14567_A;

	public string Facts => field14567_A;

	protected override string TrailName => "TrailDialog";

	public Type1543_b()
	{
	}

	public Type1543_b(string P_0)
	{
		field14567_A = P_0 ?? "";
		field13976_A = 1040f;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.AddChild(Type1613_A.Method15105_A(Type1472_V.Kind.Info, 62f, Type1419_p.field13951_I, Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("GAME TERTUTUP SENDIRI"), 40, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Terakhir kali game ini tertutup sendiri saat kamu bermain. Maaf, ya. Progresmu tersimpan sampai simpanan otomatis terakhir.\n\nSupaya bisa kami perbaiki, tolong kirim tangkapan layar ini ke pengembang:"), 26, Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 14, 14);
		Label label = Type1419_p.Method14073_A(field14567_A, 21, Type1419_p.field13940_c);
		label.Name = "Facts";
		panelContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Mengerti"), BtnStyle.Yellow, 28, base.Method14116_C);
		type1446_h.field14069_A = "ui_confirm";
		type1446_h.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type1544_A.field14568_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1544_A.field14568_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1544_A.field14568_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type1545_a.field14569_A)
		{
			from = Facts;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1545_a.field14570_a)
		{
			from = TrailName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1545_a.field14571_B)
		{
			value = VariantUtils.CreateFrom(in field14567_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1545_a.field14571_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1545_a.field14569_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1545_a.field14570_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
