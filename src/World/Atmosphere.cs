using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_C;
using Recovered_L;
using Recovered_a;

namespace Recovered_d;

[ScriptPath("res://src/World/Atmosphere.cs")]
public class Atmosphere : Node
{
	public class Type2204_A : MethodName
	{
		public static readonly StringName field17852_A = "HushBegin";

		public static readonly StringName field17853_a = "HushRelease";

		public static readonly StringName field17854_B = "_Ready";

		public static readonly StringName field17855_b = "_Process";
	}

	public class Type2205_a : PropertyName
	{
		public static readonly StringName field17856_A = "_day";

		public static readonly StringName field17857_a = "_poll";

		public static readonly StringName field17858_B = "_strikeIn";

		public static readonly StringName field17859_b = "_thunderIn";

		public static readonly StringName field17860_C = "_thunderDb";
	}

	public class Type2206_B : SignalName
	{
	}

	[CompilerGenerated]
	private static Type2202_b field17843_A;

	private static bool field17844_A;

	private static double field17845_A = -1.0;

	private Type1218_G field17846_A;

	private int field17847_A = -1;

	private double field17848_a;

	private double field17849_B = 8.0;

	private double field17850_b = -1.0;

	private float field17851_A;

	public static Type2202_b Current
	{
		[CompilerGenerated]
		get
		{
			return field17843_A;
		}
		[CompilerGenerated]
		private set
		{
			field17843_A = value;
		}
	}

	public static double HushLeft
	{
		get
		{
			return field17845_A;
		}
		set
		{
			field17845_A = value;
		}
	}

	public static void Method18630_A()
	{
		field17844_A = true;
		field17845_A = -1.0;
		Type841_x.Audio?.Method580_A(true);
	}

	public static void Method18631_A(double P_0)
	{
		if (field17844_A)
		{
			field17844_A = false;
			field17845_A = Math.Max(0.0, P_0);
		}
	}

	public override void _Ready()
	{
		base.ProcessMode = ProcessModeEnum.Always;
	}

	public override void _Process(double P_0)
	{
		AudioManager audio = Type841_x.Audio;
		GameRoot root = Type841_x.Root;
		if (audio == null || root == null)
		{
			return;
		}
		if (field17850_b >= 0.0 && (field17850_b -= P_0) < 0.0)
		{
			audio.Method561_A("thunder_" + (1 + Type841_x.field7594_A.Next(2)), field17851_A, 1f, 0.07f, 3f);
		}
		if ((field17848_a -= P_0) > 0.0)
		{
			return;
		}
		field17848_a = 0.2;
		Type1218_G sim = Type841_x.Sim;
		bool flag = root.Current == GameRoot.Screen.Bench;
		bool flag2 = sim != null && Type841_x.State != null && (flag || root.Current == GameRoot.Screen.Shop);
		Type2202_b current = (flag2 ? Type2202_b.Method18625_A(sim) : default(Type2202_b));
		bool flag3 = sim != field17846_A || (flag2 && Type841_x.State.Day != field17847_A);
		field17846_A = sim;
		field17847_A = (flag2 ? Type841_x.State.Day : (-1));
		if (field17844_A && !flag2)
		{
			field17844_A = false;
			field17845_A = 0.0;
		}
		if (field17845_A >= 0.0 && !field17844_A)
		{
			bool flag4 = !flag2 || flag3 || !sim.DayActive;
			if (!flag4 && !Type1553_c.Showing && !root.Transitioning)
			{
				field17845_A -= 0.2;
			}
			if (flag4 || field17845_A < 0.0)
			{
				field17845_A = -1.0;
				audio.Method580_A(false, flag4 ? 1.2f : 4f);
			}
		}
		audio.Method574_A("rain", current.field17837_A ? "amb_rain" : null, flag ? (-15f) : (-7f), flag3 ? 0.8f : 2f);
		audio.Method574_A("crowd", (current.field17842_c && !current.field17837_A) ? "amb_crowd" : null, flag ? (-24f) : (-13f), 2f);
		audio.Method574_A("genset", current.field17840_b ? "genset_loop" : null, flag ? (-22f) : (-12f), 0.7f, "sfx");
		bool flag5 = flag2 && sim.LoftBuilding && sim.DayActive && Type841_x.State.Minute < 1020f;
		audio.Method574_A("build", flag5 ? "build_loop" : null, flag ? (-20f) : (-10f), 1.5f, "sfx");
		audio.Method574_A("night", (flag2 && sim.NightActive) ? "amb_street_evening" : null, flag ? (-20f) : (-11f), 2f);
		if (flag2 && !root.Transitioning)
		{
			string text = (flag ? GameRoot.BenchMusic : GameRoot.ShopMusic);
			if ((flag ? GameRoot.Method6471_A(audio.MusicName) : GameRoot.Method6476_a(audio.MusicName)) && audio.MusicName != text)
			{
				audio.Method569_B(text, 2f);
			}
		}
		Type2202_b current2 = Current;
		Current = current;
		if (flag2 && !flag3)
		{
			if (current.field17838_a != current2.field17838_a)
			{
				audio.Method561_A(current.field17838_a ? "power_down" : "power_up", flag ? (-8f) : (-2f), 1f, 0f, 1f);
			}
			if (current.field17840_b && !current2.field17840_b)
			{
				audio.Method561_A("genset_start", flag ? (-14f) : (-5f), 1f, 0f, 1f);
			}
			if (current.field17841_C && !current2.field17841_C)
			{
				audio.Method561_A("sign_crash", -3f, 1f, 0.03f, 1f);
			}
		}
		if (!current.field17837_A)
		{
			field17849_B = 5.0 + 6.0 * Type841_x.field7594_A.NextDouble();
		}
		else if (!root.Transitioning && !Type1553_c.Showing && !((field17849_B -= 0.2) > 0.0))
		{
			field17849_B = 18.0 + 30.0 * Type841_x.field7594_A.NextDouble();
			Type814_X.Method6346_G();
			double num = Type841_x.field7594_A.NextDouble();
			field17850_b = 0.35 + 1.6 * num;
			field17851_A = (flag ? (-11f) : (-3f)) - 6f * (float)num;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2204_A.field17852_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type2204_A.field17853_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2204_A.field17854_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2204_A.field17855_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2204_A.field17852_A && P_1.Count == 0)
		{
			Method18630_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2204_A.field17853_a && P_1.Count == 1)
		{
			Method18631_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2204_A.field17854_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2204_A.field17855_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18636_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2204_A.field17852_A && P_1.Count == 0)
		{
			Method18630_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2204_A.field17853_a && P_1.Count == 1)
		{
			Method18631_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2204_A.field17852_A)
		{
			return true;
		}
		if (method == Type2204_A.field17853_a)
		{
			return true;
		}
		if (method == Type2204_A.field17854_B)
		{
			return true;
		}
		if (method == Type2204_A.field17855_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2205_a.field17856_A)
		{
			field17847_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2205_a.field17857_a)
		{
			field17848_a = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2205_a.field17858_B)
		{
			field17849_B = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2205_a.field17859_b)
		{
			field17850_b = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type2205_a.field17860_C)
		{
			field17851_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2205_a.field17856_A)
		{
			value = VariantUtils.CreateFrom(in field17847_A);
			return true;
		}
		if (name == Type2205_a.field17857_a)
		{
			value = VariantUtils.CreateFrom(in field17848_a);
			return true;
		}
		if (name == Type2205_a.field17858_B)
		{
			value = VariantUtils.CreateFrom(in field17849_B);
			return true;
		}
		if (name == Type2205_a.field17859_b)
		{
			value = VariantUtils.CreateFrom(in field17850_b);
			return true;
		}
		if (name == Type2205_a.field17860_C)
		{
			value = VariantUtils.CreateFrom(in field17851_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2205_a.field17856_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2205_a.field17857_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2205_a.field17858_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2205_a.field17859_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2205_a.field17860_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2205_a.field17856_A, Variant.From(in field17847_A));
		P_0.AddProperty(Type2205_a.field17857_a, Variant.From(in field17848_a));
		P_0.AddProperty(Type2205_a.field17858_B, Variant.From(in field17849_B));
		P_0.AddProperty(Type2205_a.field17859_b, Variant.From(in field17850_b));
		P_0.AddProperty(Type2205_a.field17860_C, Variant.From(in field17851_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2205_a.field17856_A, out var value))
		{
			field17847_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2205_a.field17857_a, out var value2))
		{
			field17848_a = value2.As<double>();
		}
		if (P_0.TryGetProperty(Type2205_a.field17858_B, out var value3))
		{
			field17849_B = value3.As<double>();
		}
		if (P_0.TryGetProperty(Type2205_a.field17859_b, out var value4))
		{
			field17850_b = value4.As<double>();
		}
		if (P_0.TryGetProperty(Type2205_a.field17860_C, out var value5))
		{
			field17851_A = value5.As<float>();
		}
	}
}
