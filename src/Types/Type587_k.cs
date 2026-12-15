using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_G;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_a;

public class Type587_k : Control
{
	public class Type588_A : MethodName
	{
		public static readonly StringName field5264_A = "_Ready";

		public static readonly StringName field5265_a = "Step";

		public static readonly StringName field5266_B = "_Process";

		public static readonly StringName field5267_b = "_Draw";
	}

	public class Type589_a : PropertyName
	{
		public static readonly StringName field5268_A = "Plus";

		public static readonly StringName field5269_a = "Minus";

		public static readonly StringName field5270_B = "_game";

		public static readonly StringName field5271_b = "_hold";
	}

	public class Type590_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type591_b
	{
		public float field5272_A;

		public Type587_k field5273_A;

		public Font field5274_A;
	}

	private ShortGame field5259_A;

	private float field5260_A;

	[CompilerGenerated]
	private Type1446_h field5261_A;

	[CompilerGenerated]
	private Type1446_h field5262_a;

	public const float field5263_a = 4f;

	public Type1446_h Plus
	{
		[CompilerGenerated]
		get
		{
			return field5261_A;
		}
		[CompilerGenerated]
		private set
		{
			field5261_A = value;
		}
	}

	public Type1446_h Minus
	{
		[CompilerGenerated]
		get
		{
			return field5262_a;
		}
		[CompilerGenerated]
		private set
		{
			field5262_a = value;
		}
	}

	public Type587_k()
		: this(null)
	{
	}

	public Type587_k(ShortGame P_0)
	{
		field5259_A = P_0;
		base.Name = "ShortPsu";
		base.CustomMinimumSize = new Vector2(356f, 372f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		Minus = Type1419_p.Method14075_A(Type870_c.Method6855_b("Turun"), BtnStyle.Cream, 26);
		Plus = Type1419_p.Method14075_A(Type870_c.Method6855_b("Naik"), BtnStyle.Yellow, 26);
		Minus.Name = "Minus";
		Plus.Name = "Plus";
		float num = (base.CustomMinimumSize.X - 54f) * 0.5f;
		Minus.Position = new Vector2(18f, 276f);
		Plus.Position = new Vector2(36f + num, 276f);
		Type1446_h minus = Minus;
		Vector2 size = (Plus.Size = new Vector2(num, 80f));
		minus.Size = size;
		Minus.ButtonDown += delegate
		{
			Method4365_A(-1);
		};
		Plus.ButtonDown += delegate
		{
			Method4365_A(1);
		};
		AddChild(Minus, forceReadableName: false, InternalMode.Disabled);
		AddChild(Plus, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method4365_A(int P_0)
	{
		field5260_A = 0.32f;
		field5259_A?.Method4320_B(P_0);
	}

	public override void _Process(double P_0)
	{
		int num = ((Plus != null && Plus.IsPressed()) ? 1 : ((Minus != null && Minus.IsPressed()) ? (-1) : 0));
		if (num != 0 && field5259_A != null && GodotObject.IsInstanceValid(field5259_A))
		{
			field5260_A -= (float)P_0;
			if (field5260_A <= 0f)
			{
				field5260_A = 0.07f;
				field5259_A.Method4320_B(num);
			}
		}
		QueueRedraw();
	}

	public override void _Draw()
	{
		Type591_b type591_b = default(Type591_b);
		type591_b.field5273_A = this;
		Vector2 size = base.Size;
		DrawRect(new Rect2(Vector2.Zero, size), new Color("#2B2F36"));
		DrawRect(new Rect2(Vector2.Zero, size), new Color("#14161A"), filled: false, 4f);
		type591_b.field5274_A = Type1419_p.FontHeavy;
		DrawString(type591_b.field5274_A, new Vector2(18f, 32f), Type870_c.Method6855_b("POWER SUPPLY DC"), HorizontalAlignment.Left, -1f, 24, Type1419_p.field13956_k, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		if (field5259_A != null && GodotObject.IsInstanceValid(field5259_A))
		{
			type591_b.field5272_A = (size.X - 54f) * 0.5f;
			Color color = ((field5259_A.Current > field5259_A.BandHi) ? Type1419_p.field13947_G : ((field5259_A.Current >= field5259_A.BandLo) ? Type1419_p.field13945_F : new Color("#E8C24A")));
			Method4378_A(18f, Type870_c.Method6855_b("TEGANGAN"), $"{field5259_A.Volt:0.00} V", new Color("#E8C24A"), ref type591_b);
			Method4378_A(36f + type591_b.field5272_A, Type870_c.Method6855_b("ARUS"), $"{field5259_A.Current:0.00} A", color, ref type591_b);
			Rect2 rect = new Rect2(18f, 176f, size.X - 36f, 26f);
			float num = rect.Size.X * field5259_A.BandLo / 4f;
			float num2 = rect.Size.X * field5259_A.BandHi / 4f;
			DrawRect(new Rect2(rect.Position, new Vector2(num, rect.Size.Y)), new Color("#4A5361"));
			DrawRect(new Rect2(rect.Position + new Vector2(num, 0f), new Vector2(num2 - num, rect.Size.Y)), Type1419_p.field13945_F);
			DrawRect(new Rect2(rect.Position + new Vector2(num2, 0f), new Vector2(rect.Size.X - num2, rect.Size.Y)), Type1419_p.field13947_G);
			float x = rect.Position.X + rect.Size.X * Mathf.Clamp(field5259_A.Current / 4f, 0f, 1f);
			DrawLine(new Vector2(x, rect.Position.Y - 8f), new Vector2(x, rect.End.Y + 8f), new Color("#0B0D10"), 9f);
			DrawLine(new Vector2(x, rect.Position.Y - 7f), new Vector2(x, rect.End.Y + 7f), Colors.White, 4f);
			DrawString(type591_b.field5274_A, new Vector2(rect.Position.X, rect.Position.Y - 8f), Type870_c.Method6855_b("KURANG"), HorizontalAlignment.Left, -1f, 16, new Color("#8C97A6"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(type591_b.field5274_A, new Vector2(rect.Position.X + num + 4f, rect.Position.Y - 8f), Type870_c.Method6855_b("PAS"), HorizontalAlignment.Left, -1f, 16, Type1419_p.field13945_F, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			DrawString(type591_b.field5274_A, new Vector2(rect.Position.X + num2 + 4f, rect.Position.Y - 8f), Type870_c.Method6855_b("BAHAYA"), HorizontalAlignment.Left, -1f, 16, Type1419_p.field13947_G, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			Vector2 vector = new Vector2(30f, 240f);
			DrawCircle(vector, 10f, new Color("#0B0D10"));
			DrawCircle(vector, 7f, field5259_A.Limited ? Type1419_p.field13943_E : new Color("#3A4250"));
			DrawString(type591_b.field5274_A, vector + new Vector2(18f, 7f), field5259_A.Limited ? Type870_c.Method6855_b("CC: arus dibatasi") : (field5259_A.AutoLimit ? Type870_c.Method6855_b("CC: batas arus aktif") : Type870_c.Method6855_b("Jaga arus sendiri")), HorizontalAlignment.Left, size.X - 70f, 18, field5259_A.Limited ? Type1419_p.field13943_E : new Color("#8C97A6"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type588_A.field5264_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type588_A.field5265_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type588_A.field5266_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type588_A.field5267_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type588_A.field5264_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type588_A.field5265_a && P_1.Count == 1)
		{
			Method4365_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type588_A.field5266_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type588_A.field5267_b && P_1.Count == 0)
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
		if (method == Type588_A.field5264_A)
		{
			return true;
		}
		if (method == Type588_A.field5265_a)
		{
			return true;
		}
		if (method == Type588_A.field5266_B)
		{
			return true;
		}
		if (method == Type588_A.field5267_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type589_a.field5268_A)
		{
			Plus = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type589_a.field5269_a)
		{
			Minus = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type589_a.field5270_B)
		{
			field5259_A = VariantUtils.ConvertTo<ShortGame>(in value);
			return true;
		}
		if (name == Type589_a.field5271_b)
		{
			field5260_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1446_h from;
		if (name == Type589_a.field5268_A)
		{
			from = Plus;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type589_a.field5269_a)
		{
			from = Minus;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type589_a.field5270_B)
		{
			value = VariantUtils.CreateFrom(in field5259_A);
			return true;
		}
		if (name == Type589_a.field5271_b)
		{
			value = VariantUtils.CreateFrom(in field5260_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type589_a.field5270_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type589_a.field5271_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type589_a.field5268_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type589_a.field5269_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type589_a.field5268_A, Variant.From<Type1446_h>(Plus));
		P_0.AddProperty(Type589_a.field5269_a, Variant.From<Type1446_h>(Minus));
		P_0.AddProperty(Type589_a.field5270_B, Variant.From(in field5259_A));
		P_0.AddProperty(Type589_a.field5271_b, Variant.From(in field5260_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type589_a.field5268_A, out var value))
		{
			Plus = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type589_a.field5269_a, out var value2))
		{
			Minus = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type589_a.field5270_B, out var value3))
		{
			field5259_A = value3.As<ShortGame>();
		}
		if (P_0.TryGetProperty(Type589_a.field5271_b, out var value4))
		{
			field5260_A = value4.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method4376_A()
	{
		Method4365_A(-1);
	}

	[CompilerGenerated]
	private void Method4377_a()
	{
		Method4365_A(1);
	}

	[CompilerGenerated]
	private void Method4378_A(float P_0, string P_1, string P_2, Color P_3, ref Type591_b P_4)
	{
		Rect2 rect = new Rect2(P_0, 48f, P_4.field5272_A, 96f);
		DrawRect(rect, new Color("#0B0D10"));
		DrawString(P_4.field5274_A, rect.Position + new Vector2(10f, 24f), P_1, HorizontalAlignment.Left, -1f, 18, new Color("#8C97A6"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(P_4.field5274_A, rect.Position + new Vector2(10f, 78f), P_2, HorizontalAlignment.Left, -1f, 42, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}
}
