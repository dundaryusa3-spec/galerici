using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1627_r : Type1422_Q
{
	public class Type1628_A : Type1423_A
	{
		public static readonly StringName field14836_A = "Build";

		public static readonly StringName field14837_a = "Enter";

		public static readonly StringName field14838_B = "Say";

		public static readonly StringName field14839_b = "Submit";
	}

	public class Type1629_a : Type1424_a
	{
		public static readonly StringName field14840_A = "Note";

		public static readonly StringName field14841_a = "_field";

		public static readonly StringName field14842_B = "_note";

		public static readonly StringName field14843_b = "_submit";

		public static readonly StringName field14844_C = "_busy";
	}

	public class Type1630_B : Type1425_B
	{
	}

	private readonly Action field14831_A;

	private LineEdit field14832_A;

	private Label field14833_A;

	private Type1446_h field14834_A;

	private bool field14835_A;

	public string Note
	{
		get
		{
			if (field14833_A == null || !field14833_A.Visible)
			{
				return "";
			}
			return field14833_A.Text;
		}
	}

	public Type1627_r(Action P_0 = null)
	{
		field14831_A = P_0;
		field13976_A = 760f;
		field13975_B = false;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.AddChild(Type1613_A.Method15105_A(Type1472_V.Kind.Trophy, 62f, Type1419_p.field13951_I, Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("NAMA DI PAPAN"), 42, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Nama ini yang dilihat pemain lain di papan peringkat. 3 sampai 20 karakter: huruf, angka, spasi, titik, dan tanda hubung."), 25, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		field14832_A = new LineEdit
		{
			Name = "NameField",
			Text = Type953_N.MyName,
			PlaceholderText = Type870_c.Method6855_b("Ketik nama di sini"),
			MaxLength = 20,
			Alignment = HorizontalAlignment.Center,
			CustomMinimumSize = new Vector2(0f, 84f),
			CaretBlink = true,
			ContextMenuEnabled = false
		};
		field14832_A.AddThemeStyleboxOverride("normal", Type1419_p.Method14062_A(Type1419_p.field13936_a, 10, 3, Type1419_p.field13938_b, 0, 12f));
		field14832_A.AddThemeStyleboxOverride("focus", Type1419_p.Method14062_A(Type1419_p.field13936_a, 10, 3, Type1419_p.field13943_E, 0, 12f));
		field14832_A.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
		field14832_A.AddThemeColorOverride("caret_color", Type1419_p.field13939_C);
		field14832_A.AddThemeColorOverride("selection_color", new Color(Type1419_p.field13943_E, 0.6f));
		field14832_A.AddThemeFontOverride("font", Type1419_p.FontBold);
		field14832_A.AddThemeFontSizeOverride("font_size", 40);
		field14832_A.AddThemeColorOverride("font_placeholder_color", new Color(Type1419_p.field13940_c, 0.55f));
		field14832_A.TextSubmitted += delegate
		{
			Method15174_a();
		};
		P_0.AddChild(field14832_A, forceReadableName: false, InternalMode.Disabled);
		field14833_A = Type1419_p.Method14073_A("", 24, Type1419_p.field13948_g, true);
		field14833_A.Name = "Note";
		field14833_A.Visible = false;
		P_0.AddChild(field14833_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Batal"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.Name = "Cancel";
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field14834_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Simpan"), BtnStyle.Yellow, 28, Method15174_a);
		field14834_A.Name = "Submit";
		field14834_A.field14069_A = "ui_confirm";
		field14834_A.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer2.AddChild(field14834_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			field14832_A.CallDeferred(MethodName.GrabFocus);
		}
	}

	public void Method15172_A(string P_0)
	{
		field14832_A.Text = P_0 ?? "";
		Method15174_a();
	}

	private void Method15173_A(string P_0, bool P_1)
	{
		field14833_A.Text = P_0;
		field14833_A.AddThemeColorOverride("font_color", P_1 ? Type1419_p.field13948_g : Type1419_p.field13946_f);
		field14833_A.Visible = P_0.Length > 0;
	}

	public void Method15174_a()
	{
		if (field14835_A)
		{
			return;
		}
		string text = field14832_A.Text.Trim();
		if (text.Length < 3)
		{
			Method15173_A(Type870_c.Method6855_b("Nama paling sedikit 3 karakter."), true);
			return;
		}
		Method15173_A(Type870_c.Method6855_b("Sebentar..."), false);
		field14835_A = true;
		field14834_A.Disabled = true;
		Type953_N.Method7544_A(text, delegate(Type961_O P_0)
		{
			if (GodotObject.IsInstanceValid(this))
			{
				field14835_A = false;
				field14834_A.Disabled = false;
				if (P_0.Ok)
				{
					field14831_A?.Invoke();
					Method14116_C();
				}
				else
				{
					Method15173_A((P_0.field8585_B == "nama_ditolak") ? Type870_c.Method6855_b("Nama itu tidak bisa dipakai. Coba nama lain.") : Type870_c.Method6855_b("Nama belum bisa disimpan. Periksa internet, lalu coba lagi."), true);
				}
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1628_A.field14836_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1628_A.field14837_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1628_A.field14838_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "bad", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1628_A.field14839_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1628_A.field14836_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1628_A.field14837_a && P_1.Count == 1)
		{
			Method15172_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1628_A.field14838_B && P_1.Count == 2)
		{
			Method15173_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1628_A.field14839_b && P_1.Count == 0)
		{
			Method15174_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1628_A.field14836_A)
		{
			return true;
		}
		if (method == Type1628_A.field14837_a)
		{
			return true;
		}
		if (method == Type1628_A.field14838_B)
		{
			return true;
		}
		if (method == Type1628_A.field14839_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1629_a.field14841_a)
		{
			field14832_A = VariantUtils.ConvertTo<LineEdit>(in value);
			return true;
		}
		if (name == Type1629_a.field14842_B)
		{
			field14833_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1629_a.field14843_b)
		{
			field14834_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1629_a.field14844_C)
		{
			field14835_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1629_a.field14840_A)
		{
			value = VariantUtils.CreateFrom<string>(Note);
			return true;
		}
		if (name == Type1629_a.field14841_a)
		{
			value = VariantUtils.CreateFrom(in field14832_A);
			return true;
		}
		if (name == Type1629_a.field14842_B)
		{
			value = VariantUtils.CreateFrom(in field14833_A);
			return true;
		}
		if (name == Type1629_a.field14843_b)
		{
			value = VariantUtils.CreateFrom(in field14834_A);
			return true;
		}
		if (name == Type1629_a.field14844_C)
		{
			value = VariantUtils.CreateFrom(in field14835_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1629_a.field14841_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1629_a.field14842_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1629_a.field14843_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1629_a.field14844_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1629_a.field14840_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1629_a.field14841_a, Variant.From(in field14832_A));
		P_0.AddProperty(Type1629_a.field14842_B, Variant.From(in field14833_A));
		P_0.AddProperty(Type1629_a.field14843_b, Variant.From(in field14834_A));
		P_0.AddProperty(Type1629_a.field14844_C, Variant.From(in field14835_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1629_a.field14841_a, out var value))
		{
			field14832_A = value.As<LineEdit>();
		}
		if (P_0.TryGetProperty(Type1629_a.field14842_B, out var value2))
		{
			field14833_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1629_a.field14843_b, out var value3))
		{
			field14834_A = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1629_a.field14844_C, out var value4))
		{
			field14835_A = value4.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method15183_a(string P_0)
	{
		Method15174_a();
	}

	[CompilerGenerated]
	private void Method15184_A(Type961_O P_0)
	{
		if (GodotObject.IsInstanceValid(this))
		{
			field14835_A = false;
			field14834_A.Disabled = false;
			if (P_0.Ok)
			{
				field14831_A?.Invoke();
				Method14116_C();
			}
			else
			{
				Method15173_A((P_0.field8585_B == "nama_ditolak") ? Type870_c.Method6855_b("Nama itu tidak bisa dipakai. Coba nama lain.") : Type870_c.Method6855_b("Nama belum bisa disimpan. Periksa internet, lalu coba lagi."), true);
			}
		}
	}
}
