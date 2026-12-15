using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_f;

namespace Recovered_A;

public class Type351_z : Control
{
	public enum Screen
	{
		Idle,
		Scan,
		Clean,
		Faulty
	}

	public class Type353_a : MethodName
	{
		public static readonly StringName field2927_A = "Idle";

		public static readonly StringName field2928_a = "Scan";

		public static readonly StringName field2929_B = "Show";

		public static readonly StringName field2930_b = "_Process";

		public static readonly StringName field2931_C = "_Draw";

		public static readonly StringName field2932_c = "Centre";
	}

	public class Type354_B : PropertyName
	{
		public static readonly StringName field2933_A = "Now";

		public static readonly StringName field2934_a = "_game";

		public static readonly StringName field2935_B = "_t";
	}

	public class Type355_b : SignalName
	{
	}

	private HdmiGame field2918_A;

	private float field2919_A;

	[CompilerGenerated]
	private Screen field2920_A;

	private static readonly Color[] field2921_A = new Color[7]
	{
		new Color("#E8E8E8"),
		new Color("#E3D534"),
		new Color("#39C6D8"),
		new Color("#3FBF4A"),
		new Color("#C640B8"),
		new Color("#D8382F"),
		new Color("#2F4FD0")
	};

	public Screen Now
	{
		[CompilerGenerated]
		get
		{
			return field2920_A;
		}
		[CompilerGenerated]
		private set
		{
			field2920_A = value;
		}
	}

	public Type351_z()
		: this(null)
	{
	}

	public Type351_z(HdmiGame P_0)
	{
		field2918_A = P_0;
		base.Name = "HdmiTv";
		base.CustomMinimumSize = new Vector2(356f, 300f);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public void Method2605_A()
	{
		Now = Screen.Idle;
		QueueRedraw();
	}

	public void Method2606_a()
	{
		Now = Screen.Scan;
		QueueRedraw();
	}

	public void Method2607_A(bool P_0)
	{
		Now = (P_0 ? Screen.Clean : Screen.Faulty);
		QueueRedraw();
	}

	public override void _Process(double P_0)
	{
		field2919_A += (float)P_0;
		if (Now != Screen.Clean)
		{
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		Vector2 size = base.Size;
		Rect2 rect = new Rect2(Vector2.Zero, size);
		DrawRect(rect, new Color("#2B2F36"));
		DrawRect(rect, new Color("#14161A"), filled: false, 4f);
		Rect2 rect2 = new Rect2(18f, 46f, size.X - 36f, size.Y - 100f);
		Font fontHeavy = Type1419_p.FontHeavy;
		DrawString(fontHeavy, new Vector2(18f, 32f), Type870_c.Method6855_b("TV TES"), HorizontalAlignment.Left, -1f, 24, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawRect(rect2, new Color("#0B0D10"));
		string text = null;
		Color value = Type1419_p.field13956_k;
		switch (Now)
		{
		case Screen.Idle:
			Method2610_A(fontHeavy, rect2, Type870_c.Method6855_b("TIDAK ADA SINYAL"), 24, new Color("#6C7684"));
			text = Type870_c.Method6855_b("Layar menunggu port baru.");
			break;
		case Screen.Scan:
		{
			Random random2 = new Random((int)(field2919_A * 30f));
			for (int l = 0; l < 90; l++)
			{
				float num4 = 0.2f + 0.6f * (float)random2.NextDouble();
				DrawRect(new Rect2(rect2.Position.X + (float)random2.NextDouble() * (rect2.Size.X - 26f), rect2.Position.Y + (float)random2.NextDouble() * (rect2.Size.Y - 5f), 26f, 5f), new Color(num4, num4, num4));
			}
			text = Type870_c.Method6855_b("MENCARI SINYAL...");
			break;
		}
		default:
		{
			float num = rect2.Size.X / (float)field2921_A.Length;
			for (int i = 0; i < field2921_A.Length; i++)
			{
				DrawRect(new Rect2(rect2.Position.X + (float)i * num, rect2.Position.Y, num + 1f, rect2.Size.Y), field2921_A[i]);
			}
			if (field2918_A != null && GodotObject.IsInstanceValid(field2918_A) && Now == Screen.Faulty)
			{
				float num2 = rect2.Size.X / 19f;
				Random random = new Random((int)(field2919_A * 24f));
				for (int j = 0; j < 19; j++)
				{
					if (field2918_A.Method2426_B(j) != HdmiGame.Joint.Good)
					{
						DrawRect(new Rect2(rect2.Position.X + (float)j * num2, rect2.Position.Y, num2, rect2.Size.Y), Colors.Black);
					}
					if (j < 18 && field2918_A.Method2427_b(j))
					{
						for (int k = 0; k < 26; k++)
						{
							float num3 = (float)random.NextDouble();
							DrawRect(new Rect2(rect2.Position.X + ((float)j + 0.5f) * num2, rect2.Position.Y + (float)random.NextDouble() * (rect2.Size.Y - 6f), num2, 6f), new Color(num3, num3, num3));
						}
					}
				}
			}
			text = ((Now == Screen.Clean) ? Type870_c.Method6855_b("GAMBAR BERSIH") : Type870_c.Method6855_b("Garis = kaki bermasalah"));
			value = ((Now == Screen.Clean) ? Type1419_p.field13945_F : Type1419_p.field13943_E);
			break;
		}
		}
		DrawRect(rect2, new Color("#000000"), filled: false, 3f);
		if (text != null)
		{
			DrawString(fontHeavy, new Vector2(18f, size.Y - 20f), text, HorizontalAlignment.Left, size.X - 36f, 20, value, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	private void Method2610_A(Font P_0, Rect2 P_1, string P_2, int P_3, Color P_4)
	{
		Vector2 stringSize = P_0.GetStringSize(P_2, HorizontalAlignment.Left, -1f, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		DrawString(P_0, P_1.GetCenter() + new Vector2((0f - stringSize.X) * 0.5f, stringSize.Y * 0.3f), P_2, HorizontalAlignment.Left, -1f, P_3, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type353_a.field2927_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type353_a.field2928_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type353_a.field2929_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "clean", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type353_a.field2930_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type353_a.field2931_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type353_a.field2932_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "font", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type353_a.field2927_A && P_1.Count == 0)
		{
			Method2605_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type353_a.field2928_a && P_1.Count == 0)
		{
			Method2606_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type353_a.field2929_B && P_1.Count == 1)
		{
			Method2607_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type353_a.field2930_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type353_a.field2931_C && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type353_a.field2932_c && P_1.Count == 5)
		{
			Method2610_A(VariantUtils.ConvertTo<Font>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type353_a.field2927_A)
		{
			return true;
		}
		if (method == Type353_a.field2928_a)
		{
			return true;
		}
		if (method == Type353_a.field2929_B)
		{
			return true;
		}
		if (method == Type353_a.field2930_b)
		{
			return true;
		}
		if (method == Type353_a.field2931_C)
		{
			return true;
		}
		if (method == Type353_a.field2932_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type354_B.field2933_A)
		{
			Now = VariantUtils.ConvertTo<Screen>(in value);
			return true;
		}
		if (name == Type354_B.field2934_a)
		{
			field2918_A = VariantUtils.ConvertTo<HdmiGame>(in value);
			return true;
		}
		if (name == Type354_B.field2935_B)
		{
			field2919_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type354_B.field2933_A)
		{
			value = VariantUtils.CreateFrom<Screen>(Now);
			return true;
		}
		if (name == Type354_B.field2934_a)
		{
			value = VariantUtils.CreateFrom(in field2918_A);
			return true;
		}
		if (name == Type354_B.field2935_B)
		{
			value = VariantUtils.CreateFrom(in field2919_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type354_B.field2934_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type354_B.field2935_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type354_B.field2933_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type354_B.field2933_A, Variant.From<Screen>(Now));
		P_0.AddProperty(Type354_B.field2934_a, Variant.From(in field2918_A));
		P_0.AddProperty(Type354_B.field2935_B, Variant.From(in field2919_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type354_B.field2933_A, out var value))
		{
			Now = value.As<Screen>();
		}
		if (P_0.TryGetProperty(Type354_B.field2934_a, out var value2))
		{
			field2918_A = value2.As<HdmiGame>();
		}
		if (P_0.TryGetProperty(Type354_B.field2935_B, out var value3))
		{
			field2919_A = value3.As<float>();
		}
	}
}
