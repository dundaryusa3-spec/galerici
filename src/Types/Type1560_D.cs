using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1560_D : Type1422_Q
{
	public class Type1561_A : Type1423_A
	{
		public static readonly StringName field14605_A = "Build";

		public static readonly StringName field14606_a = "_UnhandledKeyInput";
	}

	public class Type1562_a : Type1424_a
	{
	}

	public class Type1563_B : Type1425_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1564_b
	{
		public GridContainer field14607_A;
	}

	public Type1560_D()
	{
		field13976_A = 820f;
		field13975_B = true;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("KREDIT"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(22);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type1567_x
		{
			field14614_A = 112f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A("SOSY'S WORKBENCH", 58, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("BENGKEL ELEKTRONIK SIMULATOR"), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 5));
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		Type1564_b type1564_b = default(Type1564_b);
		type1564_b.field14607_A = new GridContainer
		{
			Columns = 2
		};
		type1564_b.field14607_A.AddThemeConstantOverride("h_separation", 28);
		type1564_b.field14607_A.AddThemeConstantOverride("v_separation", 16);
		Method14822_A(Type870_c.Method6855_b("DIBUAT OLEH"), "Kolabtech Digital Solusi", null, "res://assets/app/kolabtech_logo.webp", false, ref type1564_b);
		Method14822_A(Type870_c.Method6855_b("MEDIA SOSIAL"), "@ini_adil", Type870_c.Method6855_b("Instagram dan Threads"), null, false, ref type1564_b);
		Method14822_A(Type870_c.Method6855_b("KONTAK & MASUKAN"), "info@sekolab.id", Type870_c.Method6855_b("kritik, saran, dan laporan bug"), null, false, ref type1564_b);
		if (Type1072_X.Tier > SupportTier.None)
		{
			Method14822_A(Type870_c.Method6855_b("PENDUKUNG"), Type870_c.Method6855_b(Type1072_X.Method10102_A(Type1072_X.Tier)), Type870_c.Method6855_b("terima kasih sudah mendukung game ini"), null, Type1072_X.Gold, ref type1564_b);
		}
		if (Type976_p.PhoneBuild)
		{
			Method14822_A(Type870_c.Method6855_b("KEBIJAKAN PRIVASI"), Type870_c.Method6855_b("Tanpa server pengembang"), Type767_S.Configured ? Type870_c.Method6855_b("iklan video hanya atas pilihanmu; simpanan cloud dan peringkat lewat Google Play Games") : Type870_c.Method6855_b("tanpa iklan pihak ketiga; simpanan cloud dan peringkat lewat Google Play Games"), null, false, ref type1564_b);
		}
		P_0.AddChild(Type1419_p.Method14079_A(type1564_b.field14607_A, 8, 6, 8, 6), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer2.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Heart,
			field14190_A = Type1419_p.field13947_G,
			field14191_A = 24f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Terima kasih sudah mampir ke bengkel kami!"), 26, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.Center;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer3, 0, 4, 0, 0), forceReadableName: false, InternalMode.Disabled);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		bool flag = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (ulong)(keycode - 4194309) <= 1uL) ? true : false);
		if (flag && Method14114_b())
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1561_A.field14605_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1561_A.field14606_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1561_A.field14605_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1561_A.field14606_a && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1561_A.field14605_A)
		{
			return true;
		}
		if (method == Type1561_A.field14606_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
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

	[CompilerGenerated]
	private static void Method14822_A(string P_0, string P_1, string P_2, string P_3, bool P_4, ref Type1564_b P_5)
	{
		Label label = Type1419_p.Method14071_A(P_0, 20, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		label.CustomMinimumSize = new Vector2(280f, 0f);
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		P_5.field14607_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		Label label2 = Type1419_p.Method14071_A(P_1, 32, P_4 ? Type1419_p.field13944_e : Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		if (P_4)
		{
			label2.Name = "GoldName";
		}
		if (P_3 == null)
		{
			vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Control control = new Control
			{
				CustomMinimumSize = new Vector2(28f, 0f),
				MouseFilter = MouseFilterEnum.Ignore
			};
			TextureRect textureRect = Type1419_p.Method14076_A(P_3, 42f);
			textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
			control.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
			textureRect.SetAnchorsPreset(LayoutPreset.Center);
			float offsetLeft = (textureRect.OffsetTop = -21f);
			textureRect.OffsetLeft = offsetLeft;
			offsetLeft = (textureRect.OffsetBottom = 21f);
			textureRect.OffsetRight = offsetLeft;
			vBoxContainer.AddChild(Type1419_p.Method14077_A(8, control, label2), forceReadableName: false, InternalMode.Disabled);
		}
		if (!string.IsNullOrEmpty(P_2))
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(P_2, 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		P_5.field14607_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}
}
