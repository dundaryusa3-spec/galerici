using System;
using System.Collections.Generic;
using System.ComponentModel;
using Container = Godot.Container;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_F;

public class Type218_A : Type1441_S
{
	public class Type219_A : Type1442_A
	{
		public static readonly StringName field1933_A = "Option";

		public static readonly StringName field1934_a = "_Ready";

		public static readonly StringName field1935_B = "OptionButton";

		public static readonly StringName field1936_b = "Select";

		public static readonly StringName field1937_C = "Confirm";

		public static readonly StringName field1938_c = "Disable";

		public static readonly StringName field1939_D = "Mark";
	}

	public class Type220_a : Type1443_a
	{
		public static readonly StringName field1940_A = "Selected";

		public static readonly StringName field1941_a = "Count";

		public static readonly StringName field1942_B = "ActionButton";

		public static readonly StringName field1943_b = "ActionText";

		public static readonly StringName field1944_C = "_title";

		public static readonly StringName field1945_c = "_sub";

		public static readonly StringName field1946_D = "_hint";

		public static readonly StringName field1947_d = "_options";
	}

	public class Type221_B : Type1444_B
	{
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Type222_b
	{
		public static readonly Type222_b field1948_A = new Type222_b();

		internal void Method1701_A(Action P_0)
		{
			P_0();
		}
	}

	[CompilerGenerated]
	private Action<int> field1922_A;

	[CompilerGenerated]
	private int field1923_A = -1;

	public string field1924_A;

	[CompilerGenerated]
	private Action field1925_A;

	[CompilerGenerated]
	private Type1446_h field1926_A;

	private readonly List<Type1446_h> field1927_A = new List<Type1446_h>();

	private readonly List<bool> field1928_A = new List<bool>();

	private readonly string field1929_a;

	private readonly string field1930_B;

	private readonly string field1931_b;

	private readonly string[] field1932_A;

	public int Selected
	{
		[CompilerGenerated]
		get
		{
			return field1923_A;
		}
		[CompilerGenerated]
		private set
		{
			field1923_A = value;
		}
	}

	public int Count => field1927_A.Count;

	public Type1446_h ActionButton
	{
		[CompilerGenerated]
		get
		{
			return field1926_A;
		}
		[CompilerGenerated]
		private set
		{
			field1926_A = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<int> P_0)
	{
		Action<int> action = field1922_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1922_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<int> P_0)
	{
		Action<int> action = field1922_A;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1922_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field1925_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1925_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field1925_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1925_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type1446_h Method1677_A(int P_0)
	{
		if (P_0 < 0 || P_0 >= field1927_A.Count)
		{
			return null;
		}
		return field1927_A[P_0];
	}

	public Type218_A()
		: this("", "", Array.Empty<string>(), "")
	{
	}

	public Type218_A(string P_0, string P_1, string[] P_2, string P_3 = null)
	{
		field1929_a = P_0 ?? "";
		field1930_B = P_1 ?? "";
		field1932_A = P_2 ?? Array.Empty<string>();
		field1931_b = P_3 ?? "";
		field14050_A = false;
		field14051_a = false;
		field14054_A = 22;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(field1929_a, 33, Type1419_p.field13939_C, true);
		label.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (field1930_B.Length > 0)
		{
			Label label2 = Type1419_p.Method14073_A(field1930_B, 26, Type1419_p.field13939_C);
			label2.HorizontalAlignment = HorizontalAlignment.Center;
			vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		float field1950_A = (452f - (float)(field14054_A * 2) - 10f) * 0.5f;
		bool flag = Type976_p.IsMobile && field1932_A.Length == 4 && field1932_A.All((string P_0) => Type1419_p.FontBold.GetStringSize(P_0, HorizontalAlignment.Left, -1f, 34, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X <= field1950_A - 28f);
		Container container = vBoxContainer;
		if (flag)
		{
			GridContainer gridContainer = new GridContainer
			{
				Columns = 2,
				MouseFilter = MouseFilterEnum.Ignore
			};
			gridContainer.AddThemeConstantOverride("h_separation", 10);
			gridContainer.AddThemeConstantOverride("v_separation", 10);
			vBoxContainer.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
			container = gridContainer;
		}
		for (int num = 0; num < field1932_A.Length; num++)
		{
			int field1953_A = num;
			Type1446_h field1952_A = Type1419_p.Method14075_A(Type976_p.IsMobile ? field1932_A[num] : $"[{(ushort)(65 + num)}] {field1932_A[num]}", BtnStyle.Cream, 34);
			field1952_A.Alignment = (HorizontalAlignment)(flag ? 1 : 0);
			if (Type976_p.IsMobile)
			{
				field1952_A.CustomMinimumSize = new Vector2(flag ? field1950_A : 0f, 96f);
			}
			if (flag)
			{
				field1952_A.Ready += delegate
				{
					string[] array = new string[4] { "normal", "hover", "pressed", "disabled" };
					foreach (string text in array)
					{
						if (field1952_A.GetThemeStylebox(text) is StyleBoxFlat styleBoxFlat)
						{
							float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
							styleBoxFlat.ContentMarginLeft = contentMarginLeft;
						}
					}
				};
			}
			field1952_A.field14069_A = "ui_tab";
			field1952_A.MouseEntered += delegate
			{
				if (!field1928_A[field1953_A])
				{
					Method1682_A(field1953_A, false);
				}
			};
			field1952_A.Pressed += delegate
			{
				if (!field1928_A[field1953_A])
				{
					Method1682_A(field1953_A, false);
					Type814_X.Method6304_A(field1922_A, delegate(Action<int> P_0)
					{
						P_0(field1953_A);
					});
				}
			};
			container.AddChild(field1952_A, forceReadableName: false, InternalMode.Disabled);
			field1927_A.Add(field1952_A);
			field1928_A.Add(item: false);
		}
		if (!string.IsNullOrEmpty(field1924_A))
		{
			ActionButton = Type1613_A.Method15103_A(field1924_A, BtnStyle.Dark, 28, Type1472_V.Kind.Info, delegate
			{
				Type814_X.Method6304_A(field1925_A, Type222_b.field1948_A.Method1701_A);
			}, Type1419_p.field13943_E);
			if (Type976_p.IsMobile)
			{
				ActionButton.CustomMinimumSize = new Vector2(0f, 88f);
			}
			vBoxContainer.AddChild(ActionButton, forceReadableName: false, InternalMode.Disabled);
		}
		if (field1931_b.Length > 0 && (!Type976_p.IsMobile || ActionButton == null))
		{
			vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
			RichTextLabel node = Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(field1931_b) + "[/center]", 27);
			vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public Type1446_h Method1681_a(int P_0)
	{
		if (P_0 < 0 || P_0 >= field1927_A.Count)
		{
			return null;
		}
		return field1927_A[P_0];
	}

	public void Method1682_A(int P_0, bool P_1 = true)
	{
		if (P_0 < 0 || P_0 >= field1927_A.Count || field1928_A[P_0] || P_0 == Selected)
		{
			return;
		}
		Selected = P_0;
		for (int i = 0; i < field1927_A.Count; i++)
		{
			if (!field1928_A[i])
			{
				field1927_A[i].Style = ((i == P_0) ? BtnStyle.Yellow : BtnStyle.Cream);
			}
		}
		if (P_1)
		{
			Type841_x.Audio?.Method561_A("ui_hover", -8f);
		}
	}

	public bool Method1683_A()
	{
		if (Selected < 0 || Selected >= field1927_A.Count || field1928_A[Selected])
		{
			return false;
		}
		int field1956_A = Selected;
		Type814_X.Method6304_A(field1922_A, delegate(Action<int> P_0)
		{
			P_0(field1956_A);
		});
		return true;
	}

	public void Method1684_B(int P_0)
	{
		if (P_0 >= 0 && P_0 < field1927_A.Count)
		{
			Type1446_h type1446_h = field1927_A[P_0];
			field1928_A[P_0] = true;
			type1446_h.Disabled = true;
			type1446_h.Style = BtnStyle.Cream;
			if (type1446_h.IsInsideTree())
			{
				type1446_h.CreateTween().TweenProperty(type1446_h, "scale", Vector2.One, 0.09000000357627869);
			}
			else
			{
				type1446_h.Scale = Vector2.One;
			}
			if (Selected == P_0)
			{
				Selected = -1;
			}
		}
	}

	public void Method1685_a(int P_0, bool P_1)
	{
		if (P_0 >= 0 && P_0 < field1927_A.Count)
		{
			Type1446_h type1446_h = field1927_A[P_0];
			type1446_h.Style = (P_1 ? BtnStyle.Green : BtnStyle.Red);
			if (P_1)
			{
				Type1419_p.Method14089_A(type1446_h, 1.06f, 0.24f);
			}
			else
			{
				Type1419_p.Method14090_a(type1446_h, 9f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type219_A.field1933_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type219_A.field1934_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type219_A.field1935_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type219_A.field1936_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type219_A.field1937_C, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type219_A.field1938_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type219_A.field1939_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "correct", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type219_A.field1933_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method1677_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type219_A.field1934_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type219_A.field1935_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method1681_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type219_A.field1936_b && P_1.Count == 2)
		{
			Method1682_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type219_A.field1937_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1683_A());
			return true;
		}
		if (method == Type219_A.field1938_c && P_1.Count == 1)
		{
			Method1684_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type219_A.field1939_D && P_1.Count == 2)
		{
			Method1685_a(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type219_A.field1933_A)
		{
			return true;
		}
		if (method == Type219_A.field1934_a)
		{
			return true;
		}
		if (method == Type219_A.field1935_B)
		{
			return true;
		}
		if (method == Type219_A.field1936_b)
		{
			return true;
		}
		if (method == Type219_A.field1937_C)
		{
			return true;
		}
		if (method == Type219_A.field1938_c)
		{
			return true;
		}
		if (method == Type219_A.field1939_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type220_a.field1940_A)
		{
			Selected = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type220_a.field1942_B)
		{
			ActionButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type220_a.field1943_b)
		{
			field1924_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == Type220_a.field1940_A)
		{
			from = Selected;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type220_a.field1941_a)
		{
			from = Count;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type220_a.field1942_B)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(ActionButton);
			return true;
		}
		if (name == Type220_a.field1943_b)
		{
			value = VariantUtils.CreateFrom(in field1924_A);
			return true;
		}
		if (name == Type220_a.field1944_C)
		{
			value = VariantUtils.CreateFrom(in field1929_a);
			return true;
		}
		if (name == Type220_a.field1945_c)
		{
			value = VariantUtils.CreateFrom(in field1930_B);
			return true;
		}
		if (name == Type220_a.field1946_D)
		{
			value = VariantUtils.CreateFrom(in field1931_b);
			return true;
		}
		if (name == Type220_a.field1947_d)
		{
			value = VariantUtils.CreateFrom(in field1932_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type220_a.field1940_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type220_a.field1941_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type220_a.field1943_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type220_a.field1942_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type220_a.field1944_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type220_a.field1945_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type220_a.field1946_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedStringArray, Type220_a.field1947_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type220_a.field1940_A, Variant.From<int>(Selected));
		P_0.AddProperty(Type220_a.field1942_B, Variant.From<Type1446_h>(ActionButton));
		P_0.AddProperty(Type220_a.field1943_b, Variant.From(in field1924_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type220_a.field1940_A, out var value))
		{
			Selected = value.As<int>();
		}
		if (P_0.TryGetProperty(Type220_a.field1942_B, out var value2))
		{
			ActionButton = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type220_a.field1943_b, out var value3))
		{
			field1924_A = value3.As<string>();
		}
	}
}
