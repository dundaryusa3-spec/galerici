using System;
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

public class Type1496_S : Type1422_Q
{
	public class Type1497_A : Type1423_A
	{
		public static readonly StringName field14324_A = "Build";

		public static readonly StringName field14325_a = "_ExitTree";

		public static readonly StringName field14326_B = "Fill";
	}

	public class Type1498_a : Type1424_a
	{
		public static readonly StringName field14327_A = "_content";
	}

	public class Type1499_B : Type1425_B
	{
	}


	private VBoxContainer field14323_A;

	public Type1496_S()
	{
		field13976_A = 900f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("SIMPANAN CLOUD"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		field14323_A = Type1419_p.Method14078_a(12);
		P_0.AddChild(field14323_A, forceReadableName: false, InternalMode.Disabled);
		Method14473_a();
		Type792_W.A(Method14473_a);
		Type924_h.A(Method14473_a);
	}

	public override void _ExitTree()
	{
		Type792_W.a(Method14473_a);
		Type924_h.a(Method14473_a);
		base._ExitTree();
	}

	private void Method14473_a()
	{
		if (field14323_A == null || !GodotObject.IsInstanceValid(field14323_A))
		{
			return;
		}
		foreach (Node child in field14323_A.GetChildren())
		{
			field14323_A.RemoveChild(child);
			child.QueueFree();
		}
		bool onServer = Type792_W.OnServer;
		field14323_A.AddChild(Type1419_p.Method14073_A(onServer ? Type870_c.Method6855_b("Masuk sekali, lalu ketiga slot tokomu tersimpan sendiri di cloud dan bisa dilanjutkan di perangkat lain dengan akun yang sama. Tanpa internet permainan tetap jalan; simpanan dikirim saat tersambung lagi.") : Type870_c.Method6855_b("Toko di tiap slot dicadangkan ke akun Google Play Games-mu, supaya bisa dilanjutkan di HP lain dengan akun yang sama. Tanpa internet permainan tetap jalan; simpanan dikirim saat tersambung lagi."), 24, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		Type792_W.Phase state = Type792_W.State;
		string text = (string.IsNullOrWhiteSpace(Type792_W.PlayerName) ? null : Type792_W.PlayerName);
		Label label = Type1419_p.Method14073_A(state switch
		{
			Type792_W.Phase.Checking => Type870_c.Method6855_b("Sedang memeriksa simpanan di cloud..."), 
			Type792_W.Phase.Ready => (onServer ? Type870_c.Method6855_b("Tersambung ke server.") : ((text != null) ? Type870_c.Method6859_A("Tersambung sebagai {0}.", text) : Type870_c.Method6855_b("Tersambung ke Google Play Games."))) + ((Type792_W.field7344_A.Count > 0) ? Type870_c.Method6855_b(" Ada slot yang perlu kamu pilih.") : ""), 
			Type792_W.Phase.Failed => Type870_c.Method6855_b("Gagal tersambung ke cloud. Periksa internet, lalu coba lagi."), 
			_ => (onServer && Type898_F.Stopped && !Type898_F.field8128_A) ? Type870_c.Method6855_b("Belum masuk. Simpanan hanya ada di perangkat ini.") : (onServer ? Type870_c.Method6855_b("Belum tersambung ke server. Simpanan hanya ada di perangkat ini.") : Type870_c.Method6855_b("Belum masuk ke Google Play Games. Simpanan hanya ada di perangkat ini.")), 
		}, 26, (state == Type792_W.Phase.Failed) ? Type1419_p.field13948_g : Type1419_p.field13939_C, true);
		label.Name = "Status";
		field14323_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (!onServer && (Type792_W.SignedIn || state == Type792_W.Phase.Failed))
		{
			field14323_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
			for (int i = 1; i <= Type1041_u.Slots; i++)
			{
				HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
				hBoxContainer.Name = "Slot" + i;
				hBoxContainer.AddChild(Type1419_p.Method14071_A("Slot " + i, 23, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type792_W.Method6076_c(i), 23, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				field14323_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (onServer)
		{
			string id = Type898_F.Id;
			string text2 = ((Type898_F.Stopped && !Type898_F.field8128_A) ? "" : (Type898_F.Stopped ? Type870_c.Method6855_b("Akun di server sudah dihapus. Buka Akun untuk menyambungkan lagi.") : (Type898_F.Linked ? Type870_c.Method6855_b("Akun ini tertaut, jadi toko bisa dilanjutkan di perangkat lain.") : Type870_c.Method6855_b("Akun tamu: simpanan ini hanya bisa dibuka dari perangkat ini. Buka Akun untuk menautkannya."))));
			string text3 = ((string.IsNullOrEmpty(id) ? "" : (Type870_c.Method6859_A("ID akun: {0}", id) + "\n")) + text2).Trim();
			if (text3.Length > 0)
			{
				Label label2 = Type1419_p.Method14073_A(text3, 20, Type1419_p.field13941_D);
				label2.Name = "AccountHint";
				field14323_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
		}
		else if (Type792_W.SignedIn)
		{
			Label label3 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Tokomu tidak muncul? Pastikan akunnya sama dengan di HP lama. Akun untuk game diganti di Setelan HP > Google > Play Games, bukan dari dalam game."), 20, Type1419_p.field13941_D);
			label3.Name = "AccountHint";
			field14323_A.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		}
		field14323_A.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		int num;
		if (onServer && Type898_F.Stopped)
		{
			num = ((!Type898_F.field8128_A) ? 1 : 0);
			if (num != 0)
			{
				goto IL_04df;
			}
		}
		else
		{
			num = 0;
		}
		if (onServer || (Type924_h.Method7175_a("akun") && Type921_H.Provider != null))
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Akun"), BtnStyle.Cream, 28, delegate
			{
				new Type1478_q().Method14110_B();
			});
			type1446_h2.Name = "Account";
			type1446_h2.CustomMinimumSize = new Vector2(170f, 0f);
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		}
		goto IL_04df;
		IL_04df:
		Type792_W.Type795_B field14333_A = ((Type792_W.field7344_A.Count > 0) ? Type792_W.field7344_A[0] : null);
		Type1446_h type1446_h3;
		if (num != 0)
		{
			type1446_h3 = ((Type921_H.Provider != null) ? Type1613_A.Method15099_A(Type921_H.Provider, 28, Type1509_T.Method14523_b) : null);
		}
		else if (state != Type792_W.Phase.Checking)
		{
			type1446_h3 = ((field14333_A != null) ? Type1419_p.Method14075_A(Type870_c.Method6855_b("Pilih Simpanan"), BtnStyle.Yellow, 28, delegate
			{
				new Type1503_s(field14333_A).Method14110_B();
			}) : (state switch
			{
				Type792_W.Phase.Ready => onServer ? null : Type1419_p.Method14075_A(Type870_c.Method6855_b("Periksa Sekarang"), BtnStyle.Yellow, 28, Type792_W.Method6068_G), 
				Type792_W.Phase.Failed => Type1419_p.Method14075_A(Type870_c.Method6855_b("Coba Lagi"), BtnStyle.Yellow, 28, Type792_W.Method6068_G), 
				_ => Type1419_p.Method14075_A(onServer ? Type870_c.Method6855_b("Coba Lagi") : Type870_c.Method6855_b("Masuk dengan Google Play Games"), BtnStyle.Yellow, 28, Type792_W.Method6038_C), 
			}));
		}
		else
		{
			type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Memeriksa..."));
			type1446_h3.Disabled = true;
		}
		if (type1446_h3 != null)
		{
			type1446_h3.Name = "Main";
			if (type1446_h3.CustomMinimumSize.X < 280f)
			{
				type1446_h3.CustomMinimumSize = new Vector2(280f, 0f);
			}
			hBoxContainer2.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		}
		field14323_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1497_A.field14324_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1497_A.field14325_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1497_A.field14326_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1497_A.field14324_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1497_A.field14325_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1497_A.field14326_B && P_1.Count == 0)
		{
			Method14473_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1497_A.field14324_A)
		{
			return true;
		}
		if (method == Type1497_A.field14325_a)
		{
			return true;
		}
		if (method == Type1497_A.field14326_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1498_a.field14327_A)
		{
			field14323_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1498_a.field14327_A)
		{
			value = VariantUtils.CreateFrom(in field14323_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1498_a.field14327_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1498_a.field14327_A, Variant.From(in field14323_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1498_a.field14327_A, out var value))
		{
			field14323_A = value.As<VBoxContainer>();
		}
	}
}
