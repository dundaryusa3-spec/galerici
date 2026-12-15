using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_b;
using Recovered_c;

namespace Recovered_d;

public static class Type2154_A
{
	public static Control Method18334_A(Type1472_V.Kind P_0, string P_1, Color P_2)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(P_2, 0.13f), 10, 2, P_2);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 8f;
		styleBoxFlat.ContentMarginBottom = 10f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_2,
			field14191_A = 26f,
			SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
		}, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_1, 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(300f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		obj.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		return obj;
	}

	public static void Method18335_A(VBoxContainer P_0, Type1218_G P_1, Type1198_z P_2)
	{
		Type1201_B type1201_B = P_1.Method12319_b(P_2);
		Type1199_A type1199_A = Type1200_a.Method11506_A(type1201_B.Rank);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Method18336_A(Type870_c.Method6855_b("PANGKAT")), forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2079_u
		{
			field17367_A = P_2.MaxRank,
			field17368_a = type1201_B.Rank,
			field17369_A = 22f,
			field17372_A = Type1472_V.Kind.Star,
			field17370_A = Type1419_p.field13944_e
		}, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(type1199_A.Name), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, Node.InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		int num = P_1.Method12329_d(P_2);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Method18336_A(Type870_c.Method6855_b("JAM TERBANG")), forceReadableName: false, Node.InternalMode.Disabled);
		if (num > 0)
		{
			bool flag = type1201_B.Hours >= num;
			hBoxContainer2.AddChild(new Type2071_t
			{
				Value = (float)type1201_B.Hours / (float)num,
				field17340_A = 14f,
				CustomMinimumSize = new Vector2(150f, 14f),
				field17338_a = (flag ? Type1419_p.field13944_e : Type1419_p.field13945_F)
			}, forceReadableName: false, Node.InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A($"{type1201_B.Hours}/{num}", 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, Node.InternalMode.Disabled);
			if (flag)
			{
				hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("PENUH"), Type1419_p.field13946_f, Type1419_p.field13955_K, 16, Type1472_V.Kind.Check, true), forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
		else
		{
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pangkat tertinggi"), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, Node.InternalMode.Disabled);
		}
		P_0.AddChild(hBoxContainer2, forceReadableName: false, Node.InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
		hBoxContainer3.AddChild(Method18336_A(Type870_c.Method6855_b("KEAHLIAN")), forceReadableName: false, Node.InternalMode.Disabled);
		HFlowContainer hFlowContainer = new HFlowContainer
		{
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		hFlowContainer.AddThemeConstantOverride("h_separation", 6);
		hFlowContainer.AddThemeConstantOverride("v_separation", 4);
		foreach (string skill in type1201_B.Skills)
		{
			hFlowContainer.AddChild(Type2049_R.Method17855_A(Method18337_a(skill), Type1419_p.field13946_f, Type1419_p.field13955_K, 16), forceReadableName: false, Node.InternalMode.Disabled);
		}
		if (type1201_B.Course != null)
		{
			hFlowContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("{0}: kursus", Method18337_a(type1201_B.Course)), Type1419_p.field13950_h.Darkened(0.08f), Type1419_p.field13955_K, 16, Type1472_V.Kind.Clock), forceReadableName: false, Node.InternalMode.Disabled);
		}
		int num2 = P_2.MaxSkills - type1201_B.Skills.Count - ((type1201_B.Course != null) ? 1 : 0);
		for (int i = 0; i < num2; i++)
		{
			hFlowContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("kosong"), new Color(0f, 0f, 0f, 0.12f), Type1419_p.field13940_c, 16), forceReadableName: false, Node.InternalMode.Disabled);
		}
		hBoxContainer3.AddChild(hFlowContainer, forceReadableName: false, Node.InternalMode.Disabled);
		P_0.AddChild(hBoxContainer3, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_1.Method12337_f(P_2) ? Type870_c.Method6859_A("Hari ini ia kursus {0} dan tidak masuk. Besok ia kembali.", Type1202_b.Method11534_B(type1201_B.Course)) : ((type1201_B.Skills.Count > 0) ? Type870_c.Method6859_A("Keahliannya sampai kesulitan {0}. Perangkat lain hanya yang ringan (1-{1}).", type1199_A.MaxDifficulty, P_2.MaxDifficulty) : Type870_c.Method6859_A("Belum punya keahlian: semua perangkat hanya yang ringan (kesulitan 1-{0}).", P_2.MaxDifficulty)), 20, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(240f, 0f);
		P_0.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
	}

	[CompilerGenerated]
	internal static Label Method18336_A(string P_0)
	{
		Label label = Type2049_R.Method17864_A(P_0, 17, Type1419_p.field13941_D);
		label.CustomMinimumSize = new Vector2(132f, 0f);
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		return label;
	}

	[CompilerGenerated]
	internal static string Method18337_a(string P_0)
	{
		string text = Type1082_a.Method10204_a(P_0)?.Short;
		if (text == null)
		{
			return P_0;
		}
		return Type870_c.Method6855_b(text);
	}
}
