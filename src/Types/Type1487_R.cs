using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_L;
using Recovered_c;
using ServisJaya;
using ServisJaya.Shared.Wire;

namespace Recovered_k;

public class Type1487_R : Type1422_Q
{
	public class Type1488_A : Type1423_A
	{
		public static readonly StringName field14288_A = "Build";

		public static readonly StringName field14289_a = "When";

		public static readonly StringName field14290_B = "PlatformName";

		public static readonly StringName field14291_b = "Fill";

		public static readonly StringName field14292_C = "Ask";

		public static readonly StringName field14293_c = "EvictOthers";
	}

	public class Type1489_a : Type1424_a
	{
		public static readonly StringName field14294_A = "Count";

		public static readonly StringName field14295_a = "Loaded";

		public static readonly StringName field14296_B = "Busy";

		public static readonly StringName field14297_b = "Message";

		public static readonly StringName field14298_C = "_content";

		public static readonly StringName field14299_c = "_loaded";

		public static readonly StringName field14300_D = "_asking";

		public static readonly StringName field14301_d = "_message";

		public static readonly StringName field14302_E = "_bad";
	}

	public class Type1490_B : Type1425_B
	{
	}

	private VBoxContainer field14282_A;

	private List<DeviceInfo> field14283_A;

	private bool field14284_A;

	private bool field14285_a;

	private string field14286_A;

	private bool field14287_B;

	public int Count => field14283_A?.Count ?? 0;

	public bool Loaded => field14284_A;

	public bool Busy
	{
		get
		{
			if (!field14285_a)
			{
				return Type898_F.Working;
			}
			return true;
		}
	}

	public string Message => field14286_A ?? "";

	public Type1487_R()
	{
		field13976_A = 860f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("PERANGKAT DI AKUN INI"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		field14282_A = Type1419_p.Method14078_a(10);
		P_0.AddChild(field14282_A, forceReadableName: false, InternalMode.Disabled);
		Method14426_a();
		Type898_F.Method7029_A(delegate(List<DeviceInfo> list)
		{
			if (GodotObject.IsInstanceValid(this))
			{
				field14284_A = true;
				field14283_A = list;
				Method14426_a();
			}
		});
	}

	private static string Method14424_A(long P_0)
	{
		if (P_0 <= 0)
		{
			return "-";
		}
		try
		{
			return DateTimeOffset.FromUnixTimeSeconds(P_0).ToLocalTime().ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
		}
		catch
		{
			return "-";
		}
	}

	private static string Method14425_A(string P_0)
	{
		return P_0 switch
		{
			"android" => "Android", 
			"ios" => "iPhone / iPad", 
			"desktop" => Type870_c.Method6855_b("Komputer"), 
			_ => string.IsNullOrEmpty(P_0) ? "?" : P_0, 
		};
	}

	private void Method14426_a()
	{
		if (field14282_A == null || !GodotObject.IsInstanceValid(field14282_A))
		{
			return;
		}
		foreach (Node child in field14282_A.GetChildren())
		{
			field14282_A.RemoveChild(child);
			child.QueueFree();
		}
		if (!field14284_A)
		{
			field14282_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Sedang bertanya ke server..."), 24, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (field14283_A == null)
		{
			field14282_A.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Tidak ada jawaban dari server. Periksa internet, lalu coba lagi."), 24, Type1419_p.field13948_g, true), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			int num = 0;
			foreach (DeviceInfo item in field14283_A)
			{
				HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
				int num2 = ++num;
				hBoxContainer.Name = "Device" + num2;
				string text = Method14425_A(item.Platform) + (string.IsNullOrEmpty(item.GameVersion) ? "" : (" · v" + item.GameVersion));
				hBoxContainer.AddChild(Type1419_p.Method14071_A(item.Current ? Type870_c.Method6859_A("{0} (perangkat ini)", text) : text, 24, Type1419_p.field13939_C, item.Current, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("terakhir terlihat {0}", Method14424_A(item.LastSeenAt)), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				field14282_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (Busy || !string.IsNullOrEmpty(field14286_A))
		{
			Label label = Type1419_p.Method14073_A(Busy ? Type870_c.Method6855_b("Sebentar...") : field14286_A, 23, (!Busy && field14287_B) ? Type1419_p.field13948_g : Type1419_p.field13946_f, true);
			label.Name = "Message";
			field14282_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		field14282_A.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		if (field14283_A != null && field14283_A.Count > 1 && Type921_H.Provider != null)
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Keluarkan Perangkat Lain"), BtnStyle.Red, 28, Method14427_B);
			type1446_h2.Name = "Evict";
			type1446_h2.Disabled = Busy;
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		}
		field14282_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method14427_B()
	{
		new Type1534_a(Type870_c.Method6855_b("KELUARKAN PERANGKAT LAIN?"), Type870_c.Method6859_A("Semua perangkat lain keluar dari akun ini. Simpanan di akun ini tidak berubah. Kamu diminta masuk dengan {0} sekali lagi untuk memastikan ini kamu.", Type921_H.Provider?.Label ?? ""), Type870_c.Method6855_b("Ya, Keluarkan"), Method14428_b, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Warning).Method14110_B();
	}

	public void Method14428_b()
	{
		Type920_g field14304_A = Type921_H.Provider;
		if (field14304_A == null || Busy)
		{
			return;
		}
		field14285_a = true;
		field14286_A = null;
		Method14426_a();
		string field14305_A = Type921_H.Method7152_A(field14304_A.Provider);
		field14304_A.Virtual_A(delegate(IdentityRequest P_0, string P_1)
		{
			field14285_a = false;
			if (GodotObject.IsInstanceValid(this))
			{
				if (P_0 == null)
				{
					field14286_A = Type870_c.Method6859_A("Tidak jadi masuk dengan {0}.", field14304_A.Label);
					field14287_B = true;
					Method14426_a();
				}
				else
				{
					Type898_F.Method7030_A(P_0, delegate(Type898_F.Type900_a type900_a, List<DeviceInfo> list)
					{
						if (GodotObject.IsInstanceValid(this))
						{
							if (type900_a.field8152_A)
							{
								field14283_A = list;
								field14286_A = Type870_c.Method6855_b("Perangkat lain sudah dikeluarkan.");
								field14287_B = false;
							}
							else
							{
								field14286_A = Type1478_q.Method14379_A(type900_a.field8153_A, field14305_A);
								field14287_B = true;
							}
							Method14426_a();
						}
					});
					Method14426_a();
				}
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1488_A.field14288_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1488_A.field14289_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "unix", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1488_A.field14290_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1488_A.field14291_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1488_A.field14292_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1488_A.field14293_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1488_A.field14288_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1488_A.field14289_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14424_A(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1488_A.field14290_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14425_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1488_A.field14291_b && P_1.Count == 0)
		{
			Method14426_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1488_A.field14292_C && P_1.Count == 0)
		{
			Method14427_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1488_A.field14293_c && P_1.Count == 0)
		{
			Method14428_b();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14431_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1488_A.field14289_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14424_A(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1488_A.field14290_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14425_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1488_A.field14288_A)
		{
			return true;
		}
		if (method == Type1488_A.field14289_a)
		{
			return true;
		}
		if (method == Type1488_A.field14290_B)
		{
			return true;
		}
		if (method == Type1488_A.field14291_b)
		{
			return true;
		}
		if (method == Type1488_A.field14292_C)
		{
			return true;
		}
		if (method == Type1488_A.field14293_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1489_a.field14298_C)
		{
			field14282_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1489_a.field14299_c)
		{
			field14284_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1489_a.field14300_D)
		{
			field14285_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1489_a.field14301_d)
		{
			field14286_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1489_a.field14302_E)
		{
			field14287_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1489_a.field14294_A)
		{
			value = VariantUtils.CreateFrom<int>(Count);
			return true;
		}
		bool from;
		if (name == Type1489_a.field14295_a)
		{
			from = Loaded;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1489_a.field14296_B)
		{
			from = Busy;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1489_a.field14297_b)
		{
			value = VariantUtils.CreateFrom<string>(Message);
			return true;
		}
		if (name == Type1489_a.field14298_C)
		{
			value = VariantUtils.CreateFrom(in field14282_A);
			return true;
		}
		if (name == Type1489_a.field14299_c)
		{
			value = VariantUtils.CreateFrom(in field14284_A);
			return true;
		}
		if (name == Type1489_a.field14300_D)
		{
			value = VariantUtils.CreateFrom(in field14285_a);
			return true;
		}
		if (name == Type1489_a.field14301_d)
		{
			value = VariantUtils.CreateFrom(in field14286_A);
			return true;
		}
		if (name == Type1489_a.field14302_E)
		{
			value = VariantUtils.CreateFrom(in field14287_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1489_a.field14298_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1489_a.field14299_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1489_a.field14300_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1489_a.field14301_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1489_a.field14302_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1489_a.field14294_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1489_a.field14295_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1489_a.field14296_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1489_a.field14297_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1489_a.field14298_C, Variant.From(in field14282_A));
		P_0.AddProperty(Type1489_a.field14299_c, Variant.From(in field14284_A));
		P_0.AddProperty(Type1489_a.field14300_D, Variant.From(in field14285_a));
		P_0.AddProperty(Type1489_a.field14301_d, Variant.From(in field14286_A));
		P_0.AddProperty(Type1489_a.field14302_E, Variant.From(in field14287_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1489_a.field14298_C, out var value))
		{
			field14282_A = value.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1489_a.field14299_c, out var value2))
		{
			field14284_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1489_a.field14300_D, out var value3))
		{
			field14285_a = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1489_a.field14301_d, out var value4))
		{
			field14286_A = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type1489_a.field14302_E, out var value5))
		{
			field14287_B = value5.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14438_A(List<DeviceInfo> P_0)
	{
		if (GodotObject.IsInstanceValid(this))
		{
			field14284_A = true;
			field14283_A = P_0;
			Method14426_a();
		}
	}
}
