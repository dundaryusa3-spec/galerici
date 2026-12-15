using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_G;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_a;

[ScriptPath("res://src/Bench/Games/SoftScreen.cs")]
public class SoftScreen : Control
{
	public class Type627_A : MethodName
	{
		public static readonly StringName field5570_A = "_Ready";

		public static readonly StringName field5571_a = "Nudge";

		public static readonly StringName field5572_B = "Place";

		public static readonly StringName field5573_b = "_Process";

		public static readonly StringName field5574_C = "_GuiInput";

		public static readonly StringName field5575_c = "Box";

		public static readonly StringName field5576_D = "Txt";

		public static readonly StringName field5577_d = "Wrap";

		public static readonly StringName field5578_E = "Mid";

		public static readonly StringName field5579_e = "Ellipse";

		public static readonly StringName field5580_F = "Mark";

		public static readonly StringName field5581_f = "Belly";

		public static readonly StringName field5582_G = "Logo";

		public static readonly StringName field5583_g = "_Draw";

		public static readonly StringName field5584_H = "DrawStick";

		public static readonly StringName field5585_h = "DrawOff";

		public static readonly StringName field5586_I = "KeyRole";

		public static readonly StringName field5587_i = "DrawPost";

		public static readonly StringName field5588_J = "Bar";

		public static readonly StringName field5589_j = "DrawWait";

		public static readonly StringName field5590_K = "DrawSystems";

		public static readonly StringName field5591_k = "DrawParts";

		public static readonly StringName field5592_L = "DrawTerminal";

		public static readonly StringName field5593_l = "DrawDrivers";

		public static readonly StringName field5594_M = "DrawStore";

		public static readonly StringName field5595_m = "DrawWizard";

		public static readonly StringName field5596_N = "DrawHandover";
	}

	public class Type628_a : PropertyName
	{
		public static readonly StringName field5597_A = "M";

		public static readonly StringName field5598_a = "_g";

		public static readonly StringName field5599_B = "_lapak";

		public static readonly StringName field5600_b = "_mouse";

		public static readonly StringName field5601_C = "_org";

		public static readonly StringName field5602_c = "_t";

		public static readonly StringName field5603_D = "_nudge";

		public static readonly StringName field5604_d = "_shown";

		public static readonly StringName field5605_E = "_bottom";
	}

	public class Type629_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type631_C
	{
		public Vector2 field5609_A;
	}

	[CompilerGenerated]
	private sealed class Type643_I
	{
		public SoftGame field5627_A;

		public float field5628_A;

		public float field5629_a;

		public bool field5630_A;

		public SoftScreen field5631_A;

		internal void Method4756_A(string P_0, string P_1, bool P_2)
		{
			Type645_J type645_J = new Type645_J
			{
				field5635_A = this,
				field5634_A = P_0
			};
			float num = Type1419_p.FontBold.GetStringSize(P_1, HorizontalAlignment.Left, -1f, 17, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 48f;
			if (field5628_A + num > 980f)
			{
				field5628_A = 124f;
				field5629_a += 36f;
			}
			Rect2 rect = new Rect2(field5628_A, field5629_a, num, 31f);
			bool flag = P_2 & field5630_A;
			field5631_A.Method4691_A(rect, flag ? new Color("#FBE0DC") : (rect.HasPoint(field5631_A.Prop760_M) ? new Color("#D9E2EE") : field5561_b), 14, 1, flag ? field5566_E : field5560_B);
			field5631_A.Method4692_A(P_1, field5628_A + 12f, field5629_a + 4f, 17, flag ? field5566_E : field5558_A, null, -1f, HorizontalAlignment.Left);
			field5631_A.Method4692_A("×", field5628_A + num - 25f, field5629_a + 2f, 21, flag ? field5566_E : field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			field5631_A.Method4689_A("rm:" + type645_J.field5634_A, rect, type645_J.Method4760_A);
			field5628_A += num + 8f;
		}
	}

	[CompilerGenerated]
	private sealed class Type645_J
	{
		public string field5634_A;

		public Type643_I field5635_A;

		internal void Method4760_A()
		{
			field5635_A.field5627_A.Method4584_D(field5634_A);
		}
	}

	[CompilerGenerated]
	private sealed class Type648_k
	{
		public int field5639_A;

		public SoftScreen field5640_A;


		internal void Method4765_A(string P_0, Action<Rect2> P_1)
		{
			Rect2 obj = new Rect2(34 + field5639_A / 4 * 116, 28 + field5639_A % 4 * 126, 70f, 70f);
			P_1(obj);
			field5640_A.Method4693_A(P_0, obj.Position.X - 20f, obj.End.Y + 4f, 110f, 14, Colors.White, Type1419_p.FontBold, 2, HorizontalAlignment.Center);
			field5639_A++;
		}

		internal void Method4766_A(Rect2 P_0)
		{
			field5640_A.Method4691_A(P_0, new Color("#8A93A1"), 10, 3, field5566_E);
			field5640_A.Method4694_A("?", P_0, 40, Colors.White);
		}
	}

	public const float field5541_A = 1040f;

	public const float field5542_a = 724f;

	public const float field5543_B = 1000f;

	public const float field5544_b = 620f;

	public const float field5545_C = 20f;

	public const float field5546_c = 34f;

	private static readonly Vector2 field5547_A = new Vector2(20f, 20f);

	private const float field5548_D = 40f;

	private readonly SoftGame field5549_A;

	private readonly List<(string Id, Rect2 R, Action Act)> field5550_A = new List<(string, Rect2, Action)>();

	private readonly Dictionary<(Color, int, int, Color), StyleBoxFlat> field5551_A = new Dictionary<(Color, int, int, Color), StyleBoxFlat>();

	private Texture2D field5552_A;

	private Vector2 field5553_a;

	private Vector2 field5554_B;

	private float field5555_d;

	private float field5556_E;

	private float field5557_e;

	private static readonly Color field5558_A = new Color("#1B2230");

	private static readonly Color field5559_a = new Color("#5B6678");

	private static readonly Color field5560_B = new Color("#D5DCE6");

	private static readonly Color field5561_b = new Color("#FFFFFF");

	private static readonly Color field5562_C = new Color("#E9EEF4");

	private static readonly Color field5563_c = new Color("#C9D3DF");

	private static readonly Color field5564_D = new Color("#7C8898");

	private static readonly Color field5565_d = new Color("#2FA84F");

	private static readonly Color field5566_E = new Color("#D8402F");

	private static readonly Color field5567_e = new Color("#E8A91C");

	private float field5568_F = float.MaxValue;

	private static readonly Color[] field5569_A = new Color[8]
	{
		new Color("#3F7FD9"),
		new Color("#E0652B"),
		new Color("#2FA084"),
		new Color("#8A57D6"),
		new Color("#D84C7A"),
		new Color("#3D9BD8"),
		new Color("#C79A16"),
		new Color("#5A6B85")
	};

	public IEnumerable<string> HotIds => field5550_A.Select(((string Id, Rect2 R, Action Act) h) => h.Id);

	private Vector2 Prop760_M => field5553_a - field5554_B;

	public SoftScreen()
		: this(null)
	{
	}

	public SoftScreen(SoftGame P_0)
	{
		field5549_A = P_0;
		base.Name = "SoftScreen";
		base.MouseFilter = MouseFilterEnum.Stop;
		base.Size = new Vector2(1040f, 724f);
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public override void _Ready()
	{
		if (ResourceLoader.Exists("res://assets/brand/lapakpos_mark.png"))
		{
			field5552_A = GD.Load<Texture2D>("res://assets/brand/lapakpos_mark.png");
		}
		Method4683_a();
	}

	public void Method4682_A()
	{
		field5556_E = 0.28f;
	}

	private void Method4683_a()
	{
		BenchHud benchHud = field5549_A?.Ctx?.Hud;
		if (benchHud == null)
		{
			return;
		}
		field5568_F = Mathf.Min(field5568_F, benchHud.BottomLinesTop - 6f);
		float num = Mathf.Max(field5568_F, benchHud.Size.Y * 0.6f);
		float num2 = Type976_p.SafeTop + 10f;
		float num3 = 0f;
		float num4 = num2;
		float num5 = 20f;
		float num6 = benchHud.Size.X - 20f;
		for (float num7 = num2; num7 < benchHud.Size.Y * 0.32f; num7 += 24f)
		{
			(float Left, float Right) tuple = benchHud.Method902_A(num7 + 4f, num - 4f);
			float item = tuple.Left;
			float item2 = tuple.Right;
			item += 14f;
			item2 -= 14f;
			float num8 = Mathf.Min((item2 - item) / 1040f, (num - num7) / 684f);
			if (!(num8 <= num3 + 0.01f))
			{
				num3 = num8;
				num4 = num7;
				num5 = item;
				num6 = item2;
			}
		}
		float num9 = Mathf.Clamp(num3, 0.3f, 1.35f);
		base.Scale = new Vector2(num9, num9);
		float num10 = ((field5556_E > 0f) ? (Mathf.Sin(field5556_E * 60f) * 8f * (field5556_E / 0.28f)) : 0f);
		base.Position = new Vector2((num5 + num6 - 1040f * num9) * 0.5f + num10, num4 + (num - num4 - 684f * num9) * 0.5f);
	}

	public override void _Process(double P_0)
	{
		float num = (float)P_0;
		field5555_d += num;
		field5556_E = Mathf.Max(0f, field5556_E - num);
		field5557_e = Mathf.MoveToward(field5557_e, 1f, num * 5f);
		base.Modulate = new Color(1f, 1f, 1f, field5557_e);
		Method4683_a();
		field5553_a = GetLocalMousePosition();
		QueueRedraw();
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (!(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left || !inputEventMouseButton.Pressed)
		{
			return;
		}
		AcceptEvent();
		for (int num = field5550_A.Count - 1; num >= 0; num--)
		{
			if (field5550_A[num].R.HasPoint(inputEventMouseButton.Position))
			{
				field5550_A[num].Act?.Invoke();
				break;
			}
		}
	}

	public Rect2? Method4686_A(string P_0)
	{
		for (int num = field5550_A.Count - 1; num >= 0; num--)
		{
			if (!(field5550_A[num].Id != P_0))
			{
				Transform2D globalTransformWithCanvas = GetGlobalTransformWithCanvas();
				Rect2 item = field5550_A[num].R;
				return new Rect2(globalTransformWithCanvas * item.Position, item.Size * globalTransformWithCanvas.Scale);
			}
		}
		return null;
	}

	private void Method4689_A(string P_0, Rect2 P_1, Action P_2)
	{
		field5550_A.Add((P_0, new Rect2(P_1.Position + field5554_B, P_1.Size), P_2));
	}

	private StyleBoxFlat Method4690_A(Color P_0, int P_1, int P_2, Color P_3)
	{
		(Color, int, int, Color) key = (P_0, P_1, P_2, P_3);
		if (!field5551_A.TryGetValue(key, out var value))
		{
			if (field5551_A.Count > 400)
			{
				field5551_A.Clear();
			}
			value = (field5551_A[key] = Type1419_p.Method14062_A(P_0, P_1, P_2, P_3));
		}
		return value;
	}

	private void Method4691_A(Rect2 P_0, Color P_1, int P_2 = 0, int P_3 = 0, Color? P_4 = null)
	{
		DrawStyleBox(Method4690_A(P_1, P_2, P_3, P_4 ?? field5558_A), P_0);
	}

	private float Method4692_A(string P_0, float P_1, float P_2, int P_3, Color P_4, Font P_5 = null, float P_6 = -1f, HorizontalAlignment P_7 = HorizontalAlignment.Left)
	{
		if (P_5 == null)
		{
			P_5 = Type1419_p.FontBold;
		}
		DrawString(P_5, new Vector2(P_1, P_2 + P_5.GetAscent(P_3)), P_0 ?? "", P_7, P_6, P_3, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		return P_5.GetHeight(P_3);
	}

	private float Method4693_A(string P_0, float P_1, float P_2, float P_3, int P_4, Color P_5, Font P_6 = null, int P_7 = -1, HorizontalAlignment P_8 = HorizontalAlignment.Left)
	{
		if (P_6 == null)
		{
			P_6 = Type1419_p.FontBold;
		}
		DrawMultilineString(P_6, new Vector2(P_1, P_2 + P_6.GetAscent(P_4)), P_0 ?? "", P_8, P_3, P_4, P_7, P_5, TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		return P_6.GetMultilineStringSize(P_0 ?? "", P_8, P_3, P_4, P_7, TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).Y;
	}

	private void Method4694_A(string P_0, Rect2 P_1, int P_2, Color P_3, Font P_4 = null)
	{
		if (P_4 == null)
		{
			P_4 = Type1419_p.FontHeavy;
		}
		DrawString(P_4, new Vector2(P_1.Position.X, P_1.Position.Y + (P_1.Size.Y - P_4.GetHeight(P_2)) * 0.5f + P_4.GetAscent(P_2)), P_0 ?? "", HorizontalAlignment.Center, P_1.Size.X, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private void Method4695_A(string P_0, Rect2 P_1, string P_2, Color P_3, Color P_4, Action P_5, bool P_6 = true, int P_7 = 22, Font P_8 = null)
	{
		bool flag = P_1.HasPoint(Prop760_M);
		Color color = ((!P_6) ? new Color(P_3, 0.35f) : (flag ? P_3.Lightened(0.14f) : P_3));
		Method4691_A(P_1, color, 9, 2, P_3.Darkened(0.35f));
		Method4694_A(P_2, P_1, P_7, P_6 ? P_4 : new Color(P_4, 0.55f), P_8);
		Method4689_A(P_0, P_1, P_5);
	}

	private void Method4696_A(Vector2 P_0, float P_1, float P_2, Color P_3)
	{
		Vector2[] array = new Vector2[22];
		for (int i = 0; i < array.Length; i++)
		{
			float s = (float)Math.PI * 2f * (float)i / (float)array.Length;
			array[i] = P_0 + new Vector2(Mathf.Cos(s) * P_1, Mathf.Sin(s) * P_2);
		}
		DrawColoredPolygon(array, P_3);
	}

	private void Method4697_A(Vector2 P_0, float P_1, int P_2)
	{
		DrawCircle(P_0, P_1, P_2 switch
		{
			0 => field5566_E, 
			1 => field5565_d, 
			_ => field5567_e, 
		});
		switch (P_2)
		{
		case 1:
			DrawPolyline(new Vector2[3]
			{
				P_0 + new Vector2((0f - P_1) * 0.5f, 0f),
				P_0 + new Vector2((0f - P_1) * 0.1f, P_1 * 0.4f),
				P_0 + new Vector2(P_1 * 0.55f, (0f - P_1) * 0.4f)
			}, Colors.White, P_1 * 0.28f, antialiased: true);
			break;
		case 0:
			DrawLine(P_0 + new Vector2(0f - P_1, 0f - P_1) * 0.42f, P_0 + new Vector2(P_1, P_1) * 0.42f, Colors.White, P_1 * 0.28f, antialiased: true);
			DrawLine(P_0 + new Vector2(P_1, 0f - P_1) * 0.42f, P_0 + new Vector2(0f - P_1, P_1) * 0.42f, Colors.White, P_1 * 0.28f, antialiased: true);
			break;
		default:
			DrawLine(P_0 + new Vector2(0f, (0f - P_1) * 0.5f), P_0 + new Vector2(0f, P_1 * 0.12f), Colors.White, P_1 * 0.28f, antialiased: true);
			DrawCircle(P_0 + new Vector2(0f, P_1 * 0.45f), P_1 * 0.15f, Colors.White);
			break;
		}
	}

	private static (Color Bg, Color Accent) Method4698_A(SoftPlat P_0)
	{
		if ((P_0 & SoftPlat.Jendela) == 0)
		{
			if (P_0 != SoftPlat.None)
			{
				return (Bg: new Color("#1E2A33"), Accent: new Color("#F5A623"));
			}
			return (Bg: new Color("#10151E"), Accent: Type1419_p.field13943_E);
		}
		return (Bg: new Color("#0B4DA2"), Accent: new Color("#5CC8FF"));
	}

	private static Color Method4699_a(SoftPlat P_0)
	{
		return P_0 switch
		{
			SoftPlat.Mentol => new Color("#8FE3B0"), 
			SoftPlat.Enteng => new Color("#FFE9A8"), 
			SoftPlat.Studio => new Color("#F2A6D8"), 
			SoftPlat.Kala => new Color("#7FA2FF"), 
			SoftPlat.Lengkung => new Color("#7FE3F2"), 
			_ => Colors.White, 
		};
	}

	private void Method4700_A(SoftPlat P_0, Vector2 P_1, float P_2)
	{
		Type631_C type631_C = default(Type631_C);
		type631_C.field5609_A = P_1;
		if ((P_0 & SoftPlat.Jendela) != SoftPlat.None)
		{
			Color color = ((P_0 == SoftPlat.J11) ? new Color("#5CC8FF") : new Color("#9AD0F5"));
			float num = P_2 * 0.46f;
			float num2 = P_2 * 0.06f;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					float num3 = type631_C.field5609_A.X + ((i == 0) ? (0f - num - num2 * 0.5f) : (num2 * 0.5f));
					float num4 = type631_C.field5609_A.Y + ((j == 0) ? (0f - num - num2 * 0.5f) : (num2 * 0.5f));
					DrawColoredPolygon(new Vector2[4]
					{
						Method4726_A(num3, num4, ref type631_C),
						Method4726_A(num3 + num, num4, ref type631_C),
						Method4726_A(num3 + num, num4 + num, ref type631_C),
						Method4726_A(num3, num4 + num, ref type631_C)
					}, color);
				}
			}
		}
		else
		{
			Color color2 = new Color("#1A1D24");
			Color color3 = new Color("#F5A623");
			Method4696_A(type631_C.field5609_A + new Vector2((0f - P_2) * 0.16f, P_2 * 0.47f), P_2 * 0.15f, P_2 * 0.07f, color3);
			Method4696_A(type631_C.field5609_A + new Vector2(P_2 * 0.16f, P_2 * 0.47f), P_2 * 0.15f, P_2 * 0.07f, color3);
			Method4696_A(type631_C.field5609_A + new Vector2(0f, P_2 * 0.1f), P_2 * 0.36f, P_2 * 0.42f, color2);
			Method4696_A(type631_C.field5609_A + new Vector2(0f, P_2 * 0.16f), P_2 * 0.24f, P_2 * 0.3f, Method4699_a(P_0));
			DrawCircle(type631_C.field5609_A + new Vector2(0f, (0f - P_2) * 0.26f), P_2 * 0.25f, color2);
			DrawCircle(type631_C.field5609_A + new Vector2((0f - P_2) * 0.09f, (0f - P_2) * 0.3f), P_2 * 0.07f, Colors.White);
			DrawCircle(type631_C.field5609_A + new Vector2(P_2 * 0.09f, (0f - P_2) * 0.3f), P_2 * 0.07f, Colors.White);
			DrawCircle(type631_C.field5609_A + new Vector2((0f - P_2) * 0.08f, (0f - P_2) * 0.29f), P_2 * 0.03f, color2);
			DrawCircle(type631_C.field5609_A + new Vector2(P_2 * 0.08f, (0f - P_2) * 0.29f), P_2 * 0.03f, color2);
			DrawColoredPolygon(new Vector2[3]
			{
				type631_C.field5609_A + new Vector2((0f - P_2) * 0.08f, (0f - P_2) * 0.2f),
				type631_C.field5609_A + new Vector2(P_2 * 0.08f, (0f - P_2) * 0.2f),
				type631_C.field5609_A + new Vector2(0f, (0f - P_2) * 0.1f)
			}, color3);
		}
	}

	private void Method4701_A(Type1168_u P_0, Rect2 P_1)
	{
		if (P_0.Real && field5552_A != null)
		{
			Method4691_A(P_1, field5561_b, 10, 2, Type1872_l.field15825_E);
			DrawTextureRect(field5552_A, P_1.Grow((0f - P_1.Size.X) * 0.12f), tile: false);
		}
		else
		{
			Method4691_A(P_1, P_0.Real ? Type1872_l.field15817_A : field5569_A[Math.Abs(P_0.Id.GetHashCode(StringComparison.Ordinal)) % field5569_A.Length], 10);
			Method4694_A(P_0.Name.Substring(0, 1), P_1, (int)(P_1.Size.Y * 0.58f), Colors.White);
		}
	}

	public override void _Draw()
	{
		field5550_A.Clear();
		field5554_B = Vector2.Zero;
		SoftGame softGame = field5549_A;
		if (softGame != null && GodotObject.IsInstanceValid(softGame) && softGame.Job != null)
		{
			DrawColoredPolygon(new Vector2[4]
			{
				new Vector2(26f, 672f),
				new Vector2(1014f, 672f),
				new Vector2(1040f, 724f),
				new Vector2(0f, 724f)
			}, new Color("#2B3038"));
			DrawLine(new Vector2(26f, 672f), new Vector2(1014f, 672f), new Color("#4A515E"), 3f);
			for (int i = 0; i < 22; i++)
			{
				Method4691_A(new Rect2(250f + (float)i * 25f, 688f, 20f, 12f), new Color("#191C22"), 3);
			}
			for (int j = 0; j < 21; j++)
			{
				Method4691_A(new Rect2(262f + (float)j * 25f, 704f, 20f, 12f), new Color("#191C22"), 3);
			}
			Method4691_A(new Rect2(0f, 0f, 1040f, 674f), new Color("#20242C"), 16, 3, new Color("#3A404C"));
			Method4692_A("NUSATRON", 460f, 648f, 14, new Color("#7B8494"), Type1419_p.FontBold, 120f, HorizontalAlignment.Center);
			DrawCircle(new Vector2(1004f, 657f), 4f, softGame.Plugged ? new Color("#6CF08A") : new Color("#4A3A2A"));
			DrawCircle(new Vector2(520f, 10f), 3f, new Color("#0B0D10"));
			Method4703_A(softGame);
			field5554_B = field5547_A;
			DrawSetTransform(field5547_A);
			Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color("#05070A"));
			switch (softGame.State)
			{
			case SoftGame.Stage.Plug:
				Method4704_a(softGame);
				break;
			case SoftGame.Stage.Post:
				Method4706_B(softGame);
				break;
			case SoftGame.Stage.Wait:
				Method4708_b(softGame);
				break;
			case SoftGame.Stage.OsPick:
			case SoftGame.Stage.Distro:
				Method4709_C(softGame);
				break;
			case SoftGame.Stage.Parts:
				Method4710_c(softGame);
				break;
			case SoftGame.Stage.Terminal:
				Method4711_D(softGame);
				break;
			case SoftGame.Stage.Drivers:
				Method4712_d(softGame);
				break;
			case SoftGame.Stage.Store:
				Method4713_E(softGame);
				break;
			default:
				Method4715_e(softGame);
				break;
			}
			DrawRect(new Rect2(0f, 0f, 1000f, 74.4f), new Color(1f, 1f, 1f, 0.018f));
			DrawSetTransform(Vector2.Zero);
			field5554_B = Vector2.Zero;
		}
	}

	private void Method4703_A(SoftGame P_0)
	{
		float num = 686f;
		Method4691_A(new Rect2(128f, num, 30f, 20f), new Color("#0B0D10"), 3, 2, new Color("#596273"));
		float num2 = Mathf.Lerp(6f, 44f, Type1078_Z.Method10154_a(P_0.PlugK));
		Method4691_A(new Rect2(num2 + 62f, num + 4f, 24f, 12f), new Color("#B9C2CF"), 2);
		Method4691_A(new Rect2(num2, num - 2f, 64f, 24f), P_0.Fast ? new Color("#3A4250") : new Color("#D8402F"), 6, 2, new Color("#14161A"));
		Method4692_A(P_0.Fast ? "SSD" : "USB", num2 + 8f, num + 2f, 13, Colors.White, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		if (P_0.Plugged && P_0.PlugK >= 1f)
		{
			DrawCircle(new Vector2(num2 + 54f, num + 10f), 3f, (Mathf.PosMod(field5555_d, 0.5f) < 0.3f) ? new Color("#6CF08A") : new Color("#1F5A30"));
		}
		if (P_0.State == SoftGame.Stage.Plug && !P_0.Plugged)
		{
			float num3 = 1f + 0.1f * Mathf.Sin(field5555_d * 6f);
			Vector2 center = new Vector2(num2 + 43f, num + 10f);
			DrawArc(center, 44f * num3, 0f, (float)Math.PI * 2f, 28, new Color(0.07f, 0.08f, 0.11f, 0.9f), 7f, antialiased: true);
			DrawArc(center, 44f * num3, 0f, (float)Math.PI * 2f, 28, Type1419_p.field13943_E, 4f, antialiased: true);
			Method4689_A("plug", new Rect2(0f, 664f, 210f, 60f), P_0.Method4547_C);
		}
	}

	private void Method4704_a(SoftGame P_0)
	{
		Font mono = Type408_B.Mono;
		if (!P_0.Plugged)
		{
			Method4694_A(Type870_c.Method6855_b("Laptop mati"), new Rect2(0f, 230f, 1000f, 40f), 30, field5564_D, mono);
			Method4694_A(Type1076_Y.Method10137_a(Type870_c.Method6855_b("Klik flashdisk di kiri bawah untuk mencoloknya")), new Rect2(0f, 280f, 1000f, 30f), 20, field5564_D, mono);
		}
		else
		{
			Method4694_A("NUSATRON", new Rect2(0f, 250f, 1000f, 60f), 44, new Color(field5563_c, P_0.PlugK), Type1419_p.FontHeavy);
		}
	}

	private string Method4705_A(SoftGame P_0, string P_1)
	{
		if (P_1 == P_0.Job.BootKey)
		{
			return Type870_c.Method6855_b("Boot Menu");
		}
		string[] array = new string[3]
		{
			Type870_c.Method6855_b("Setup BIOS"),
			Type870_c.Method6855_b("Diagnostik"),
			Type870_c.Method6855_b("Pemulihan")
		};
		int num = 0;
		string[] bootKeys = P_0.Job.BootKeys;
		foreach (string text in bootKeys)
		{
			if (!(text == P_0.Job.BootKey))
			{
				if (text == P_1)
				{
					return array[num % array.Length];
				}
				num++;
			}
		}
		return "";
	}

	private void Method4706_B(SoftGame P_0)
	{
		Font mono = Type408_B.Mono;
		Type1172_w job = P_0.Job;
		string[] array = new string[5]
		{
			"NUSATRON BIOS 2.4",
			"CPU    : Intul Kor i5, 4 cores",
			$"Memory : {job.Ram * 1024} MB  OK",
			$"Disk 0 : {job.Parts.Sum((Type1170_v type1170_v) => type1170_v.Gb)} GB",
			P_0.Fast ? "USB 1  : SSD Master" : "USB 1  : Flashdisk Installer"
		};
		float num = 40f;
		for (int num2 = 0; num2 < array.Length && !(P_0.PostT < 0.24f * (float)(num2 + 1)); num2++)
		{
			num += Method4692_A(array[num2], 50f, num, (num2 == 0) ? 26 : 22, num2 switch
			{
				2 => Colors.White, 
				0 => field5563_c, 
				_ => field5564_D, 
			}, mono, -1f, HorizontalAlignment.Left) + 8f;
		}
		if (!P_0.KeyOpen)
		{
			return;
		}
		num += 26f;
		string[] bootKeys = job.BootKeys;
		foreach (string text in bootKeys)
		{
			num += Method4692_A("<" + text + ">  " + Method4705_A(P_0, text), 50f, num, 22, field5563_c, mono, -1f, HorizontalAlignment.Left) + 6f;
		}
		bool flag = P_0.BootMisses + P_0.WrongKeys >= 3;
		if (!P_0.KeyHeld)
		{
			Method4691_A(new Rect2(50f, 500f, 900f, 8f), new Color("#1C232D"), 4);
			Method4691_A(new Rect2(50f, 500f, 900f * P_0.KeyLeft, 8f), (P_0.KeyLeft > 0.35f) ? field5563_c : field5566_E, 4);
		}
		int num4 = job.BootKeys.Length;
		float num5 = ((num4 > 1) ? 180f : 320f);
		float num6 = 24f;
		float num7 = (1000f - ((float)num4 * num5 + (float)(num4 - 1) * num6)) * 0.5f;
		for (int num8 = 0; num8 < num4; num8++)
		{
			string field5611_A = job.BootKeys[num8];
			Rect2 rect = new Rect2(num7 + (float)num8 * (num5 + num6), 526f, num5, 64f);
			bool flag2 = flag && field5611_A == job.BootKey;
			Method4695_A("key:" + field5611_A, rect, (num4 > 1) ? field5611_A : (field5611_A + "  " + Type870_c.Method6855_b("Boot Menu")), flag2 ? Type1419_p.field13943_E : new Color("#2B3442"), flag2 ? field5558_A : field5563_c, delegate
			{
				P_0.Method4550_b(field5611_A);
			}, true, 24, mono);
		}
	}

	private void Method4707_A(Rect2 P_0, float P_1, Color P_2, Color P_3)
	{
		Method4691_A(P_0, P_2, (int)(P_0.Size.Y * 0.5f));
		if (P_1 > 0.01f)
		{
			Method4691_A(new Rect2(P_0.Position, new Vector2(Mathf.Max(P_0.Size.Y, P_0.Size.X * P_1), P_0.Size.Y)), P_3, (int)(P_0.Size.Y * 0.5f));
		}
	}

	private void Method4708_b(SoftGame P_0)
	{
		Font mono = Type408_B.Mono;
		switch (P_0.Waiting)
		{
		case SoftGame.WaitKind.Install:
		{
			var (color, color2) = Method4698_A(P_0.Plat);
			Method4691_A(new Rect2(0f, 0f, 1000f, 620f), color);
			Method4700_A(P_0.Plat, new Vector2(500f, 190f), 130f);
			Method4694_A(P_0.WaitTitle, new Rect2(0f, 300f, 1000f, 50f), 34, Colors.White);
			Method4707_A(new Rect2(200f, 390f, 600f, 18f), P_0.WaitK, new Color(0f, 0f, 0f, 0.35f), color2);
			Method4694_A($"{Mathf.FloorToInt(P_0.WaitK * 100f)}%", new Rect2(0f, 420f, 1000f, 30f), 22, Colors.White, Type1419_p.FontBold);
			string text = ((P_0.WaitK < 0.35f) ? Type870_c.Method6855_b("Menyalin berkas") : ((P_0.WaitK < 0.75f) ? Type870_c.Method6855_b("Memasang fitur") : Type870_c.Method6855_b("Menyelesaikan")));
			Method4694_A(text + new string('.', 1 + (int)(field5555_d * 3f) % 3), new Rect2(0f, 460f, 1000f, 30f), 20, new Color(1f, 1f, 1f, 0.7f), Type1419_p.FontBold);
			break;
		}
		case SoftGame.WaitKind.OldSystem:
		{
			Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color("#3A6EA5"));
			(float, float, string, Color)[] array = new(float, float, string, Color)[4]
			{
				(70f, 90f, Type870_c.Method6855_b("SELAMAT! Anda pemenang ke-1.000.000"), new Color("#D8402F")),
				(420f, 60f, Type870_c.Method6855_b("PC Anda LAMBAT! Percepat sekarang"), new Color("#E8A91C")),
				(240f, 250f, Type870_c.Method6855_b("Diskon 99% hanya hari ini"), new Color("#8A57D6")),
				(560f, 330f, Type870_c.Method6855_b("Toolbar baru terpasang"), new Color("#2FA084"))
			};
			int a = 1 + (int)(P_0.WaitK * (float)array.Length);
			for (int j = 0; j < Mathf.Min(a, array.Length); j++)
			{
				Rect2 rect = new Rect2(array[j].Item1, array[j].Item2, 380f, 150f);
				Method4691_A(rect, field5561_b, 6, 2, field5558_A);
				Method4691_A(new Rect2(rect.Position, new Vector2(rect.Size.X, 30f)), array[j].Item4, 4);
				Method4693_A(array[j].Item3, rect.Position.X + 16f, rect.Position.Y + 50f, 348f, 22, field5558_A, Type1419_p.FontHeavy, -1, HorizontalAlignment.Left);
			}
			Method4691_A(new Rect2(0f, 550f, 1000f, 70f), new Color(0f, 0f, 0f, 0.72f));
			Method4694_A(Type870_c.Method6859_A("{0}: tombol boot terlewat. Menyalakan ulang ...", P_0.WaitTitle), new Rect2(0f, 550f, 1000f, 70f), 22, Colors.White, Type1419_p.FontBold);
			break;
		}
		case SoftGame.WaitKind.Setup:
			Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color("#0A2A8C"));
			Method4691_A(new Rect2(180f, 150f, 640f, 300f), new Color("#AEB6C2"), 0, 3, Colors.White);
			Method4694_A("SETUP BIOS", new Rect2(180f, 170f, 640f, 50f), 30, new Color("#0A2A8C"), mono);
			Method4694_A(P_0.WaitTitle, new Rect2(180f, 260f, 640f, 40f), 24, field5558_A, mono);
			Method4694_A(Type870_c.Method6855_b("Keluar tanpa menyimpan ..."), new Rect2(180f, 330f, 640f, 40f), 20, field5558_A, mono);
			break;
		default:
		{
			Color item = Method4698_A(P_0.Plat).Accent;
			Method4700_A(P_0.Plat, new Vector2(500f, 230f), 150f);
			Method4694_A(P_0.WaitTitle, new Rect2(0f, 350f, 1000f, 50f), 28, Colors.White);
			for (int i = 0; i < 5; i++)
			{
				DrawCircle(new Vector2(440f + (float)(i * 30), 440f), 6f, ((int)(field5555_d * 6f) % 5 == i) ? item : new Color(1f, 1f, 1f, 0.2f));
			}
			break;
		}
		}
	}

	private void Method4709_C(SoftGame P_0)
	{
		bool flag = P_0.State == SoftGame.Stage.Distro;
		SoftPlat[] offered = P_0.Offered;
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color("#10151E"));
		Method4692_A(flag ? "LINOX" : Type870_c.Method6855_b("PENGINSTAL SERBAGUNA"), 26f, 18f, 18, new Color("#7C8898"), Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(flag ? Type870_c.Method6855_b("Pilih distro yang dipasang") : Type870_c.Method6855_b("Pilih sistem yang dipasang"), 26f, 42f, 30, Colors.White, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		int num = offered.Length;
		float num2 = (flag ? 10f : 25f);
		float num3 = (960f - num2 * (float)(num - 1)) / (float)num;
		float num4 = 20f;
		float y = 98f;
		float height = 392f;
		int num5 = (flag ? 22 : 28);
		int num6 = (flag ? 17 : 19);
		int num7 = (flag ? 17 : 20);
		for (int i = 0; i < num; i++)
		{
			SoftPlat field5614_A = offered[i];
			Type1167_U type1167_U = Type1173_X.Method11281_A(field5614_A);
			Rect2 rect = new Rect2(num4 + (float)i * (num3 + num2), y, num3, height);
			bool flag2 = P_0.OsSel == field5614_A;
			bool flag3 = rect.HasPoint(Prop760_M);
			Method4691_A(rect, flag2 ? new Color("#263347") : (flag3 ? new Color("#202A39") : new Color("#19212D")), 12, flag2 ? 4 : 2, flag2 ? Type1419_p.field13943_E : new Color("#2E3A4C"));
			Method4700_A(field5614_A, new Vector2(rect.GetCenter().X, rect.Position.Y + 78f), flag ? 84 : 104);
			float num8 = rect.Position.Y + 150f;
			num8 += Method4693_A(type1167_U.Name, rect.Position.X + 10f, num8, num3 - 20f, num5, Colors.White, Type1419_p.FontHeavy, 2, HorizontalAlignment.Center) + 6f;
			Method4693_A(Type870_c.Method6855_b(type1167_U.Blurb), rect.Position.X + 12f, num8, num3 - 24f, num6, new Color("#A9B4C4"), Type1419_p.FontBold, 4, HorizontalAlignment.Center);
			float num9 = rect.End.Y - (float)(flag ? 62 : 96);
			Method4691_A(new Rect2(rect.Position.X + 14f, num9 - 10f, num3 - 28f, 2f), new Color("#2E3A4C"));
			Method4694_A(Type870_c.Method6859_A("RAM minimal {0} GB", type1167_U.Ram), new Rect2(rect.Position.X, num9, num3, 26f), num7, Colors.White, Type1419_p.FontBold);
			Method4694_A(Type870_c.Method6859_A("Disk {0} GB", type1167_U.Size), new Rect2(rect.Position.X, num9 + 26f, num3, 24f), num7 - 2, new Color("#A9B4C4"), Type1419_p.FontBold);
			if (!flag)
			{
				Method4694_A(type1167_U.License ? Type870_c.Method6859_A("Lisensi {0}", Type1077_y.Method10139_A(Type841_x.Sim?.Method12245_A("part_lisensi", false) ?? 0)) : Type870_c.Method6855_b("Gratis"), new Rect2(rect.Position.X, num9 + 54f, num3, 26f), num7, type1167_U.License ? field5567_e : new Color("#6CF08A"), Type1419_p.FontHeavy);
			}
			if (P_0.Diff.SoftSuggest && P_0.Method4553_A(field5614_A))
			{
				Rect2 rect2 = new Rect2(rect.End.X - 96f, rect.Position.Y + 10f, 86f, 28f);
				Method4691_A(rect2, field5565_d, 8);
				Method4694_A(Type870_c.Method6855_b("COCOK"), rect2, 16, Colors.White);
			}
			Method4689_A("os:" + field5614_A, rect, delegate
			{
				P_0.Method4559_a(field5614_A);
			});
		}
		float num10 = 512f;
		if (flag)
		{
			Method4695_A("os:back", new Rect2(20f, num10, 190f, 64f), Type870_c.Method6855_b("Kembali"), new Color("#2B3442"), field5563_c, P_0.Method4561_E);
		}
		Type1167_U type1167_U2 = Type1173_X.Method11281_A(P_0.OsSel);
		string text = ((type1167_U2 == null) ? Type870_c.Method6855_b("Pasang") : ((P_0.OsSel == SoftPlat.Pinguin && P_0.Diff.SoftDistro) ? Type870_c.Method6855_b("Pilih Distro") : (P_0.NeedsLicense ? Type870_c.Method6859_A("Beli Lisensi {0}", Type1077_y.Method10139_A(P_0.LicensePrice)) : Type870_c.Method6855_b("Pasang"))));
		if (type1167_U2 != null && type1167_U2.License)
		{
			Method4692_A(P_0.LicensePaid ? Type870_c.Method6855_b("Laptop ini sudah punya lisensi.") : ((P_0.LicenseStock > 0) ? Type870_c.Method6859_A("Lisensi di laci: {0}", P_0.LicenseStock) : Type870_c.Method6855_b("Lisensi di laci: habis. Dibeli kilat lewat kurir.")), flag ? 230 : 26, num10 + 20f, 19, (P_0.LicensePaid || P_0.LicenseStock > 0) ? new Color("#A9B4C4") : field5567_e, Type1419_p.FontBold, -1f, HorizontalAlignment.Left);
		}
		Method4695_A("os:ok", new Rect2(650f, num10, 330f, 64f), text, Type1419_p.field13943_E, field5558_A, P_0.Method4560_d, type1167_U2 != null, 24);
	}

	private void Method4710_c(SoftGame P_0)
	{
		(Color Bg, Color Accent) tuple = Method4698_A(P_0.Plat);
		Color item = tuple.Bg;
		Color item2 = tuple.Accent;
		Type1172_w job = P_0.Job;
		int softData = P_0.Diff.SoftData;
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), item);
		Rect2 rect = new Rect2(50f, 40f, 900f, 540f);
		Method4691_A(rect, field5561_b, 10);
		Method4692_A(Type870_c.Method6859_A("Di mana {0} dipasang?", P_0.Os.Name), 82f, 62f, 28, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(Type870_c.Method6855_b("Partisi yang dipilih akan diformat: semua isinya dihapus."), 82f, 100f, 18, field5559_a, null, -1f, HorizontalAlignment.Left);
		float[] array = new float[4] { 82f, 480f, 610f, 740f };
		float num = 146f;
		string[] array2 = new string[4]
		{
			Type870_c.Method6855_b("Partisi"),
			Type870_c.Method6855_b("Ukuran"),
			Type870_c.Method6855_b("Terpakai"),
			Type870_c.Method6855_b("Keterangan")
		};
		for (int i = 0; i < array2.Length; i++)
		{
			Method4692_A(array2[i], array[i], num, 16, field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		}
		Method4691_A(new Rect2(70f, num + 26f, 860f, 2f), field5560_B);
		for (int j = 0; j < job.Parts.Length; j++)
		{
			Type1170_v type1170_v = job.Parts[j];
			Rect2 rect2 = new Rect2(70f, 182 + j * 80, 860f, 70f);
			bool flag = P_0.PartSel == j;
			bool flag2 = rect2.HasPoint(Prop760_M);
			bool flag3 = type1170_v.Kind == 2 && softData == 0;
			Method4691_A(rect2, flag ? new Color("#D6E8FF") : (flag2 ? new Color("#F1F5FA") : field5561_b), 8, (!flag) ? 1 : 3, flag ? new Color("#2F7BE0") : field5560_B);
			string text = ((softData >= 2) ? Type870_c.Method6859_A("Disk 0 Partisi {0}", j + 1) : ((type1170_v.Kind == 0) ? Type870_c.Method6859_A("Partisi {0}: Pemulihan", j + 1) : ((type1170_v.Kind == 1) ? Type870_c.Method6859_A("Partisi {0}: Sistem (C:)", j + 1) : Type870_c.Method6859_A("Partisi {0}: Data (D:)", j + 1))));
			string text2 = ((type1170_v.Kind == 0) ? Type870_c.Method6855_b("Pemulihan") : ((softData >= 2) ? "NTFS" : (flag3 ? Type870_c.Method6855_b("TERKUNCI") : ((type1170_v.Kind == 1) ? Type870_c.Method6855_b("Sistem lama") : Type870_c.Method6855_b("Berkas pengguna")))));
			Color color = (flag3 ? field5559_a : field5558_A);
			float num2 = rect2.Position.Y + 22f;
			Method4692_A(text, array[0], num2, 21, color, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			Method4692_A($"{type1170_v.Gb} GB", array[1], num2, 21, color, null, -1f, HorizontalAlignment.Left);
			Method4692_A($"{type1170_v.UsedGb} GB", array[2], num2, 21, color, null, -1f, HorizontalAlignment.Left);
			Method4692_A(text2, array[3], num2, 19, flag3 ? field5566_E : field5559_a, flag3 ? Type1419_p.FontHeavy : Type1419_p.FontBold, -1f, HorizontalAlignment.Left);
			int field5617_A = j;
			Method4689_A("part:" + j, rect2, delegate
			{
				P_0.Method4564_B(field5617_A);
			});
		}
		Method4695_A("part:ok", new Rect2(530f, 500f, 400f, 62f), Type870_c.Method6855_b("Format & Pasang di Sini"), item2.Darkened(0.25f), Colors.White, P_0.Method4565_e, P_0.PartSel >= 0, 23);
		if (P_0.Warning)
		{
			field5550_A.Clear();
			Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color(0f, 0f, 0f, 0.55f));
			Rect2 rect3 = new Rect2(230f, 170f, 540f, 270f);
			Method4691_A(rect3, field5561_b, 10, 4, field5566_E);
			Method4692_A(Type870_c.Method6855_b("PERINGATAN"), rect3.Position.X + 30f, rect3.Position.Y + 22f, 28, field5566_E, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			Method4693_A(Type870_c.Method6855_b("Semua isi partisi ini akan dihapus dan tidak bisa dikembalikan. Lanjutkan?"), rect3.Position.X + 30f, rect3.Position.Y + 72f, 480f, 22, field5558_A, Type1419_p.FontBold, -1, HorizontalAlignment.Left);
			Method4695_A("warn:no", new Rect2(rect3.Position.X + 30f, rect3.End.Y - 82f, 230f, 60f), Type870_c.Method6855_b("Batal"), new Color("#2F7BE0"), Colors.White, delegate
			{
				P_0.Method4566_A(false);
			});
			Method4695_A("warn:yes", new Rect2(rect3.End.X - 260f, rect3.End.Y - 82f, 230f, 60f), Type870_c.Method6855_b("Ya, Hapus"), field5566_E, Colors.White, delegate
			{
				P_0.Method4566_A(true);
			});
		}
	}

	private void Method4711_D(SoftGame P_0)
	{
		Font mono = Type408_B.Mono;
		Type1172_w job = P_0.Job;
		Method4692_A("Arcus live  ::  root@arcus", 40f, 30f, 20, new Color("#7FE3F2"), mono, -1f, HorizontalAlignment.Left);
		float num = 76f;
		for (int i = 0; i < P_0.TermDone; i++)
		{
			Method4692_A("# " + Type1173_X.field11939_A[i].Cmd, 40f, num, 22, field5563_c, mono, -1f, HorizontalAlignment.Left);
			Method4692_A("OK", 620f, num, 22, new Color("#6CF08A"), mono, -1f, HorizontalAlignment.Left);
			num += 34f;
		}
		Method4692_A("# " + ((Mathf.PosMod(field5555_d, 1f) < 0.55f) ? "█" : " "), 40f, num, 22, field5563_c, mono, -1f, HorizontalAlignment.Left);
		Method4692_A(Type870_c.Method6855_b("Jalankan perintah berikut menurut urutannya:"), 40f, 330f, 20, field5564_D, Type1419_p.FontBold, -1f, HorizontalAlignment.Left);
		bool flag = P_0.TermWrongs >= 3;
		for (int j = 0; j < job.CommandOrder.Length; j++)
		{
			int num2 = job.CommandOrder[j];
			Rect2 rect = new Rect2(40f, 372 + j * 74, 920f, 62f);
			bool flag2 = num2 < P_0.TermDone;
			bool flag3 = flag && j == P_0.TermDueSlot;
			bool flag4 = rect.HasPoint(Prop760_M) && !flag2;
			Method4691_A(rect, flag2 ? new Color("#11161D") : (flag4 ? new Color("#26303D") : new Color("#1A222C")), 8, flag3 ? 4 : 2, flag3 ? Type1419_p.field13943_E : new Color("#2E3A4C"));
			Method4692_A(Type1173_X.field11939_A[num2].Cmd, rect.Position.X + 22f, rect.Position.Y + 16f, 24, flag2 ? field5564_D : Colors.White, mono, -1f, HorizontalAlignment.Left);
			Method4692_A(Type870_c.Method6855_b(Type1173_X.field11939_A[num2].What), rect.Position.X + 520f, rect.Position.Y + 19f, 19, flag2 ? field5564_D : new Color("#A9B4C4"), Type1419_p.FontBold, -1f, HorizontalAlignment.Left);
			int field5620_A = j;
			Method4689_A("cmd:" + j, rect, delegate
			{
				P_0.Method4568_b(field5620_A);
			});
		}
	}

	private void Method4712_d(SoftGame P_0)
	{
		Color item = Method4698_A(P_0.Plat).Bg;
		Type1172_w job = P_0.Job;
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), item);
		Method4691_A(new Rect2(30f, 30f, 940f, 572f), field5561_b, 10);
		Method4692_A(Type870_c.Method6855_b("Pengelola Perangkat"), 60f, 46f, 28, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(Type870_c.Method6855_b("PERANGKAT TANPA DRIVER"), 60f, 96f, 16, field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(P_0.Fast ? Type870_c.Method6855_b("DRIVER DI SSD") : Type870_c.Method6855_b("DRIVER DI FLASHDISK"), 520f, 96f, 16, field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		for (int i = 0; i < job.Devices.Count; i++)
		{
			Type1171_W type1171_W = job.Devices[i];
			Rect2 rect = new Rect2(60f, 126 + i * 92, 420f, 80f);
			bool flag = P_0.DevSel == i;
			bool flag2 = rect.HasPoint(Prop760_M) && !type1171_W.Done;
			Method4691_A(rect, type1171_W.Done ? new Color("#EAF7EE") : (flag ? new Color("#FFF3D0") : (flag2 ? new Color("#F1F5FA") : field5561_b)), 8, (!flag) ? 1 : 3, flag ? field5567_e : field5560_B);
			Method4697_A(new Vector2(rect.Position.X + 38f, rect.GetCenter().Y), 18f, type1171_W.Done ? 1 : 2);
			Method4692_A(Type870_c.Method6855_b(type1171_W.Kind), rect.Position.X + 72f, rect.Position.Y + 12f, 22, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			Method4692_A(type1171_W.Chip, rect.Position.X + 72f, rect.Position.Y + 42f, 19, field5559_a, null, -1f, HorizontalAlignment.Left);
			int field5623_A = i;
			Method4689_A("dev:" + i, rect, delegate
			{
				P_0.Method4571_C(field5623_A);
			});
		}
		for (int num = 0; num < job.Drivers.Length; num++)
		{
			Rect2 rect2 = new Rect2(520f, 126 + num * 50, 420f, 44f);
			bool flag3 = rect2.HasPoint(Prop760_M);
			Method4691_A(rect2, flag3 ? new Color("#E3EEFC") : new Color("#F4F7FB"), 6, 1, field5560_B);
			Method4692_A(Type870_c.Method6859_A("Driver {0}", job.Drivers[num]), rect2.Position.X + 16f, rect2.Position.Y + 10f, 19, field5558_A, null, -1f, HorizontalAlignment.Left);
			int field5625_A = num;
			Method4689_A("drv:" + num, rect2, delegate
			{
				P_0.Method4572_c(field5625_A);
			});
		}
	}

	private void Method4713_E(SoftGame P_0)
	{
		Type643_I type643_I = new Type643_I();
		type643_I.field5627_A = P_0;
		type643_I.field5631_A = this;
		var (color, color2) = Method4698_A(type643_I.field5627_A.Plat);
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), field5562_C);
		Method4691_A(new Rect2(0f, 0f, 1000f, 52f), color);
		Method4700_A(type643_I.field5627_A.Plat, new Vector2(34f, 26f), 30f);
		Method4692_A(Type870_c.Method6859_A("Toko Program  ·  {0}", type643_I.field5627_A.Os.Name), 64f, 12f, 22, Colors.White, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(type643_I.field5627_A.Fast ? Type870_c.Method6855_b("dari SSD Master") : Type870_c.Method6855_b("dari Flashdisk Installer"), 680f, 16f, 17, new Color(1f, 1f, 1f, 0.7f), Type1419_p.FontBold, 300f, HorizontalAlignment.Right);
		for (int i = 0; i < Type1173_X.field11936_A.Length; i++)
		{
			Type643_I field5633_A = type643_I;
			Type1168_u field5632_A = Type1173_X.field11936_A[i];
			Rect2 rect = new Rect2(20f + (float)(i % 4) * 243f, 60f + (float)(i / 4) * 107f, 231f, 100f);
			bool flag = field5633_A.field5627_A.Method4574_C(field5632_A.Id);
			bool flag2 = Type1173_X.Method11283_A(field5632_A, field5633_A.field5627_A.Plat);
			bool flag3 = rect.HasPoint(Prop760_M) && field5633_A.field5627_A.Wizard == null;
			Method4691_A(rect, flag ? new Color("#EAF7EE") : ((!flag2) ? new Color("#DDE2E9") : (flag3 ? new Color("#F4F9FF") : field5561_b)), 8, (!flag) ? 1 : 3, flag ? field5565_d : ((flag3 && flag2) ? new Color("#2F7BE0") : field5560_B));
			Method4701_A(field5632_A, new Rect2(rect.Position + new Vector2(10f, 10f), new Vector2(52f, 52f)));
			Color color3 = (flag2 ? field5558_A : field5559_a);
			Method4692_A(field5632_A.Name, rect.Position.X + 70f, rect.Position.Y + 6f, 21, color3, Type1419_p.FontHeavy, 155f, HorizontalAlignment.Left);
			Method4693_A(Type870_c.Method6855_b(field5632_A.Blurb), rect.Position.X + 70f, rect.Position.Y + 33f, 155f, 16, field5559_a, Type1419_p.FontBold, 2, HorizontalAlignment.Left);
			if (flag)
			{
				Method4692_A(Type870_c.Method6855_b("TERPASANG"), rect.Position.X + 10f, rect.End.Y - 26f, 16, field5565_d, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			}
			else if (!flag2)
			{
				Method4692_A(Type870_c.Method6855_b("tidak ada di sistem ini"), rect.Position.X + 10f, rect.End.Y - 25f, 15, field5566_E, Type1419_p.FontBold, -1f, HorizontalAlignment.Left);
			}
			else if (field5633_A.field5627_A.Diff.SoftNeeds == 0 && field5633_A.field5627_A.Method4575_A(field5632_A) && !field5633_A.field5627_A.Method4576_A(field5632_A.Need))
			{
				Rect2 rect2 = new Rect2(rect.Position.X + 8f, rect.End.Y - 30f, 92f, 24f);
				Method4691_A(rect2, Type1419_p.field13943_E, 6);
				Method4694_A(Type870_c.Method6855_b("DIMINTA"), rect2, 15, field5558_A);
			}
			Method4692_A($"{field5632_A.Size} GB", rect.End.X - 72f, rect.End.Y - 26f, 17, color3, Type1419_p.FontHeavy, 62f, HorizontalAlignment.Right);
			Method4689_A("app:" + field5632_A.Id, rect, delegate
			{
				field5633_A.field5627_A.Method4578_c(field5632_A.Id);
			});
		}
		Method4692_A(Type870_c.Method6855_b("Terpasang:"), 20f, 494f, 17, field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		type643_I.field5628_A = 124f;
		type643_I.field5629_a = 488f;
		type643_I.field5630_A = type643_I.field5627_A.Diff.SoftTraps < 2;
		foreach (string item in type643_I.field5627_A.Installed)
		{
			type643_I.Method4756_A(item, Type1173_X.Method11282_A(item).Name, false);
		}
		foreach (string item2 in type643_I.field5627_A.JunkInstalled)
		{
			type643_I.Method4756_A(item2, Type870_c.Method6855_b(item2), true);
		}
		if (type643_I.field5627_A.Installed.Count == 0 && type643_I.field5627_A.JunkInstalled.Count == 0)
		{
			Method4692_A(Type870_c.Method6855_b("belum ada"), type643_I.field5628_A, 494f, 17, field5559_a, null, -1f, HorizontalAlignment.Left);
		}
		float num = ((type643_I.field5627_A.FreeGb <= 0) ? 0f : Mathf.Clamp((float)type643_I.field5627_A.UsedGb / (float)type643_I.field5627_A.FreeGb, 0f, 1f));
		Method4692_A(Type870_c.Method6859_A("Disk terpakai: {0} dari {1} GB", type643_I.field5627_A.UsedGb, type643_I.field5627_A.FreeGb), 20f, 562f, 19, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4707_A(new Rect2(20f, 592f, 560f, 16f), num, field5560_B, (num > 0.9f) ? field5566_E : color2.Darkened(0.15f));
		Method4695_A("serah", new Rect2(640f, 562f, 340f, 50f), Type870_c.Method6855_b("Serahkan ke Pelanggan"), field5565_d, Colors.White, type643_I.field5627_A.Method4585_I, type643_I.field5627_A.Installed.Count > 0);
		if (type643_I.field5627_A.Wizard != null)
		{
			Method4714_A(type643_I.field5627_A, color);
		}
	}

	private void Method4714_A(SoftGame P_0, Color P_1)
	{
		Type1168_u type1168_u = Type1173_X.Method11282_A(P_0.Wizard);
		if (type1168_u == null)
		{
			return;
		}
		field5550_A.Clear();
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), new Color(0f, 0f, 0f, 0.5f));
		Rect2 rect = new Rect2(210f, 100f, 580f, 420f);
		Method4691_A(rect, field5561_b, 10, 2, field5558_A);
		Method4691_A(new Rect2(rect.Position, new Vector2(rect.Size.X, 46f)), P_1, 8);
		Method4692_A(Type870_c.Method6859_A("Pemasang {0}", type1168_u.Name), rect.Position.X + 20f, rect.Position.Y + 10f, 20, Colors.White, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4701_A(type1168_u, new Rect2(rect.Position + new Vector2(28f, 70f), new Vector2(72f, 72f)));
		Method4692_A(type1168_u.Name, rect.Position.X + 120f, rect.Position.Y + 70f, 26, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4692_A(Type870_c.Method6855_b(type1168_u.Blurb), rect.Position.X + 120f, rect.Position.Y + 104f, 19, field5559_a, null, -1f, HorizontalAlignment.Left);
		Method4692_A(Type870_c.Method6859_A("Butuh ruang {0} GB", type1168_u.Size), rect.Position.X + 120f, rect.Position.Y + 130f, 18, field5559_a, null, -1f, HorizontalAlignment.Left);
		float num = rect.Position.Y + 178f;
		int softTraps = P_0.Diff.SoftTraps;
		if (P_0.WizardTraps.Count > 0 && !P_0.WizardCustom)
		{
			Method4693_A(Type870_c.Method6855_b("Instal Cepat (disarankan): semua komponen dipasang."), rect.Position.X + 28f, num, 370f, 20, field5558_A, Type1419_p.FontBold, -1, HorizontalAlignment.Left);
			if (P_0.WizardK < 0f)
			{
				Method4695_A("wiz:custom", new Rect2(rect.End.X - 178f, num - 4f, 150f, 46f), Type870_c.Method6855_b("Kustom ..."), new Color("#E3E8EF"), field5558_A, P_0.Method4580_g, true, 19, Type1419_p.FontBold);
			}
		}
		else if (P_0.WizardTraps.Count > 0)
		{
			Method4692_A(Type870_c.Method6855_b("Komponen tambahan:"), rect.Position.X + 28f, num - 6f, 18, field5559_a, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			for (int i = 0; i < P_0.WizardTraps.Count; i++)
			{
				Rect2 rect2 = new Rect2(rect.Position.X + 24f, num + 22f + (float)(i * 50), rect.Size.X - 48f, 44f);
				bool flag = P_0.Method4521_A(i);
				bool flag2 = softTraps == 0 && flag;
				Method4691_A(rect2, rect2.HasPoint(Prop760_M) ? new Color("#F1F5FA") : field5561_b, 8, (!flag2) ? 1 : 3, flag2 ? field5566_E : field5560_B);
				Rect2 rect3 = new Rect2(rect2.Position.X + 10f, rect2.Position.Y + 9f, 26f, 26f);
				Method4691_A(rect3, flag ? new Color("#2F7BE0") : field5561_b, 5, 2, flag ? new Color("#2F7BE0") : field5559_a);
				if (flag)
				{
					DrawPolyline(new Vector2[3]
					{
						rect3.Position + new Vector2(6f, 13f),
						rect3.Position + new Vector2(11f, 19f),
						rect3.Position + new Vector2(20f, 7f)
					}, Colors.White, 3.5f, antialiased: true);
				}
				Method4692_A(Type870_c.Method6859_A("Pasang juga {0}", Type870_c.Method6855_b(P_0.WizardTraps[i])), rect2.Position.X + 48f, rect2.Position.Y + 9f, 20, field5558_A, Type1419_p.FontBold, rect2.Size.X - (float)(flag2 ? 160 : 60), HorizontalAlignment.Left);
				if (flag2)
				{
					Method4692_A(Type870_c.Method6855_b("JEBAKAN"), rect2.End.X - 104f, rect2.Position.Y + 11f, 17, field5566_E, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
				}
				int field5637_A = i;
				if (P_0.WizardK < 0f)
				{
					Method4689_A("wiz:trap" + i, rect2, delegate
					{
						P_0.Method4579_D(field5637_A);
					});
				}
			}
		}
		else
		{
			Method4692_A(Type870_c.Method6855_b("Tidak ada komponen tambahan."), rect.Position.X + 28f, num, 20, field5559_a, null, -1f, HorizontalAlignment.Left);
		}
		float num2 = rect.End.Y - 70f;
		if (P_0.WizardK >= 0f)
		{
			Method4692_A(Type870_c.Method6855_b("Memasang ..."), rect.Position.X + 28f, num2 - 6f, 18, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
			Method4707_A(new Rect2(rect.Position.X + 28f, num2 + 24f, rect.Size.X - 56f, 16f), P_0.WizardK, field5560_B, new Color("#2F7BE0"));
		}
		else
		{
			Method4695_A("wiz:cancel", new Rect2(rect.Position.X + 28f, num2, 170f, 50f), Type870_c.Method6855_b("Batal"), new Color("#E3E8EF"), field5558_A, P_0.Method4581_H, true, 20);
			Method4695_A("wiz:next", new Rect2(rect.End.X - 228f, num2, 200f, 50f), Type870_c.Method6855_b("Lanjut"), new Color("#2F7BE0"), Colors.White, P_0.Method4582_h);
		}
	}

	private void Method4715_e(SoftGame P_0)
	{
		Type648_k CS_0024_003C_003E8__locals6 = new Type648_k();
		CS_0024_003C_003E8__locals6.field5640_A = this;
		Color item = Method4698_A(P_0.Plat).Bg;
		Method4691_A(new Rect2(0f, 0f, 1000f, 620f), item.Lightened(0.08f));
		DrawColoredPolygon(new Vector2[4]
		{
			new Vector2(0f, 341f),
			new Vector2(1000f, 155f),
			new Vector2(1000f, 620f),
			new Vector2(0f, 620f)
		}, item.Darkened(0.12f));
		Method4691_A(new Rect2(0f, 580f, 1000f, 40f), new Color(0f, 0f, 0f, 0.55f));
		Method4700_A(P_0.Plat, new Vector2(26f, 600f), 26f);
		CS_0024_003C_003E8__locals6.field5639_A = 0;
		foreach (string item2 in P_0.Installed)
		{
			Type648_k field5643_A = CS_0024_003C_003E8__locals6;
			Type1168_u field5642_A = Type1173_X.Method11282_A(item2);
			field5643_A.Method4765_A(field5642_A.Name, delegate(Rect2 rect3)
			{
				field5643_A.field5640_A.Method4701_A(field5642_A, rect3);
			});
		}
		foreach (string item3 in P_0.JunkInstalled)
		{
			CS_0024_003C_003E8__locals6.Method4765_A(Type870_c.Method6855_b(item3), delegate(Rect2 rect3)
			{
				CS_0024_003C_003E8__locals6.field5640_A.Method4691_A(rect3, new Color("#8A93A1"), 10, 3, field5566_E);
				CS_0024_003C_003E8__locals6.field5640_A.Method4694_A("?", rect3, 40, Colors.White);
			});
		}
		Rect2 rect = new Rect2(510f, 30f, 460f, 530f);
		Method4691_A(rect, field5561_b, 12, 2, field5558_A);
		Method4692_A(Type870_c.Method6855_b("SERAH TERIMA"), rect.Position.X + 26f, rect.Position.Y + 18f, 26, field5558_A, Type1419_p.FontHeavy, -1f, HorizontalAlignment.Left);
		Method4691_A(new Rect2(rect.Position.X + 26f, rect.Position.Y + 58f, rect.Size.X - 52f, 2f), field5560_B);
		float num = rect.Position.Y + 76f;
		for (int num2 = 0; num2 < Mathf.Min(P_0.ResultsShown, P_0.Results.Count); num2++)
		{
			var (text, num3) = P_0.Results[num2];
			Method4697_A(new Vector2(rect.Position.X + 44f, num + 14f), 14f, num3);
			bool flag = P_0.Results.Count > 8;
			num += Mathf.Max(flag ? 28f : 34f, Method4693_A(text, rect.Position.X + 72f, num, rect.Size.X - 100f, flag ? 17 : 19, (num3 == 0) ? field5566_E : field5558_A, Type1419_p.FontBold, -1, HorizontalAlignment.Left)) + (flag ? 6f : 12f);
		}
		if (P_0.Verdict)
		{
			Rect2 rect2 = new Rect2(rect.Position.X + 26f, rect.End.Y - 78f, rect.Size.X - 52f, 56f);
			Method4691_A(rect2, MiniGame.Method5673_c(P_0.Final), 10);
			Method4694_A(Type870_c.Method6855_b(Type1207_C.Method11547_a(P_0.Final)), rect2, 26, Colors.White);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(27)
		{
			new MethodInfo(Type627_A.field5570_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type627_A.field5571_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type627_A.field5572_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type627_A.field5573_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5574_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5575_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "bg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "border", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "edge", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5576_D, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "f", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "al", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5577_d, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "f", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false),
				new PropertyInfo(Variant.Type.Int, "maxLines", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "al", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5578_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "f", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Font"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5579_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "rx", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "ry", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5580_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "mark", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5581_f, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5582_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5583_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type627_A.field5584_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5585_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5586_I, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5587_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5588_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "k", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "fill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5589_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5590_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5591_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5592_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5593_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5594_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type627_A.field5595_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Color, "bar", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type627_A.field5596_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type627_A.field5570_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5571_a && P_1.Count == 0)
		{
			Method4682_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5572_B && P_1.Count == 0)
		{
			Method4683_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5573_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5574_C && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5575_c && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method4690_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3])));
			return true;
		}
		if (method == Type627_A.field5576_D && P_1.Count == 8)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4692_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]), VariantUtils.ConvertTo<Font>(in P_1[5]), VariantUtils.ConvertTo<float>(in P_1[6]), VariantUtils.ConvertTo<HorizontalAlignment>(in P_1[7])));
			return true;
		}
		if (method == Type627_A.field5577_d && P_1.Count == 9)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method4693_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<Font>(in P_1[6]), VariantUtils.ConvertTo<int>(in P_1[7]), VariantUtils.ConvertTo<HorizontalAlignment>(in P_1[8])));
			return true;
		}
		if (method == Type627_A.field5578_E && P_1.Count == 5)
		{
			Method4694_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<Font>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5579_e && P_1.Count == 4)
		{
			Method4696_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5580_F && P_1.Count == 3)
		{
			Method4697_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5581_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method4699_a(VariantUtils.ConvertTo<SoftPlat>(in P_1[0])));
			return true;
		}
		if (method == Type627_A.field5582_G && P_1.Count == 3)
		{
			Method4700_A(VariantUtils.ConvertTo<SoftPlat>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5583_g && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5584_H && P_1.Count == 1)
		{
			Method4703_A(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5585_h && P_1.Count == 1)
		{
			Method4704_a(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5586_I && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method4705_A(VariantUtils.ConvertTo<SoftGame>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type627_A.field5587_i && P_1.Count == 1)
		{
			Method4706_B(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5588_J && P_1.Count == 4)
		{
			Method4707_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5589_j && P_1.Count == 1)
		{
			Method4708_b(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5590_K && P_1.Count == 1)
		{
			Method4709_C(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5591_k && P_1.Count == 1)
		{
			Method4710_c(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5592_L && P_1.Count == 1)
		{
			Method4711_D(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5593_l && P_1.Count == 1)
		{
			Method4712_d(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5594_M && P_1.Count == 1)
		{
			Method4713_E(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5595_m && P_1.Count == 2)
		{
			Method4714_A(VariantUtils.ConvertTo<SoftGame>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type627_A.field5596_N && P_1.Count == 1)
		{
			Method4715_e(VariantUtils.ConvertTo<SoftGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method4718_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type627_A.field5581_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Color>(Method4699_a(VariantUtils.ConvertTo<SoftPlat>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type627_A.field5570_A)
		{
			return true;
		}
		if (method == Type627_A.field5571_a)
		{
			return true;
		}
		if (method == Type627_A.field5572_B)
		{
			return true;
		}
		if (method == Type627_A.field5573_b)
		{
			return true;
		}
		if (method == Type627_A.field5574_C)
		{
			return true;
		}
		if (method == Type627_A.field5575_c)
		{
			return true;
		}
		if (method == Type627_A.field5576_D)
		{
			return true;
		}
		if (method == Type627_A.field5577_d)
		{
			return true;
		}
		if (method == Type627_A.field5578_E)
		{
			return true;
		}
		if (method == Type627_A.field5579_e)
		{
			return true;
		}
		if (method == Type627_A.field5580_F)
		{
			return true;
		}
		if (method == Type627_A.field5581_f)
		{
			return true;
		}
		if (method == Type627_A.field5582_G)
		{
			return true;
		}
		if (method == Type627_A.field5583_g)
		{
			return true;
		}
		if (method == Type627_A.field5584_H)
		{
			return true;
		}
		if (method == Type627_A.field5585_h)
		{
			return true;
		}
		if (method == Type627_A.field5586_I)
		{
			return true;
		}
		if (method == Type627_A.field5587_i)
		{
			return true;
		}
		if (method == Type627_A.field5588_J)
		{
			return true;
		}
		if (method == Type627_A.field5589_j)
		{
			return true;
		}
		if (method == Type627_A.field5590_K)
		{
			return true;
		}
		if (method == Type627_A.field5591_k)
		{
			return true;
		}
		if (method == Type627_A.field5592_L)
		{
			return true;
		}
		if (method == Type627_A.field5593_l)
		{
			return true;
		}
		if (method == Type627_A.field5594_M)
		{
			return true;
		}
		if (method == Type627_A.field5595_m)
		{
			return true;
		}
		if (method == Type627_A.field5596_N)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type628_a.field5599_B)
		{
			field5552_A = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == Type628_a.field5600_b)
		{
			field5553_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type628_a.field5601_C)
		{
			field5554_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type628_a.field5602_c)
		{
			field5555_d = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type628_a.field5603_D)
		{
			field5556_E = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type628_a.field5604_d)
		{
			field5557_e = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type628_a.field5605_E)
		{
			field5568_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type628_a.field5597_A)
		{
			value = VariantUtils.CreateFrom<Vector2>(Prop760_M);
			return true;
		}
		if (name == Type628_a.field5598_a)
		{
			value = VariantUtils.CreateFrom(in field5549_A);
			return true;
		}
		if (name == Type628_a.field5599_B)
		{
			value = VariantUtils.CreateFrom(in field5552_A);
			return true;
		}
		if (name == Type628_a.field5600_b)
		{
			value = VariantUtils.CreateFrom(in field5553_a);
			return true;
		}
		if (name == Type628_a.field5601_C)
		{
			value = VariantUtils.CreateFrom(in field5554_B);
			return true;
		}
		if (name == Type628_a.field5602_c)
		{
			value = VariantUtils.CreateFrom(in field5555_d);
			return true;
		}
		if (name == Type628_a.field5603_D)
		{
			value = VariantUtils.CreateFrom(in field5556_E);
			return true;
		}
		if (name == Type628_a.field5604_d)
		{
			value = VariantUtils.CreateFrom(in field5557_e);
			return true;
		}
		if (name == Type628_a.field5605_E)
		{
			value = VariantUtils.CreateFrom(in field5568_F);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type628_a.field5598_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type628_a.field5599_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type628_a.field5600_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type628_a.field5601_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type628_a.field5602_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type628_a.field5603_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type628_a.field5604_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type628_a.field5605_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type628_a.field5597_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type628_a.field5599_B, Variant.From(in field5552_A));
		P_0.AddProperty(Type628_a.field5600_b, Variant.From(in field5553_a));
		P_0.AddProperty(Type628_a.field5601_C, Variant.From(in field5554_B));
		P_0.AddProperty(Type628_a.field5602_c, Variant.From(in field5555_d));
		P_0.AddProperty(Type628_a.field5603_D, Variant.From(in field5556_E));
		P_0.AddProperty(Type628_a.field5604_d, Variant.From(in field5557_e));
		P_0.AddProperty(Type628_a.field5605_E, Variant.From(in field5568_F));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type628_a.field5599_B, out var value))
		{
			field5552_A = value.As<Texture2D>();
		}
		if (P_0.TryGetProperty(Type628_a.field5600_b, out var value2))
		{
			field5553_a = value2.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type628_a.field5601_C, out var value3))
		{
			field5554_B = value3.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type628_a.field5602_c, out var value4))
		{
			field5555_d = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type628_a.field5603_D, out var value5))
		{
			field5556_E = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type628_a.field5604_d, out var value6))
		{
			field5557_e = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type628_a.field5605_E, out var value7))
		{
			field5568_F = value7.As<float>();
		}
	}

	[CompilerGenerated]
	private static Vector2 Method4726_A(float P_0, float P_1, ref Type631_C P_2)
	{
		return new Vector2(P_0, P_1 - (P_0 - P_2.field5609_A.X) * 0.14f);
	}
}
