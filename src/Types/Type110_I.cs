using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;

namespace Recovered_A;

public class Type110_I : GridContainer
{
	public class Type111_A : MethodName
	{
		public static readonly StringName field1273_A = "ButtonOf";

		public static readonly StringName field1274_a = "ButtonAt";

		public static readonly StringName field1275_B = "HotkeyOf";

		public static readonly StringName field1276_b = "PressHotkey";

		public static readonly StringName field1277_C = "SetSelected";

		public static readonly StringName field1278_c = "SetRequired";

		public static readonly StringName field1279_D = "ApplyHighlight";
	}

	public class Type112_a : PropertyName
	{
		public static readonly StringName field1280_A = "Selected";

		public static readonly StringName field1281_a = "Required";
	}

	public class Type113_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action<string> field1268_A;

	[CompilerGenerated]
	private string field1269_A;

	[CompilerGenerated]
	private string field1270_a;

	public const float field1271_A = 112f;

	private readonly List<(string id, Type1450_T btn)> field1272_A = new List<(string, Type1450_T)>();

	public string Selected
	{
		[CompilerGenerated]
		get
		{
			return field1269_A;
		}
		[CompilerGenerated]
		private set
		{
			field1269_A = value;
		}
	}

	public string Required
	{
		[CompilerGenerated]
		get
		{
			return field1270_a;
		}
		[CompilerGenerated]
		private set
		{
			field1270_a = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string> P_0)
	{
		Action<string> action = field1268_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1268_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string> P_0)
	{
		Action<string> action = field1268_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1268_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type110_I()
	{
		base.Columns = 3;
		AddThemeConstantOverride("h_separation", 34);
		AddThemeConstantOverride("v_separation", 6);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public void Method1000_A(IReadOnlyList<string> P_0)
	{
		this.Method10165_a();
		field1272_A.Clear();
		if (P_0 == null)
		{
			return;
		}
		for (int i = 0; i < P_0.Count; i++)
		{
			Type1093_E type1093_E = Type1082_a.Method10207_C(P_0[i]);
			if (type1093_E != null && (!type1093_E.Buy || Type841_x.Sim == null || Type841_x.Sim.Method12177_ad(type1093_E.Id)))
			{
				string field1282_A = type1093_E.Id;
				string text = Type870_c.Method6861_a("roda", type1093_E.Name);
				string text2 = (Type976_p.IsMobile ? text : $"{field1272_A.Count + 1}. {text}");
				int num = 22;
				while (num > 17 && Type1419_p.FontBold.GetStringSize(text2, HorizontalAlignment.Left, -1f, num, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X > 156f)
				{
					num--;
				}
				Type1450_T type1450_T = new Type1450_T
				{
					field14080_A = 112f,
					field14081_A = Type108_h.Method982_A(type1093_E.Icon, true),
					field14083_A = text2,
					field14084_A = num,
					TextureFilter = TextureFilterEnum.LinearWithMipmaps,
					field14091_b = true,
					field14082_A = Type1472_V.Kind.Wrench,
					TooltipText = ((Type841_x.Sim != null) ? Type870_c.Method6855_b(type1093_E.Levels[Mathf.Clamp(Type841_x.Sim.Method12176_aD(field1282_A), 1, type1093_E.Levels.Length) - 1].Name) : text)
				};
				type1450_T.A(delegate
				{
					field1268_A?.Invoke(field1282_A);
				});
				AddChild(type1450_T, forceReadableName: false, InternalMode.Disabled);
				field1272_A.Add((field1282_A, type1450_T));
			}
		}
	}

	public Type1450_T Method1001_A(string P_0)
	{
		return field1272_A.FirstOrDefault(((string id, Type1450_T btn) b) => b.id == P_0).btn;
	}

	public Type1450_T Method1002_A(int P_0)
	{
		if (P_0 < 1 || P_0 > field1272_A.Count)
		{
			return null;
		}
		return field1272_A[P_0 - 1].btn;
	}

	public int Method1003_a(string P_0)
	{
		for (int i = 0; i < field1272_A.Count; i++)
		{
			if (field1272_A[i].id == P_0)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public bool Method1004_a(int P_0)
	{
		if (P_0 < 1 || P_0 > field1272_A.Count)
		{
			return false;
		}
		field1272_A[P_0 - 1].btn.Method14243_A();
		return true;
	}

	public void Method1005_B(string P_0)
	{
		Selected = P_0;
		foreach (var item3 in field1272_A)
		{
			string item = item3.id;
			Type1450_T item2 = item3.btn;
			bool flag = item == P_0;
			if (item2.field14087_A != flag)
			{
				item2.field14087_A = flag;
				item2.Method14244_a();
				if (flag)
				{
					Type1419_p.Method14089_A(item2, 1.1f, 0.2f);
				}
			}
		}
		Method1007_A();
	}

	public void Method1006_b(string P_0)
	{
		Required = P_0;
		Method1007_A();
	}

	private void Method1007_A()
	{
		foreach (var item3 in field1272_A)
		{
			string item = item3.id;
			Type1450_T item2 = item3.btn;
			bool flag = Required != null && item == Required && Selected != Required;
			if (item2.field14089_B != flag)
			{
				item2.field14089_B = flag;
				item2.Method14244_a();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type111_A.field1273_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1274_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "number", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1275_B, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1276_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "number", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1277_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1278_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type111_A.field1279_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type111_A.field1273_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1450_T>(Method1001_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type111_A.field1274_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1450_T>(Method1002_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type111_A.field1275_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method1003_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type111_A.field1276_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1004_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type111_A.field1277_C && P_1.Count == 1)
		{
			Method1005_B(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type111_A.field1278_c && P_1.Count == 1)
		{
			Method1006_b(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type111_A.field1279_D && P_1.Count == 0)
		{
			Method1007_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type111_A.field1273_A)
		{
			return true;
		}
		if (method == Type111_A.field1274_a)
		{
			return true;
		}
		if (method == Type111_A.field1275_B)
		{
			return true;
		}
		if (method == Type111_A.field1276_b)
		{
			return true;
		}
		if (method == Type111_A.field1277_C)
		{
			return true;
		}
		if (method == Type111_A.field1278_c)
		{
			return true;
		}
		if (method == Type111_A.field1279_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type112_a.field1280_A)
		{
			Selected = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type112_a.field1281_a)
		{
			Required = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type112_a.field1280_A)
		{
			from = Selected;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type112_a.field1281_a)
		{
			from = Required;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type112_a.field1280_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type112_a.field1281_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type112_a.field1280_A, Variant.From<string>(Selected));
		P_0.AddProperty(Type112_a.field1281_a, Variant.From<string>(Required));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type112_a.field1280_A, out var value))
		{
			Selected = value.As<string>();
		}
		if (P_0.TryGetProperty(Type112_a.field1281_a, out var value2))
		{
			Required = value2.As<string>();
		}
	}
}
