using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_D;

public static class Type2049_R
{

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2053_b
	{
		public Rect2 field17286_A;
	}

	public static readonly Color field17273_A = new Color("#BE8E5C");

	public static readonly Color field17274_a = new Color("#A87948");

	public static readonly Color field17275_B = new Color("#6E4427");

	public static readonly Color field17276_b = new Color("#8C5B36");

	public static readonly Color field17277_C = new Color("#4E2E19");

	public static readonly Color field17278_c = new Color("#FFFDF4");

	private static readonly Regex field17279_A = new Regex("\\[([^\\[\\]]{1,16})\\]", RegexOptions.Compiled);

	public static CultureInfo Culture
	{
		get
		{
			if (!Type870_c.English)
			{
				return CultureInfo.GetCultureInfo("id-ID");
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public static bool Method17842_A(string P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return ResourceLoader.Exists(P_0);
		}
		return false;
	}

	public static Type1279_k Method17843_A(Type863_A P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || P_0 == null)
		{
			return null;
		}
		foreach (Type1279_k visit in sim.Visits)
		{
			if (visit.Ticket == P_0)
			{
				return visit;
			}
		}
		return null;
	}

	public static bool Method17844_a(Type863_A P_0)
	{
		Type867_b state = Type841_x.State;
		if (state == null || P_0 == null)
		{
			return false;
		}
		if (state.Day <= P_0.DueDay)
		{
			if (state.Day == P_0.DueDay)
			{
				return state.Minute > P_0.DueMinute + 30f;
			}
			return false;
		}
		return true;
	}

	public static string Method17845_B(Type863_A P_0)
	{
		Type867_b state = Type841_x.State;
		if (state == null || P_0 == null)
		{
			return "";
		}
		if (P_0.DueDay == state.Day + 1)
		{
			return Type870_c.Method6859_A("Besok {0}", Type1077_y.Method10143_A(P_0.DueMinute));
		}
		if (P_0.DueDay > state.Day)
		{
			return Type870_c.Method6859_A("Hari {0}, {1}", P_0.DueDay, Type1077_y.Method10143_A(P_0.DueMinute));
		}
		if (P_0.DueDay < state.Day)
		{
			return Type870_c.Method6855_b("Janji kemarin");
		}
		return Type870_c.Method6859_A("Jam {0}", Type1077_y.Method10143_A(P_0.DueMinute));
	}

	public static Type1472_V.Kind Method17846_A(float P_0)
	{
		if (!(P_0 >= 0.72f))
		{
			if (!(P_0 >= 0.42f))
			{
				return Type1472_V.Kind.FaceAngry;
			}
			return Type1472_V.Kind.FaceMeh;
		}
		return Type1472_V.Kind.FaceHappy;
	}

	public static string Method17847_a(float P_0)
	{
		if (!(P_0 >= 0.995f))
		{
			if (!(P_0 >= 0.72f))
			{
				if (!(P_0 >= 0.42f))
				{
					return Type870_c.Method6855_b("Bisa-bisa kabur");
				}
				return Type870_c.Method6855_b("Mungkin menawar");
			}
			return Type870_c.Method6855_b("Sepertinya mau");
		}
		return Type870_c.Method6855_b("Pasti setuju");
	}

	public static Color Method17848_A(PriceTier P_0)
	{
		return P_0 switch
		{
			PriceTier.Murah => Type1419_p.field13945_F, 
			PriceTier.Wajar => Type1419_p.field13943_E, 
			_ => Type1419_p.field13950_h, 
		};
	}

	public static Color Method17849_B(float P_0)
	{
		if (!(P_0 >= 0.78f))
		{
			if (!(P_0 >= 0.55f))
			{
				if (!(P_0 >= 0.35f))
				{
					return Type1419_p.field13948_g;
				}
				return Type1419_p.field13950_h;
			}
			return Type1419_p.field13944_e;
		}
		return Type1419_p.field13946_f;
	}

	public static Type1472_V.Kind Method17850_A(Type1095_e P_0)
	{
		switch (P_0?.Id)
		{
		case "plant":
			return Type1472_V.Kind.Heart;
		case "notice":
			return Type1472_V.Kind.List;
		case "chairs2":
			return Type1472_V.Kind.Person;
		case "kipas":
			return Type1472_V.Kind.Gear;
		case "lampu":
			return Type1472_V.Kind.Bolt;
		case "komputer":
		case "transaksi":
			return Type1472_V.Kind.Monitor;
		case "rak2":
			return Type1472_V.Kind.Box;
		case "neon":
			return Type1472_V.Kind.Star;
		case "ac":
			return Type1472_V.Kind.Home;
		case "staff_kasir":
			return Type1472_V.Kind.Person;
		case "staff_teknisi_hp":
		case "staff_teknisi_tv":
		case "staff_asisten":
			return Type1472_V.Kind.Wrench;
		case "garansi":
			return Type1472_V.Kind.Check;
		case "promo":
			return Type1472_V.Kind.Bell;
		default:
			return (P_0 != null && P_0.Category == UpgradeCategory.Staf) ? Type1472_V.Kind.Person : Type1472_V.Kind.ArrowUp;
		}
	}

	public static string Method17851_A(string P_0, Color? P_1 = null)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "";
		}
		string field17280_A = (P_1 ?? Type1419_p.field13943_E).ToHtml(includeAlpha: false);
		return field17279_A.Replace(P_0, (Match match) => $"[color=#{field17280_A}][lb]{match.Groups[1].Value}[rb][/color]");
	}

	public static A Method17852_A<A>(A P_0, float P_1, float P_2, float P_3, float P_4, int P_5 = 1, int P_6 = 1) where A : Control
	{
		float anchorLeft = (P_0.AnchorRight = P_1);
		P_0.AnchorLeft = anchorLeft;
		anchorLeft = (P_0.AnchorBottom = P_2);
		P_0.AnchorTop = anchorLeft;
		P_0.GrowHorizontal = (Control.GrowDirection)((P_5 < 0) ? 0 : ((P_5 == 0) ? 2 : 1));
		P_0.GrowVertical = (Control.GrowDirection)((P_6 < 0) ? 0 : ((P_6 == 0) ? 2 : 1));
		anchorLeft = (P_0.OffsetRight = P_3);
		P_0.OffsetLeft = anchorLeft;
		anchorLeft = (P_0.OffsetBottom = P_4);
		P_0.OffsetTop = anchorLeft;
		return P_0;
	}

	public static A Method17853_A<A>(A P_0, bool P_1 = true, bool P_2 = false) where A : Control
	{
		if (P_1)
		{
			P_0.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		}
		if (P_2)
		{
			P_0.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
		}
		return P_0;
	}

	public static A Method17854_a<A>(A P_0, bool P_1 = true, bool P_2 = true) where A : Control
	{
		if (P_1)
		{
			P_0.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
		}
		if (P_2)
		{
			P_0.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		}
		return P_0;
	}

	public static PanelContainer Method17855_A(string P_0, Color P_1, Color? P_2 = null, int P_3 = 18, Type1472_V.Kind P_4 = Type1472_V.Kind.None, bool P_5 = false)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(P_1, P_3);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = Mathf.Round((float)P_3 * 0.62f));
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = Mathf.Round((float)P_3 * 0.12f);
		styleBoxFlat.ContentMarginBottom = Mathf.Round((float)P_3 * 0.2f);
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(6);
		hBoxContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
		if (P_4 != Type1472_V.Kind.None)
		{
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = P_4,
				field14190_A = (P_2 ?? Type1419_p.field13956_k),
				field14191_A = (float)P_3 * 0.95f,
				SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
		Label label = Type1419_p.Method14071_A(P_0, P_3, P_2 ?? Type1419_p.field13956_k, !P_5, HorizontalAlignment.Left, P_5);
		label.Name = "Text";
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		obj.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		obj.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
		obj.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		return obj;
	}

	public static void Method17856_A(PanelContainer P_0, string P_1, Color P_2, Color? P_3 = null)
	{
		if (P_0 == null)
		{
			return;
		}
		if (P_0.GetThemeStylebox("panel") is StyleBoxFlat styleBoxFlat)
		{
			styleBoxFlat.BgColor = P_2;
		}
		Label label = P_0.Method10162_A<Label>("Text");
		if (label != null)
		{
			label.Text = P_1;
			if (P_3.HasValue)
			{
				label.AddThemeColorOverride("font_color", P_3.Value);
			}
		}
	}

	public static HBoxContainer Method17857_A(string P_0, string P_1, int P_2 = 24, Color? P_3 = null, bool P_4 = false, bool P_5 = false)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, P_2, P_5 ? Type1419_p.field13939_C : Type1419_p.field13940_c, P_5, HorizontalAlignment.Left), forceReadableName: false, Node.InternalMode.Disabled);
		if (P_4)
		{
			hBoxContainer.AddChild(new Type2054_r
			{
				SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
				CustomMinimumSize = new Vector2(20f, P_2)
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, Node.InternalMode.Disabled);
		}
		Label label = Type1419_p.Method14071_A(P_1, P_2, P_3 ?? Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.Name = "Value";
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		return hBoxContainer;
	}

	public static Tween Method17858_A(Label P_0, double P_1, double P_2, float P_3, Func<long, string> P_4, float P_5 = 0f)
	{
		P_0.Text = P_4((long)Math.Round(P_1));
		Tween tween = P_0.CreateTween();
		if (P_5 > 0f)
		{
			tween.TweenInterval(P_5);
		}
		tween.TweenMethod(Callable.From(delegate(double a)
		{
			P_0.Text = P_4((long)Math.Round(a));
		}), P_1, P_2, Mathf.Max(0.01f, P_3)).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenCallback(Callable.From(() => P_0.Text = P_4((long)Math.Round(P_2))));
		return tween;
	}

	public static Label Method17859_A(Control P_0, Vector2 P_1, string P_2, Color P_3, int P_4 = 28, Vector2? P_5 = null, float P_6 = 1.5f, bool P_7 = false, bool P_8 = false, bool P_9 = false)
	{
		Label label = Type1419_p.Method14072_A(P_2, P_4, P_3, true, P_9 ? 4 : 8);
		label.HorizontalAlignment = (HorizontalAlignment)(P_7 ? 2 : (P_8 ? 1 : 0));
		if (P_9)
		{
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13953_J, 0.86f), 12);
			float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
			styleBoxFlat.ContentMarginLeft = contentMarginLeft;
			styleBoxFlat.ContentMarginTop = 2f;
			styleBoxFlat.ContentMarginBottom = 4f;
			label.AddThemeStyleboxOverride("normal", styleBoxFlat);
		}
		P_0.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		label.ResetSize();
		Vector2 minimumSize = label.GetMinimumSize();
		Font themeFont = label.GetThemeFont("font");
		if (themeFont != null)
		{
			float num2 = themeFont.GetStringSize(P_2, HorizontalAlignment.Left, -1f, label.GetThemeFontSize("font_size"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + (P_9 ? 28f : 0f) + (float)label.GetThemeConstant("outline_size");
			if (num2 > minimumSize.X)
			{
				minimumSize.X = num2;
				label.Size = new Vector2(num2, label.Size.Y);
			}
		}
		label.Position = (P_7 ? (P_1 - new Vector2(minimumSize.X, minimumSize.Y * 0.5f)) : (P_8 ? (P_1 - minimumSize * 0.5f) : (P_1 - new Vector2(0f, minimumSize.Y * 0.5f))));
		float x = label.GetViewportRect().Size.X;
		if (x > minimumSize.X + 24f)
		{
			Vector2 globalPosition = label.GlobalPosition;
			label.GlobalPosition = new Vector2(Mathf.Clamp(globalPosition.X, 12f, x - minimumSize.X - 12f), globalPosition.Y);
		}
		label.PivotOffset = minimumSize / 2f;
		label.Scale = new Vector2(0.6f, 0.6f);
		Vector2 vector = P_5 ?? new Vector2(0f, -46f);
		Tween tween = label.CreateTween().SetParallel();
		tween.TweenProperty(label, "scale", Vector2.One, 0.2199999988079071).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(label, "position", label.Position + vector, P_6).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(label, "modulate:a", 0f, P_6 * 0.4f).SetDelay(P_6 * 0.6f);
		tween.Chain().TweenCallback(Callable.From(label.QueueFree));
		return label;
	}

	public static void Method17860_A(Control P_0, float P_1 = 0f, float P_2 = 0.26f)
	{
		if (P_0 != null)
		{
			P_0.Modulate = new Color(P_0.Modulate, 0f);
			Tween tween = P_0.CreateTween();
			tween.TweenInterval(Mathf.Max(0.001f, P_1));
			tween.TweenProperty(P_0, "modulate:a", 1f, P_2).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
		}
	}

	public static Vector2 Method17861_A(Node P_0, Vector2 P_1)
	{
		Viewport viewport = P_0?.GetViewport();
		if (viewport == null)
		{
			return P_1;
		}
		return viewport.GetFinalTransform().AffineInverse() * P_1;
	}

	public static Vector2? Method17862_A(Node P_0, Vector3 P_1)
	{
		try
		{
			ShopScene shop = Type841_x.Shop;
			if (shop == null || !GodotObject.IsInstanceValid(shop) || shop.Camera == null || !shop.Active)
			{
				return null;
			}
			return shop.Method18765_A(P_1);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static RichTextLabel Method17863_A(string P_0, int P_1 = 26, Color? P_2 = null, int P_3 = 8)
	{
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(P_0, P_1, P_2 ?? Type1419_p.field13956_k);
		richTextLabel.AddThemeFontOverride("normal_font", Type1419_p.FontBold);
		richTextLabel.AddThemeConstantOverride("outline_size", P_3);
		richTextLabel.AddThemeColorOverride("font_outline_color", new Color(0.08f, 0.08f, 0.1f, 0.92f));
		richTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		return richTextLabel;
	}

	public static Label Method17864_A(string P_0, int P_1 = 20, Color? P_2 = null)
	{
		Label label = Type1419_p.Method14071_A(P_0.ToUpperInvariant(), P_1, P_2 ?? Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeConstantOverride("outline_size", 0);
		return label;
	}

	public static string Method17865_a(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return "?";
		}
		string[] array = P_0.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		return ((array.Length > 1) ? array[^1] : array[0]).Substring(0, 1).ToUpperInvariant();
	}

	public static string Method17867_A(float P_0, string P_1 = "0.0")
	{
		return ((P_0 >= 0f) ? "+" : "-") + Mathf.Abs(P_0).ToString(P_1, Culture);
	}

	public static string Method17868_a(float P_0, string P_1 = "0.0")
	{
		return P_0.ToString(P_1, Culture);
	}

	public static int Method17869_A(Type1091_D P_0, int P_1)
	{
		if (P_0 != null)
		{
			return Mathf.Max(1, Mathf.CeilToInt((float)P_1 / (float)Mathf.Max(1, P_0.PackQty)));
		}
		return 0;
	}

	public static void Method17870_A(Node P_0, float P_1, Action P_2)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree())
		{
			return;
		}
		Tween tween = P_0.CreateTween();
		tween.TweenInterval(Mathf.Max(0.001f, P_1));
		tween.TweenCallback(Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(P_0))
			{
				P_2();
			}
		}));
	}

	public static void Method17871_A(CanvasItem P_0, Rect2 P_1, Color P_2, Color P_3)
	{
		Type2053_b type2053_b = default(Type2053_b);
		type2053_b.field17286_A = P_1;
		float num = Mathf.Min(type2053_b.field17286_A.Size.X, type2053_b.field17286_A.Size.Y);
		float width = Mathf.Max(2.5f, num * 0.085f);
		P_0.DrawPolyline(new Vector2[4]
		{
			Method17874_A(0.16f, 0.96f, ref type2053_b),
			Method17874_A(0.16f, 0.06f, ref type2053_b),
			Method17874_A(0.84f, 0.06f, ref type2053_b),
			Method17874_A(0.84f, 0.96f, ref type2053_b)
		}, P_2, width, antialiased: true);
		P_0.DrawLine(Method17874_A(0.04f, 0.96f, ref type2053_b), Method17874_A(0.96f, 0.96f, ref type2053_b), P_2, width, antialiased: true);
		P_0.DrawColoredPolygon(new Vector2[4]
		{
			Method17874_A(0.16f, 0.06f, ref type2053_b),
			Method17874_A(0.62f, 0.2f, ref type2053_b),
			Method17874_A(0.62f, 1.04f, ref type2053_b),
			Method17874_A(0.16f, 0.96f, ref type2053_b)
		}, P_2);
		P_0.DrawCircle(Method17874_A(0.5f, 0.6f, ref type2053_b), Mathf.Max(2f, num * 0.055f), P_3);
	}

	public static Control Method17872_A(float P_0 = 12f, Color? P_1 = null)
	{
		return new Type2114_x
		{
			CustomMinimumSize = new Vector2(0f, P_0),
			field17503_A = (P_1 ?? new Color(Type1419_p.field13939_C, 0.35f))
		};
	}

	[CompilerGenerated]
	private static Vector2 Method17874_A(float P_0, float P_1, ref Type2053_b P_2)
	{
		return P_2.field17286_A.Position + new Vector2(P_0 * P_2.field17286_A.Size.X, P_1 * P_2.field17286_A.Size.Y);
	}
}
