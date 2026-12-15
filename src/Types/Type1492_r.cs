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
using ServisJaya;

namespace Recovered_k;

public class Type1492_r : Type1422_Q
{
	public class Type1493_A : Type1423_A
	{
		public static readonly StringName field14312_A = "Build";

		public static readonly StringName field14313_a = "Enter";

		public static readonly StringName field14314_B = "Say";

		public static readonly StringName field14315_b = "Submit";

		public static readonly StringName field14316_C = "OnClosed";

		public static readonly StringName field14317_c = "_Process";
	}

	public class Type1494_a : Type1424_a
	{
		public static readonly StringName field14318_A = "Note";

		public static readonly StringName field14319_a = "_field";

		public static readonly StringName field14320_B = "_note";

		public static readonly StringName field14321_b = "_submit";

		public static readonly StringName field14322_C = "_finished";
	}

	public class Type1495_B : Type1425_B
	{
	}

	private readonly Action<Type898_F.Type900_a> field14307_A;

	private LineEdit field14308_A;

	private Label field14309_A;

	private Type1446_h field14310_A;

	private bool field14311_A;

	public string Note
	{
		get
		{
			if (field14309_A == null || !field14309_A.Visible)
			{
				return "";
			}
			return field14309_A.Text;
		}
	}

	public Type1492_r(Action<Type898_F.Type900_a> P_0)
	{
		field14307_A = P_0;
		field13976_A = 760f;
		field13975_B = false;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.AddChild(Type1613_A.Method15105_A(Type1472_V.Kind.Lock, 62f, Type1419_p.field13951_I, Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KODE UNDANGAN"), 42, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Untuk sementara, simpanan cloud dibuka bertahap. Masukkan kode undangan yang dibagikan di Discord Sosy's Workbench."), 27, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		field14308_A = new LineEdit
		{
			Name = "Code",
			PlaceholderText = Type870_c.Method6855_b("Ketik kode di sini"),
			MaxLength = 40,
			Alignment = HorizontalAlignment.Center,
			CustomMinimumSize = new Vector2(0f, 84f),
			CaretBlink = true,
			ContextMenuEnabled = false
		};
		field14308_A.AddThemeStyleboxOverride("normal", Type1419_p.Method14062_A(Type1419_p.field13936_a, 10, 3, Type1419_p.field13938_b, 0, 12f));
		field14308_A.AddThemeStyleboxOverride("focus", Type1419_p.Method14062_A(Type1419_p.field13936_a, 10, 3, Type1419_p.field13943_E, 0, 12f));
		field14308_A.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
		field14308_A.AddThemeColorOverride("caret_color", Type1419_p.field13939_C);
		field14308_A.AddThemeColorOverride("selection_color", new Color(Type1419_p.field13943_E, 0.6f));
		field14308_A.AddThemeFontOverride("font", Type1419_p.FontBold);
		field14308_A.AddThemeFontSizeOverride("font_size", 40);
		field14308_A.AddThemeColorOverride("font_placeholder_color", new Color(Type1419_p.field13940_c, 0.55f));
		field14308_A.TextSubmitted += delegate
		{
			Method14452_a();
		};
		P_0.AddChild(field14308_A, forceReadableName: false, InternalMode.Disabled);
		field14309_A = Type1419_p.Method14073_A("", 24, Type1419_p.field13948_g, true);
		field14309_A.Name = "Note";
		field14309_A.Visible = false;
		P_0.AddChild(field14309_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Batal"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.Name = "Cancel";
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field14310_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Masuk"), BtnStyle.Yellow, 28, Method14452_a);
		field14310_A.Name = "Submit";
		field14310_A.field14069_A = "ui_confirm";
		field14310_A.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer2.AddChild(field14310_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			field14308_A.CallDeferred(MethodName.GrabFocus);
		}
	}

	public void Method14450_A(string P_0)
	{
		field14308_A.Text = P_0 ?? "";
		Method14452_a();
	}

	private void Method14451_A(string P_0, bool P_1)
	{
		field14309_A.Text = P_0;
		field14309_A.AddThemeColorOverride("font_color", P_1 ? Type1419_p.field13948_g : Type1419_p.field13946_f);
		field14309_A.Visible = P_0.Length > 0;
	}

	public void Method14452_a()
	{
		if (field14311_A || Type898_F.Working)
		{
			return;
		}
		string text = field14308_A.Text.Trim();
		if (text.Length == 0)
		{
			Method14451_A(Type1478_q.Method14379_A("undangan_diperlukan", ""), true);
			return;
		}
		Method14451_A(Type870_c.Method6855_b("Sebentar..."), false);
		field14310_A.Disabled = true;
		Type898_F.Method7024_A(text, delegate(Type898_F.Type900_a P_0)
		{
			if (GodotObject.IsInstanceValid(this) && !field14311_A)
			{
				field14310_A.Disabled = false;
				if (P_0.field8156_b)
				{
					Method14451_A(Type1478_q.Method14379_A(P_0.field8153_A, ""), true);
				}
				else
				{
					field14311_A = true;
					field14307_A?.Invoke(P_0);
					Method14116_C();
				}
			}
		});
	}

	protected override void Virtual_A()
	{
		if (!field14311_A)
		{
			field14311_A = true;
			Type898_F.Method7025_a(null);
			field14307_A?.Invoke(null);
		}
	}

	public override void _Process(double P_0)
	{
		if (Type976_p.IsMobile)
		{
			float num = DisplayServer.WindowGetSize().Y;
			float num2 = ((num > 1f) ? ((float)DisplayServer.VirtualKeyboardGetHeight() / num * GetViewportRect().Size.Y * 0.5f) : 0f);
			if (!Mathf.IsEqualApprox(base.Position.Y, 0f - num2))
			{
				base.Position = new Vector2(base.Position.X, 0f - num2);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1493_A.field14312_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1493_A.field14313_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "code", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1493_A.field14314_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "bad", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1493_A.field14315_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1493_A.field14316_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1493_A.field14317_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1493_A.field14312_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1493_A.field14313_a && P_1.Count == 1)
		{
			Method14450_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1493_A.field14314_B && P_1.Count == 2)
		{
			Method14451_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1493_A.field14315_b && P_1.Count == 0)
		{
			Method14452_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1493_A.field14316_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1493_A.field14317_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1493_A.field14312_A)
		{
			return true;
		}
		if (method == Type1493_A.field14313_a)
		{
			return true;
		}
		if (method == Type1493_A.field14314_B)
		{
			return true;
		}
		if (method == Type1493_A.field14315_b)
		{
			return true;
		}
		if (method == Type1493_A.field14316_C)
		{
			return true;
		}
		if (method == Type1493_A.field14317_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1494_a.field14319_a)
		{
			field14308_A = VariantUtils.ConvertTo<LineEdit>(in value);
			return true;
		}
		if (name == Type1494_a.field14320_B)
		{
			field14309_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1494_a.field14321_b)
		{
			field14310_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1494_a.field14322_C)
		{
			field14311_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1494_a.field14318_A)
		{
			value = VariantUtils.CreateFrom<string>(Note);
			return true;
		}
		if (name == Type1494_a.field14319_a)
		{
			value = VariantUtils.CreateFrom(in field14308_A);
			return true;
		}
		if (name == Type1494_a.field14320_B)
		{
			value = VariantUtils.CreateFrom(in field14309_A);
			return true;
		}
		if (name == Type1494_a.field14321_b)
		{
			value = VariantUtils.CreateFrom(in field14310_A);
			return true;
		}
		if (name == Type1494_a.field14322_C)
		{
			value = VariantUtils.CreateFrom(in field14311_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1494_a.field14319_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1494_a.field14320_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1494_a.field14321_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1494_a.field14322_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1494_a.field14318_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1494_a.field14319_a, Variant.From(in field14308_A));
		P_0.AddProperty(Type1494_a.field14320_B, Variant.From(in field14309_A));
		P_0.AddProperty(Type1494_a.field14321_b, Variant.From(in field14310_A));
		P_0.AddProperty(Type1494_a.field14322_C, Variant.From(in field14311_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1494_a.field14319_a, out var value))
		{
			field14308_A = value.As<LineEdit>();
		}
		if (P_0.TryGetProperty(Type1494_a.field14320_B, out var value2))
		{
			field14309_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1494_a.field14321_b, out var value3))
		{
			field14310_A = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1494_a.field14322_C, out var value4))
		{
			field14311_A = value4.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14463_a(string P_0)
	{
		Method14452_a();
	}

	[CompilerGenerated]
	private void Method14464_A(Type898_F.Type900_a P_0)
	{
		if (GodotObject.IsInstanceValid(this) && !field14311_A)
		{
			field14310_A.Disabled = false;
			if (P_0.field8156_b)
			{
				Method14451_A(Type1478_q.Method14379_A(P_0.field8153_A, ""), true);
				return;
			}
			field14311_A = true;
			field14307_A?.Invoke(P_0);
			Method14116_C();
		}
	}
}
