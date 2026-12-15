using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_c;

namespace Recovered_G;

public class Type511_D : Type1422_Q
{
	public class Type512_A : Type1423_A
	{
		public static readonly StringName field4560_A = "Build";

		public static readonly StringName field4561_a = "Note";
	}

	public class Type513_a : Type1424_a
	{
		public static readonly StringName field4562_A = "_reading";

		public static readonly StringName field4563_a = "_bands";
	}

	public class Type514_B : Type1425_B
	{
	}

	public static readonly (string meter, string value)[] field4557_A = new(string, string)[5]
	{
		("4700 mΩ", "4.7 Ohm"),
		("0.470 kΩ", "470 Ohm"),
		("4700 Ω", "4.7k Ohm"),
		("0.470 MΩ", "470k Ohm"),
		("4700 kΩ", "4.7M Ohm")
	};

	private readonly string field4558_A;

	private readonly string field4559_a;

	public Type511_D()
		: this(null, null)
	{
	}

	public Type511_D(string P_0, string P_1)
	{
		field4558_A = P_0;
		field4559_a = P_1;
		field13976_A = 1180f;
		field13975_B = true;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 12);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("CONTEKAN"), Type870_c.Method6855_b("tabel satuan dan warna gelang"), base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		if (!string.IsNullOrEmpty(field4559_a))
		{
			PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 12, 12);
			string text = (string.IsNullOrEmpty(field4558_A) ? Type870_c.Method6855_b("belum diukur") : field4558_A);
			panelContainer.AddChild(Type1419_p.Method14074_A(Type870_c.Method6859_A("[center]Multimeter: [b]{0}[/b]        Gelang: [b]{1}[/b][/center]", text, field4559_a), 25), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(40);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsStretchRatio = 0.8f;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1613_A.Method15102_A(Type870_c.Method6855_b("Satuan")), forceReadableName: false, InternalMode.Disabled);
		GridContainer gridContainer = new GridContainer
		{
			Columns = 3
		};
		gridContainer.AddThemeConstantOverride("h_separation", 16);
		gridContainer.AddThemeConstantOverride("v_separation", 6);
		gridContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Di multimeter"), 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		gridContainer.AddChild(Type1419_p.Method14080_A(8f), forceReadableName: false, InternalMode.Disabled);
		gridContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Nilainya"), 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		(string, string)[] array = field4557_A;
		for (int i = 0; i < array.Length; i++)
		{
			var (text2, text3) = array[i];
			gridContainer.AddChild(Type1419_p.Method14071_A(text2, 28, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			gridContainer.AddChild(Type1419_p.Method14071_A("=", 28, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			gridContainer.AddChild(Type1419_p.Method14071_A(text3, 28, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method3793_A(Type870_c.Method6855_b("Ω dibaca Ohm.  m = seperseribu,  k = seribu,  M = sejuta.")), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1613_A.Method15104_A(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type1613_A.Method15102_A(Type870_c.Method6855_b("Warna gelang")), forceReadableName: false, InternalMode.Disabled);
		GridContainer gridContainer2 = new GridContainer
		{
			Columns = 6
		};
		gridContainer2.AddThemeConstantOverride("h_separation", 12);
		gridContainer2.AddThemeConstantOverride("v_separation", 6);
		for (int j = 0; j < 5; j++)
		{
			int[] array2 = new int[2]
			{
				j,
				j + 5
			};
			for (int i = 0; i < array2.Length; i++)
			{
				int num = array2[i];
				Panel panel = new Panel
				{
					CustomMinimumSize = new Vector2(44f, 28f),
					SizeFlagsVertical = SizeFlags.ShrinkCenter,
					MouseFilter = MouseFilterEnum.Ignore
				};
				panel.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(QuizGame.Method3737_B(num), 6, 2, Type1419_p.field13939_C));
				gridContainer2.AddChild(panel, forceReadableName: false, InternalMode.Disabled);
				Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(QuizGame.field4410_A[num]), 27, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
				label.CustomMinimumSize = new Vector2(132f, 0f);
				gridContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
				Label label2 = Type1419_p.Method14071_A(num.ToString(), 28, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
				label2.CustomMinimumSize = new Vector2((num < 5) ? 64 : 24, 0f);
				gridContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
		}
		vBoxContainer2.AddChild(gridContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Method3793_A(Type870_c.Method6855_b("Gelang 1 dan 2 adalah angka, gelang 3 jumlah nol di belakangnya.\nKuning - Ungu - Merah = 4, 7, dua nol = 4700 Ohm = 4.7k Ohm.\nGelang 3 Emas: dibagi 10. Gelang 4 hanya toleransi.")), forceReadableName: false, InternalMode.Disabled);
	}

	private static Label Method3793_A(string P_0)
	{
		Label label = Type1419_p.Method14073_A(P_0, 22, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(200f, 0f);
		return label;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type512_A.field4560_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type512_A.field4561_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type512_A.field4560_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type512_A.field4561_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method3793_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3796_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type512_A.field4561_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method3793_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type512_A.field4560_A)
		{
			return true;
		}
		if (method == Type512_A.field4561_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type513_a.field4562_A)
		{
			value = VariantUtils.CreateFrom(in field4558_A);
			return true;
		}
		if (name == Type513_a.field4563_a)
		{
			value = VariantUtils.CreateFrom(in field4559_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type513_a.field4562_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type513_a.field4563_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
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
