using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_d;

public class Type2244_I : Control
{
	public class Type2245_A : MethodName
	{
		public static readonly StringName field18645_A = "_Ready";

		public static readonly StringName field18646_a = "ShowAt";

		public static readonly StringName field18647_B = "Dismiss";

		public static readonly StringName field18648_b = "_Process";

		public static readonly StringName field18649_C = "_Draw";
	}

	public class Type2246_a : PropertyName
	{
		public static readonly StringName field18650_A = "Showing";

		public static readonly StringName field18651_a = "Title";

		public static readonly StringName field18652_B = "Sub";

		public static readonly StringName field18653_b = "_title";

		public static readonly StringName field18654_C = "_sub";

		public static readonly StringName field18655_c = "_icon";

		public static readonly StringName field18656_D = "_anchor";

		public static readonly StringName field18657_d = "_shown";

		public static readonly StringName field18658_E = "_a";

		public static readonly StringName field18659_e = "_want";

		public static readonly StringName field18660_F = "_placed";
	}

	public class Type2247_B : SignalName
	{
	}

	private const int field18627_A = 24;

	private const int field18628_a = 18;

	private const float field18629_A = 26f;

	private const float field18630_a = 14f;

	private const float field18631_B = 8f;

	private const float field18632_b = 10f;

	private const float field18633_C = 9f;

	private const float field18634_c = 10f;

	private string field18635_A = "";

	private string field18636_a = "";

	private Type1472_V.Kind field18637_A;

	private Vector2 field18638_A;

	private Vector2 field18639_a;

	private float field18640_D;

	private bool field18641_A;

	private bool field18642_a;

	private static StyleBoxFlat field18643_A;

	private static StyleBoxFlat field18644_a;

	public bool Showing => field18641_A;

	public string Title => field18635_A;

	public string Sub => field18636_a;

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (field18643_A == null)
		{
			field18643_A = Type1419_p.Method14062_A(Type1419_p.field13953_J, 12, 2, Type1419_p.field13952_i);
		}
		if (field18644_a == null)
		{
			field18644_a = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.25f), 13);
		}
		base.Visible = false;
	}

	public void Method19035_A(Vector2 P_0, string P_1, string P_2, Type1472_V.Kind P_3)
	{
		bool num = P_1 != field18635_A || P_2 != field18636_a || P_3 != field18637_A;
		field18635_A = P_1 ?? "";
		field18636_a = P_2 ?? "";
		field18637_A = P_3;
		field18638_A = P_0;
		if (!field18641_A || !field18642_a)
		{
			field18639_a = P_0;
			field18642_a = true;
		}
		field18641_A = true;
		base.Visible = true;
		if (num)
		{
			QueueRedraw();
		}
	}

	public void Method19036_A(bool P_0 = false)
	{
		field18641_A = false;
		if (P_0)
		{
			field18640_D = 0f;
			base.Visible = false;
		}
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		float num2 = (field18641_A ? 1f : 0f);
		if (Mathf.IsEqualApprox(field18640_D, num2) && (!field18641_A || field18639_a.DistanceSquaredTo(field18638_A) < 0.01f))
		{
			if (!field18641_A && base.Visible)
			{
				base.Visible = false;
				field18642_a = false;
			}
		}
		else
		{
			field18640_D = Mathf.MoveToward(field18640_D, num2, num / (field18641_A ? 0.12f : 0.1f));
			field18639_a = field18639_a.Lerp(field18638_A, Type1078_Z.Method10151_A(22f, num));
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		if (!(field18640_D <= 0.001f) && field18635_A.Length != 0)
		{
			Font fontBold = Type1419_p.FontBold;
			Font fontRegular = Type1419_p.FontRegular;
			Vector2 stringSize = fontBold.GetStringSize(field18635_A, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
			Vector2 vector = ((field18636_a.Length > 0) ? fontRegular.GetStringSize(field18636_a, HorizontalAlignment.Left, -1f, 18, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal) : Vector2.Zero);
			float num = Mathf.Max(stringSize.X, vector.X);
			float num2 = 64f + num;
			float num3 = 40f + ((field18636_a.Length > 0) ? 21f : 0f) + 2f;
			float num4 = field18640_D * field18640_D * (3f - 2f * field18640_D);
			Vector2 vector2 = field18639_a + new Vector2(0f, (1f - num4) * 8f);
			float x = Mathf.Clamp(vector2.X - num2 * 0.5f, 10f, Mathf.Max(10f, base.Size.X - num2 - 10f));
			float y = Mathf.Max(10f, vector2.Y - 9f - num3);
			Rect2 rect = new Rect2(x, y, num2, num3);
			field18644_a.BgColor = new Color(0f, 0f, 0f, 0.25f * num4);
			field18643_A.BgColor = new Color(Type1419_p.field13953_J, 0.96f * num4);
			field18643_A.BorderColor = new Color(Type1419_p.field13952_i, num4);
			DrawStyleBox(field18644_a, new Rect2(rect.Position + new Vector2(0f, 4f), rect.Size));
			float num5 = Mathf.Clamp(vector2.X, rect.Position.X + 18f, rect.End.X - 18f);
			Vector2[] points = new Vector2[3]
			{
				new Vector2(num5 - 9f, rect.End.Y - 2f),
				new Vector2(num5 + 9f, rect.End.Y - 2f),
				new Vector2(num5, rect.End.Y + 9f)
			};
			DrawColoredPolygon(points, new Color(Type1419_p.field13952_i, num4));
			DrawStyleBox(field18643_A, rect);
			Vector2[] points2 = new Vector2[3]
			{
				new Vector2(num5 - 9f + 3f, rect.End.Y - 3f),
				new Vector2(num5 + 9f - 3f, rect.End.Y - 3f),
				new Vector2(num5, rect.End.Y + 9f - 4f)
			};
			DrawColoredPolygon(points2, new Color(Type1419_p.field13953_J, num4));
			Vector2 vector3 = new Vector2(rect.Position.X + 14f + 13f, rect.Position.Y + num3 * 0.5f);
			DrawCircle(vector3, 16f, new Color(Type1419_p.field13943_E, num4));
			if (field18637_A != Type1472_V.Kind.None)
			{
				Type1472_V.Method14352_A(this, field18637_A, new Rect2(vector3 - new Vector2(26f, 26f) * 0.31f, new Vector2(26f, 26f) * 0.62f), new Color(Type1419_p.field13953_J, num4));
			}
			float x2 = rect.Position.X + 14f + 26f + 10f;
			float y2 = rect.Position.Y + 8f + fontBold.GetAscent(24) - 1f;
			DrawString(fontBold, new Vector2(x2, y2), field18635_A, HorizontalAlignment.Left, -1f, 24, new Color(Type1419_p.field13956_k, num4), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			if (field18636_a.Length > 0)
			{
				DrawString(fontRegular, new Vector2(x2, rect.Position.Y + 8f + 24f + 3f + fontRegular.GetAscent(18)), field18636_a, HorizontalAlignment.Left, -1f, 18, new Color(Type1419_p.field13937_B, 0.9f * num4), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type2245_A.field18645_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2245_A.field18646_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "anchor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2245_A.field18647_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "instant", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2245_A.field18648_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2245_A.field18649_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2245_A.field18645_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2245_A.field18646_a && P_1.Count == 4)
		{
			Method19035_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2245_A.field18647_B && P_1.Count == 1)
		{
			Method19036_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2245_A.field18648_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2245_A.field18649_C && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2245_A.field18645_A)
		{
			return true;
		}
		if (method == Type2245_A.field18646_a)
		{
			return true;
		}
		if (method == Type2245_A.field18647_B)
		{
			return true;
		}
		if (method == Type2245_A.field18648_b)
		{
			return true;
		}
		if (method == Type2245_A.field18649_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2246_a.field18653_b)
		{
			field18635_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2246_a.field18654_C)
		{
			field18636_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2246_a.field18655_c)
		{
			field18637_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		if (name == Type2246_a.field18656_D)
		{
			field18638_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2246_a.field18657_d)
		{
			field18639_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type2246_a.field18658_E)
		{
			field18640_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type2246_a.field18659_e)
		{
			field18641_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2246_a.field18660_F)
		{
			field18642_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2246_a.field18650_A)
		{
			value = VariantUtils.CreateFrom<bool>(Showing);
			return true;
		}
		string from;
		if (name == Type2246_a.field18651_a)
		{
			from = Title;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2246_a.field18652_B)
		{
			from = Sub;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2246_a.field18653_b)
		{
			value = VariantUtils.CreateFrom(in field18635_A);
			return true;
		}
		if (name == Type2246_a.field18654_C)
		{
			value = VariantUtils.CreateFrom(in field18636_a);
			return true;
		}
		if (name == Type2246_a.field18655_c)
		{
			value = VariantUtils.CreateFrom(in field18637_A);
			return true;
		}
		if (name == Type2246_a.field18656_D)
		{
			value = VariantUtils.CreateFrom(in field18638_A);
			return true;
		}
		if (name == Type2246_a.field18657_d)
		{
			value = VariantUtils.CreateFrom(in field18639_a);
			return true;
		}
		if (name == Type2246_a.field18658_E)
		{
			value = VariantUtils.CreateFrom(in field18640_D);
			return true;
		}
		if (name == Type2246_a.field18659_e)
		{
			value = VariantUtils.CreateFrom(in field18641_A);
			return true;
		}
		if (name == Type2246_a.field18660_F)
		{
			value = VariantUtils.CreateFrom(in field18642_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2246_a.field18653_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2246_a.field18654_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2246_a.field18655_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2246_a.field18656_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type2246_a.field18657_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2246_a.field18658_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2246_a.field18659_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2246_a.field18660_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2246_a.field18650_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2246_a.field18651_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2246_a.field18652_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2246_a.field18653_b, Variant.From(in field18635_A));
		P_0.AddProperty(Type2246_a.field18654_C, Variant.From(in field18636_a));
		P_0.AddProperty(Type2246_a.field18655_c, Variant.From(in field18637_A));
		P_0.AddProperty(Type2246_a.field18656_D, Variant.From(in field18638_A));
		P_0.AddProperty(Type2246_a.field18657_d, Variant.From(in field18639_a));
		P_0.AddProperty(Type2246_a.field18658_E, Variant.From(in field18640_D));
		P_0.AddProperty(Type2246_a.field18659_e, Variant.From(in field18641_A));
		P_0.AddProperty(Type2246_a.field18660_F, Variant.From(in field18642_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2246_a.field18653_b, out var value))
		{
			field18635_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18654_C, out var value2))
		{
			field18636_a = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18655_c, out var value3))
		{
			field18637_A = value3.As<Type1472_V.Kind>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18656_D, out var value4))
		{
			field18638_A = value4.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18657_d, out var value5))
		{
			field18639_a = value5.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18658_E, out var value6))
		{
			field18640_D = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18659_e, out var value7))
		{
			field18641_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type2246_a.field18660_F, out var value8))
		{
			field18642_a = value8.As<bool>();
		}
	}
}
