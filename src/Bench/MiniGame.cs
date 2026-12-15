using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_b;
using Recovered_c;

namespace Recovered_a;

[ScriptPath("res://src/Bench/MiniGame.cs")]
public abstract class MiniGame : Node3D
{
	public class Type733_A : MethodName
	{
		public static readonly StringName field7033_A = "Begin";

		public static readonly StringName field7034_a = "Tick";

		public static readonly StringName field7035_B = "OnInput";

		public static readonly StringName field7036_b = "End";

		public static readonly StringName field7037_C = "ApplyCompleted";

		public static readonly StringName field7038_c = "OnToolChanged";

		public static readonly StringName field7039_D = "Complete";

		public static readonly StringName field7040_d = "ForceComplete";

		public static readonly StringName field7041_E = "ConsumeStepPart";

		public static readonly StringName field7042_e = "Tol";

		public static readonly StringName field7043_F = "Pace";

		public static readonly StringName field7044_f = "FastPace";

		public static readonly StringName field7045_G = "HoldOf";

		public static readonly StringName field7046_g = "AnnounceTool";

		public static readonly StringName field7047_H = "ErrorScore";

		public static readonly StringName field7048_h = "TimePenalty";

		public static readonly StringName field7049_I = "GradeColor";
	}

	public class Type734_a : PropertyName
	{
		public static readonly StringName field7050_A = "StepIndex";

		public static readonly StringName field7051_a = "Running";

		public static readonly StringName field7052_B = "Finished";

		public static readonly StringName field7053_b = "Elapsed";

		public static readonly StringName field7054_C = "Score";

		public static readonly StringName field7055_c = "Primed";

		public static readonly StringName field7056_D = "NeedsPartUpFront";

		public static readonly StringName field7057_d = "StartTool";

		public static readonly StringName field7058_E = "L";

		public static readonly StringName field7059_e = "Difficulty";

		public static readonly StringName field7060_F = "SpeedMul";

		public static readonly StringName field7061_f = "L1";

		public static readonly StringName field7062_G = "ToolSpeed";

		public static readonly StringName field7063_g = "ToolLock";

		public static readonly StringName field7064_H = "HoldMul";

		public static readonly StringName field7065_h = "PartConsumed";

		public static readonly StringName field7066_I = "Begun";

		public static readonly StringName field7067_i = "Ended";
	}

	public class Type735_B : SignalName
	{
	}

	[CompilerGenerated]
	private Type73_F field7020_A;

	[CompilerGenerated]
	private Type1087_B field7021_A;

	[CompilerGenerated]
	private int field7022_A;

	[CompilerGenerated]
	private bool field7023_A;

	[CompilerGenerated]
	private bool field7024_a;

	[CompilerGenerated]
	private float field7025_A;

	[CompilerGenerated]
	private float field7026_a;

	[CompilerGenerated]
	private bool field7027_B;

	internal bool field7028_b;

	internal bool field7029_C;

	internal bool field7030_c;

	internal Action<MiniGame, float> field7031_A;

	public static bool field7032_D;

	public Type73_F Ctx
	{
		[CompilerGenerated]
		get
		{
			return field7020_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7020_A = value;
		}
	}

	public Type1087_B Step
	{
		[CompilerGenerated]
		get
		{
			return field7021_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7021_A = value;
		}
	}

	public int StepIndex
	{
		[CompilerGenerated]
		get
		{
			return field7022_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7022_A = value;
		}
	}

	public bool Running
	{
		[CompilerGenerated]
		get
		{
			return field7023_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7023_A = value;
		}
	}

	public bool Finished
	{
		[CompilerGenerated]
		get
		{
			return field7024_a;
		}
		[CompilerGenerated]
		private set
		{
			field7024_a = value;
		}
	}

	public float Elapsed
	{
		[CompilerGenerated]
		get
		{
			return field7025_A;
		}
		[CompilerGenerated]
		internal set
		{
			field7025_A = value;
		}
	}

	public float Score
	{
		[CompilerGenerated]
		get
		{
			return field7026_a;
		}
		[CompilerGenerated]
		private set
		{
			field7026_a = value;
		}
	}

	public bool Primed
	{
		[CompilerGenerated]
		get
		{
			return field7027_B;
		}
		[CompilerGenerated]
		internal set
		{
			field7027_B = value;
		}
	}

	public virtual bool NeedsPartUpFront => true;

	public virtual string StartTool => Step?.Tool;

	protected float Prop1006_L => Ctx?.Method624_A(Step?.Tool) ?? 1f;

	protected int Difficulty => Mathf.Clamp(Ctx?.Ticket?.Fault?.Difficulty ?? 1, 1, 5);

	protected float SpeedMul => 1f + 0.12f * (float)(Difficulty - 1);

	protected float L1 => Type841_x.Sim?.Method12183_b(Step?.Tool, 1) ?? 1f;

	protected float ToolSpeed => Type841_x.Sim?.Method12185_aF(Step?.Tool) ?? 1f;

	protected int ToolLock => Type841_x.Sim?.Method12187_af(Step?.Tool) ?? 0;

	protected float HoldMul => Method5669_A(ToolLock);

	public abstract void Virtual_A();

	public virtual void Virtual_A(double P_0)
	{
	}

	public virtual void Virtual_A(InputEvent P_0)
	{
	}

	public virtual void Virtual_a()
	{
	}

	public virtual void Virtual_B()
	{
		Ctx?.Fault?.Method1881_D(Step);
	}

	public virtual void Virtual_A(string P_0)
	{
	}

	protected void Method5656_A(float P_0)
	{
		if (!Finished)
		{
			Finished = true;
			Running = false;
			Score = Mathf.Clamp(float.IsNaN(P_0) ? 0f : P_0, 0f, 1f);
			field7031_A?.Invoke(this, Score);
		}
	}

	internal void Method5657_a(float P_0)
	{
		Method5656_A(P_0);
	}

	protected bool Method5658_b()
	{
		if (field7028_b || string.IsNullOrEmpty(Step?.Part))
		{
			return true;
		}
		if (Type841_x.Sim == null || !Type841_x.Sim.Method12244_A(Step.Part))
		{
			return false;
		}
		field7028_b = true;
		return true;
	}

	protected float Method5662_B(float P_0)
	{
		return P_0 * Prop1006_L;
	}

	protected float Method5663_b(float P_0)
	{
		return P_0 * SpeedMul / Mathf.Sqrt(Mathf.Max(0.2f, Prop1006_L));
	}

	protected float Method5667_C(float P_0)
	{
		return P_0 * SpeedMul / Mathf.Sqrt(Mathf.Max(0.2f, L1)) * ToolSpeed;
	}

	internal static float Method5669_A(int P_0)
	{
		if (P_0 < 2)
		{
			if (P_0 == 1)
			{
				return 0.6f;
			}
			return 1f;
		}
		return 0.35f;
	}

	protected void Method5670_C()
	{
		Type1218_G sim = Type841_x.Sim;
		string text = Step?.Tool;
		if (sim == null || (Type1045_v.Active && !field7032_D) || !Type1218_G.Method12184_ae(text))
		{
			return;
		}
		int num = sim.Method12176_aD(text);
		if (num <= 1)
		{
			return;
		}
		string text2 = $"tool_news_{text}_{num}";
		if (!sim.State.Method6804_B(text2))
		{
			sim.State.Method6805_A(text2);
			Type1093_E type1093_E = Type1082_a.Method10207_C(text);
			string text3 = Type762_q.Method5830_A(sim, text, num);
			if (type1093_E != null && text3 != null)
			{
				Ctx.Method655_A(Type870_c.Method6855_b(type1093_E.Levels[Mathf.Clamp(num, 1, type1093_E.Levels.Length) - 1].Name) + ": " + text3, Type1419_p.field13945_F, null, 30);
			}
		}
	}

	protected static float Method5671_A(float P_0, float P_1, float P_2)
	{
		return Type1078_Z.Method10150_A(Mathf.Abs(P_0), P_1, P_2, 1f, 0f);
	}

	protected float Method5672_a(float P_0, float P_1, float P_2 = 2.2f)
	{
		if (!Primed)
		{
			return Type1078_Z.Method10150_A(Elapsed, P_0, P_0 * P_2, 0f, P_1);
		}
		return 0f;
	}

	public static Color Method5673_c(float P_0)
	{
		if (!(P_0 >= 0.92f))
		{
			if (!(P_0 >= 0.78f))
			{
				if (!(P_0 >= 0.55f))
				{
					if (P_0 >= 0.35f)
					{
						return Type1419_p.field13950_h;
					}
					return Type1419_p.field13947_G;
				}
				return Type1419_p.field13943_E;
			}
			return new Color("#8FCB3A");
		}
		return Type1419_p.field13945_F;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(17)
		{
			new MethodInfo(Type733_A.field7033_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type733_A.field7034_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7035_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type733_A.field7036_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type733_A.field7037_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type733_A.field7038_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7039_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "score01", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7040_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "score01", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7041_E, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type733_A.field7042_e, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "baseTolerance", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7043_F, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "baseSpeed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7044_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "baseSpeed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7045_G, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "toolLock", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7046_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type733_A.field7047_H, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "error", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "perfect", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "worst", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7048_h, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "parSeconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "maxPenalty", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "slowFactor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type733_A.field7049_I, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "score01", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type733_A.field7033_A && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7034_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7035_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7036_b && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7037_C && P_1.Count == 0)
		{
			Virtual_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7038_c && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7039_D && P_1.Count == 1)
		{
			Method5656_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7040_d && P_1.Count == 1)
		{
			Method5657_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7041_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method5658_b());
			return true;
		}
		if (method == Type733_A.field7042_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5662_B(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type733_A.field7043_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5663_b(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type733_A.field7044_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5667_C(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type733_A.field7045_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5669_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type733_A.field7046_g && P_1.Count == 0)
		{
			Method5670_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type733_A.field7047_H && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5671_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type733_A.field7048_h && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5672_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type733_A.field7049_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method5673_c(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5676_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type733_A.field7045_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5669_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type733_A.field7047_H && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5671_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type733_A.field7049_I && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method5673_c(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type733_A.field7033_A)
		{
			return true;
		}
		if (method == Type733_A.field7034_a)
		{
			return true;
		}
		if (method == Type733_A.field7035_B)
		{
			return true;
		}
		if (method == Type733_A.field7036_b)
		{
			return true;
		}
		if (method == Type733_A.field7037_C)
		{
			return true;
		}
		if (method == Type733_A.field7038_c)
		{
			return true;
		}
		if (method == Type733_A.field7039_D)
		{
			return true;
		}
		if (method == Type733_A.field7040_d)
		{
			return true;
		}
		if (method == Type733_A.field7041_E)
		{
			return true;
		}
		if (method == Type733_A.field7042_e)
		{
			return true;
		}
		if (method == Type733_A.field7043_F)
		{
			return true;
		}
		if (method == Type733_A.field7044_f)
		{
			return true;
		}
		if (method == Type733_A.field7045_G)
		{
			return true;
		}
		if (method == Type733_A.field7046_g)
		{
			return true;
		}
		if (method == Type733_A.field7047_H)
		{
			return true;
		}
		if (method == Type733_A.field7048_h)
		{
			return true;
		}
		if (method == Type733_A.field7049_I)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type734_a.field7050_A)
		{
			StepIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type734_a.field7051_a)
		{
			Running = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type734_a.field7052_B)
		{
			Finished = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type734_a.field7053_b)
		{
			Elapsed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type734_a.field7054_C)
		{
			Score = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type734_a.field7055_c)
		{
			Primed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type734_a.field7065_h)
		{
			field7028_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type734_a.field7066_I)
		{
			field7029_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type734_a.field7067_i)
		{
			field7030_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		int from;
		if (name == Type734_a.field7050_A)
		{
			from = StepIndex;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type734_a.field7051_a)
		{
			from2 = Running;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type734_a.field7052_B)
		{
			from2 = Finished;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		float from3;
		if (name == Type734_a.field7053_b)
		{
			from3 = Elapsed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7054_C)
		{
			from3 = Score;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7055_c)
		{
			from2 = Primed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type734_a.field7056_D)
		{
			from2 = NeedsPartUpFront;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type734_a.field7057_d)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type734_a.field7058_E)
		{
			from3 = Prop1006_L;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7059_e)
		{
			from = Difficulty;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type734_a.field7060_F)
		{
			from3 = SpeedMul;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7061_f)
		{
			from3 = L1;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7062_G)
		{
			from3 = ToolSpeed;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7063_g)
		{
			from = ToolLock;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type734_a.field7064_H)
		{
			from3 = HoldMul;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type734_a.field7065_h)
		{
			value = VariantUtils.CreateFrom(in field7028_b);
			return true;
		}
		if (name == Type734_a.field7066_I)
		{
			value = VariantUtils.CreateFrom(in field7029_C);
			return true;
		}
		if (name == Type734_a.field7067_i)
		{
			value = VariantUtils.CreateFrom(in field7030_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type734_a.field7050_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7051_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7052_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7053_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7054_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7055_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7065_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7066_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7067_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type734_a.field7056_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type734_a.field7057_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7058_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type734_a.field7059_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7060_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7061_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7062_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type734_a.field7063_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type734_a.field7064_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type734_a.field7050_A, Variant.From<int>(StepIndex));
		P_0.AddProperty(Type734_a.field7051_a, Variant.From<bool>(Running));
		P_0.AddProperty(Type734_a.field7052_B, Variant.From<bool>(Finished));
		P_0.AddProperty(Type734_a.field7053_b, Variant.From<float>(Elapsed));
		P_0.AddProperty(Type734_a.field7054_C, Variant.From<float>(Score));
		P_0.AddProperty(Type734_a.field7055_c, Variant.From<bool>(Primed));
		P_0.AddProperty(Type734_a.field7065_h, Variant.From(in field7028_b));
		P_0.AddProperty(Type734_a.field7066_I, Variant.From(in field7029_C));
		P_0.AddProperty(Type734_a.field7067_i, Variant.From(in field7030_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type734_a.field7050_A, out var value))
		{
			StepIndex = value.As<int>();
		}
		if (P_0.TryGetProperty(Type734_a.field7051_a, out var value2))
		{
			Running = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type734_a.field7052_B, out var value3))
		{
			Finished = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type734_a.field7053_b, out var value4))
		{
			Elapsed = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type734_a.field7054_C, out var value5))
		{
			Score = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type734_a.field7055_c, out var value6))
		{
			Primed = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type734_a.field7065_h, out var value7))
		{
			field7028_b = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type734_a.field7066_I, out var value8))
		{
			field7029_C = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type734_a.field7067_i, out var value9))
		{
			field7030_c = value9.As<bool>();
		}
	}
}
