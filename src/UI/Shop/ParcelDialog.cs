using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/ParcelDialog.cs")]
public class ParcelDialog : Type2110_U
{
	public class Type1918_A : Type2111_A
	{
		public static readonly StringName field16448_A = "Build";

		public static readonly StringName field16449_a = "Accept";

		public static readonly StringName field16450_B = "_UnhandledKeyInput";

		public static readonly StringName field16451_b = "OnClosed";
	}

	public class Type1919_a : Type2112_a
	{
		public static readonly StringName field16452_A = "AcceptButton";

		public static readonly StringName field16453_a = "_done";
	}

	public class Type1920_B : Type2113_B
	{
	}

	private readonly Type1279_k field16444_A;

	private Type1319_X field16445_A;

	private bool field16446_A;

	[CompilerGenerated]
	private Type1446_h field16447_A;

	public Type1446_h AcceptButton
	{
		[CompilerGenerated]
		get
		{
			return field16447_A;
		}
		[CompilerGenerated]
		private set
		{
			field16447_A = value;
		}
	}

	public ParcelDialog(Type1279_k P_0)
	{
		field16444_A = P_0;
		field13976_A = 900f;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		field16445_A = sim?.Method12086_I(field16444_A);
		if (field16445_A == null)
		{
			field16446_A = true;
			P_0.AddChild(Method14115_A(Type870_c.Method6855_b("KONTER")), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kurir sudah tidak ada di konter."), 28, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		P_0.AddThemeConstantOverride("separation", 10);
		Type863_A type863_A = sim.State.Method6806_a(field16445_A.TicketNo);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		if (Type2049_R.Method17842_A(Type1082_a.Method10182_A("pc_parcel")))
		{
			hBoxContainer.AddChild(Type1419_p.Method14076_A(Type1082_a.Method10182_A("pc_parcel"), 84f), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Box,
				field17310_A = 76f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("PAKET DATANG"), 42, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		string text;
		if (type863_A?.Pc != null && type863_A.IsActive)
		{
			text = (type863_A.Pc.Own ? Type870_c.Method6859_A("Untuk rakitan toko {0}", Type1077_y.Method10145_A(type863_A.No)) : Type870_c.Method6859_A("Untuk pesanan {0} {1}", type863_A.Customer.Name, Type1077_y.Method10145_A(type863_A.No)));
			if (field16445_A.Late)
			{
				text += Type870_c.Method6855_b(" · sempat tertahan");
			}
		}
		else
		{
			text = Type870_c.Method6855_b("Pesanannya sudah batal: isinya masuk gudang");
		}
		vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17855_A(field16445_A.Express ? Type870_c.Method6861_a("kirim", "Kilat") : Type870_c.Method6855_b("Reguler"), field16445_A.Express ? Type1419_p.field13950_h : Type1419_p.field13952_i, Type1419_p.field13955_K), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(10f), forceReadableName: false, InternalMode.Disabled);
		foreach (string part in field16445_A.Parts)
		{
			Type1151_q type1151_q = Type1152_R.Method11066_A(part);
			if (type1151_q != null)
			{
				HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
				if (Type2049_R.Method17842_A(Type1152_R.Method11071_A(type1151_q)))
				{
					hBoxContainer2.AddChild(Type1419_p.Method14076_A(Type1152_R.Method11071_A(type1151_q), 44f), forceReadableName: false, InternalMode.Disabled);
				}
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
				vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(type1151_q.Full, 23, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				Label label = Type1419_p.Method14071_A(Type1152_R.Method11075_a(type1151_q), 17, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
				label.ClipText = true;
				vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
				hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (type863_A?.Pc != null && type863_A.IsActive)
		{
			(int Have, int Total) tuple = sim.Method12057_f(type863_A);
			int item = tuple.Have;
			int item2 = tuple.Total;
			int num = item + field16445_A.Parts.Count;
			P_0.AddChild(Type1419_p.Method14071_A((num >= item2) ? Type870_c.Method6855_b("Dengan paket ini semua komponennya lengkap: bisa dirakit di meja kerja.") : Type870_c.Method6859_A("Dengan paket ini {0} dari {1} komponen sudah di toko.", num, item2), 21, (num >= item2) ? Type1419_p.field13946_f : Type1419_p.field13940_c, num >= item2, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(16);
		hBoxContainer3.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Dulu"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h.Name = "Later";
		type1446_h.TooltipText = Type870_c.Method6855_b("Kurir tetap menunggu di konter. Kalau terlalu lama, paket diantar ulang besok.");
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		AcceptButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Terima Paket"), BtnStyle.Yellow, 28, Method16952_a);
		AcceptButton.Name = "Accept";
		AcceptButton.field14069_A = "";
		AcceptButton.CustomMinimumSize = new Vector2(260f, 0f);
		hBoxContainer3.AddChild(AcceptButton, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16952_a()
	{
		if (!field16446_A)
		{
			field16446_A = true;
			Type841_x.Sim?.Method12087_i(field16444_A);
			Method14116_C();
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		bool flag = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (ulong)(keycode - 4194309) <= 1uL) ? true : false);
		if (flag && base.AcceptsKeys && !field16446_A)
		{
			GetViewport().SetInputAsHandled();
			Method16952_a();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	protected override void Virtual_A()
	{
		if (!field16446_A)
		{
			Type841_x.Sim?.Method12226_p(field16444_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1918_A.field16448_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1918_A.field16449_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1918_A.field16450_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1918_A.field16451_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1918_A.field16448_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1918_A.field16449_a && P_1.Count == 0)
		{
			Method16952_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1918_A.field16450_B && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1918_A.field16451_b && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1918_A.field16448_A)
		{
			return true;
		}
		if (method == Type1918_A.field16449_a)
		{
			return true;
		}
		if (method == Type1918_A.field16450_B)
		{
			return true;
		}
		if (method == Type1918_A.field16451_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1919_a.field16452_A)
		{
			AcceptButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1919_a.field16453_a)
		{
			field16446_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1919_a.field16452_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(AcceptButton);
			return true;
		}
		if (name == Type1919_a.field16453_a)
		{
			value = VariantUtils.CreateFrom(in field16446_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1919_a.field16453_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1919_a.field16452_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1919_a.field16452_A, Variant.From<Type1446_h>(AcceptButton));
		P_0.AddProperty(Type1919_a.field16453_a, Variant.From(in field16446_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1919_a.field16452_A, out var value))
		{
			AcceptButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1919_a.field16453_a, out var value2))
		{
			field16446_A = value2.As<bool>();
		}
	}
}
