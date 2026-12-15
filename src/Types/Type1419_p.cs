using System;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;
using Recovered_B;
using Recovered_D;
using Recovered_b;
using Recovered_k;
using ServisJaya;

namespace Recovered_c;

public static class Type1419_p
{
	public const float GameplayScale = .60f;
	public const float GameplayButtonScale = .50f;

	public static readonly Color field13935_A = new Color("#F3E8C6");

	public static readonly Color field13936_a = new Color("#FBF3DA");

	public static readonly Color field13937_B = new Color("#E3D4A6");

	public static readonly Color field13938_b = new Color("#C9B784");

	public static readonly Color field13939_C = new Color("#1F1D1A");

	public static readonly Color field13940_c = new Color("#5E5648");

	public static readonly Color field13941_D = new Color("#9A8F78");

	public static readonly Color field13942_d = new Color(0.93f, 0.78f, 0.42f, 0.82f);

	public static readonly Color field13943_E = new Color("#F7C531");

	public static readonly Color field13944_e = new Color("#D49F12");

	public static readonly Color field13945_F = new Color("#3FBF5F");

	public static readonly Color field13946_f = new Color("#2A8C45");

	public static readonly Color field13947_G = new Color("#DB3B30");

	public static readonly Color field13948_g = new Color("#A3261E");

	public static readonly Color field13949_H = new Color("#3F7FD9");

	public static readonly Color field13950_h = new Color("#EE8F2B");

	public static readonly Color field13951_I = new Color("#2B3547");

	public static readonly Color field13952_i = new Color("#40506A");

	public static readonly Color field13953_J = new Color("#1C2331");

	public static readonly Color field13954_j = new Color(0.13f, 0.145f, 0.17f, 0.9f);

	public static readonly Color field13955_K = new Color("#FFFFFF");

	public static readonly Color field13956_k = new Color("#FFF6DC");

	public static readonly Color field13957_L = new Color(0.05f, 0.055f, 0.08f, 0.62f);

	private static Font field13958_A;

	private static Font field13959_a;

	private static Font field13960_B;

	private static bool field13961_A;

	private const string field13962_A = "res://assets/fonts/Archivo-Variable.ttf";

	private static Theme field13963_A;

	public const float field13964_A = 22f;

	public static Font FontRegular
	{
		get
		{
			Method14056_A();
			return field13958_A;
		}
	}

	public static Font FontBold
	{
		get
		{
			Method14056_A();
			return field13959_a;
		}
	}

	public static Font FontHeavy
	{
		get
		{
			Method14056_A();
			return field13960_B;
		}
	}

	public static Theme Theme
	{
		get
		{
			if (field13963_A != null)
			{
				return field13963_A;
			}
			Theme theme = new Theme
			{
				DefaultFont = FontRegular,
				DefaultFontSize = 26
			};
			theme.SetColor("font_color", "Label", field13939_C);
			theme.SetFont("font", "Label", FontRegular);
			theme.SetColor("default_color", "RichTextLabel", field13939_C);
			theme.SetFont("normal_font", "RichTextLabel", FontRegular);
			theme.SetFont("bold_font", "RichTextLabel", FontBold);
			theme.SetFontSize("normal_font_size", "RichTextLabel", 26);
			theme.SetFontSize("bold_font_size", "RichTextLabel", 26);
			Method14064_A(theme, "Button", BtnStyle.Cream, 28);
			theme.SetStylebox("panel", "TooltipPanel", Method14062_A(field13953_J, 8, 0, null, 0, 10f));
			theme.SetColor("font_color", "TooltipLabel", field13956_k);
			theme.SetFont("font", "TooltipLabel", FontRegular);
			theme.SetFontSize("font_size", "TooltipLabel", 22);
			StyleBoxFlat styleBoxFlat = new StyleBoxFlat
			{
				BgColor = field13943_E
			};
			styleBoxFlat.SetCornerRadiusAll(8);
			float contentMarginTop = (styleBoxFlat.ContentMarginBottom = 5f);
			styleBoxFlat.ContentMarginTop = contentMarginTop;
			StyleBoxFlat styleBoxFlat2 = new StyleBoxFlat
			{
				BgColor = field13938_b
			};
			styleBoxFlat2.SetCornerRadiusAll(8);
			contentMarginTop = (styleBoxFlat2.ContentMarginBottom = 5f);
			styleBoxFlat2.ContentMarginTop = contentMarginTop;
			theme.SetStylebox("slider", "HSlider", styleBoxFlat2);
			theme.SetStylebox("grabber_area", "HSlider", styleBoxFlat);
			theme.SetStylebox("grabber_area_highlight", "HSlider", styleBoxFlat);
			string[] array = new string[2] { "VScrollBar", "HScrollBar" };
			foreach (string text in array)
			{
				StyleBoxFlat styleBoxFlat3 = new StyleBoxFlat
				{
					BgColor = new Color(0f, 0f, 0f, 0.08f)
				};
				styleBoxFlat3.SetCornerRadiusAll(6);
				contentMarginTop = (styleBoxFlat3.ContentMarginRight = 5f);
				styleBoxFlat3.ContentMarginLeft = contentMarginTop;
				contentMarginTop = (styleBoxFlat3.ContentMarginBottom = 5f);
				styleBoxFlat3.ContentMarginTop = contentMarginTop;
				StyleBoxFlat styleBoxFlat4 = new StyleBoxFlat
				{
					BgColor = field13941_D
				};
				styleBoxFlat4.SetCornerRadiusAll(6);
				theme.SetStylebox("scroll", text, styleBoxFlat3);
				theme.SetStylebox("grabber", text, styleBoxFlat4);
				theme.SetStylebox("grabber_highlight", text, styleBoxFlat4);
				theme.SetStylebox("grabber_pressed", text, styleBoxFlat4);
			}
			StyleBoxFlat texture = Method14062_A(field13936_a, 8, 2, field13938_b, 0, 10f);
			theme.SetStylebox("normal", "LineEdit", texture);
			theme.SetStylebox("focus", "LineEdit", Method14062_A(field13936_a, 8, 2, field13943_E, 0, 10f));
			theme.SetColor("font_color", "LineEdit", field13939_C);
			StyleBoxLine texture2 = new StyleBoxLine
			{
				Color = new Color(field13939_C, 0.25f),
				Thickness = 2
			};
			theme.SetStylebox("separator", "HSeparator", texture2);
			theme.SetConstant("separation", "HSeparator", 14);
			theme.SetStylebox("panel", "PanelContainer", new StyleBoxEmpty());
			theme.SetStylebox("panel", "ScrollContainer", new StyleBoxEmpty());
			theme.SetStylebox("focus", "ScrollContainer", new StyleBoxEmpty());
			theme.SetColor("font_color", "CheckBox", field13939_C);
			theme.SetColor("font_hover_color", "CheckBox", field13939_C);
			theme.SetColor("font_pressed_color", "CheckBox", field13939_C);
			theme.SetStylebox("focus", "CheckBox", new StyleBoxEmpty());
			field13963_A = theme;
			return theme;
		}
	}

	public static int ButtonTouchPad
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 0;
			}
			return 6;
		}
	}

	public static float FingerSize => 7.5f * Type976_p.CanvasPerMm;

	private static void Method14056_A()
	{
		if (field13961_A)
		{
			return;
		}
		field13961_A = true;
		FontFile fontFile = null;
		try
		{
			if ((Type976_p.PhoneBuild || !FileAccess.FileExists("C:/Windows/Fonts/bahnschrift.ttf")) && ResourceLoader.Exists("res://assets/fonts/Archivo-Variable.ttf"))
			{
				FontFile fontFile2 = GD.Load<FontFile>("res://assets/fonts/Archivo-Variable.ttf");
				if (fontFile2 != null)
				{
					field13958_A = Method14057_A(fontFile2, 430, 73);
					field13959_a = Method14057_A(fontFile2, 640, 71);
					field13960_B = Method14057_A(fontFile2, 720, 67);
					Font[] array = new Font[3] { field13958_A, field13959_a, field13960_B };
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] is FontVariation fontVariation)
						{
							fontVariation.SetSpacing(TextServer.SpacingType.Space, 1);
						}
					}
					return;
				}
			}
			if (FileAccess.FileExists("C:/Windows/Fonts/bahnschrift.ttf"))
			{
				FontFile fontFile3 = new FontFile();
				if (fontFile3.LoadDynamicFont("C:/Windows/Fonts/bahnschrift.ttf") == Error.Ok)
				{
					fontFile3.Antialiasing = TextServer.FontAntialiasing.Gray;
					fontFile3.Hinting = TextServer.Hinting.Light;
					fontFile3.SubpixelPositioning = TextServer.SubpixelPositioning.Auto;
					fontFile3.MultichannelSignedDistanceField = false;
					fontFile3.GenerateMipmaps = true;
					fontFile = fontFile3;
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[UiKit] font load failed: " + ex.Message);
		}
		if (fontFile != null)
		{
			field13958_A = Method14057_A(fontFile, 420, 84);
			field13959_a = Method14057_A(fontFile, 650, 82);
			field13960_B = Method14057_A(fontFile, 700, 78);
			return;
		}
		string[] fontNames = new string[5] { "Bahnschrift", "Roboto Condensed", "Arial Narrow", "Segoe UI", "Arial" };
		field13958_A = new SystemFont
		{
			FontNames = fontNames,
			FontWeight = 400,
			FontStretch = 85
		};
		field13959_a = new SystemFont
		{
			FontNames = fontNames,
			FontWeight = 650,
			FontStretch = 85
		};
		field13960_B = new SystemFont
		{
			FontNames = fontNames,
			FontWeight = 800,
			FontStretch = 80
		};
	}

	private static Font Method14057_A(Font P_0, int P_1, int P_2)
	{
		TextServer primaryInterface = TextServerManager.GetPrimaryInterface();
		return new FontVariation
		{
			BaseFont = P_0,
			VariationOpentype = new Dictionary
			{
				{
					primaryInterface.NameToTag("wght"),
					P_1
				},
				{
					primaryInterface.NameToTag("wdth"),
					P_2
				}
			}
		};
	}

	public static StyleBoxFlat Method14062_A(Color P_0, int P_1 = 14, int P_2 = 0, Color? P_3 = null, int P_4 = 0, float P_5 = 0f, int P_6 = -1)
	{
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat
		{
			BgColor = P_0,
			AntiAliasing = true
		};
		styleBoxFlat.SetCornerRadiusAll(P_1);
		styleBoxFlat.CornerDetail = 8;
		if (P_2 > 0 || P_6 > 0)
		{
			styleBoxFlat.SetBorderWidthAll(P_2);
			if (P_6 >= 0)
			{
				styleBoxFlat.BorderWidthBottom = P_6;
			}
			styleBoxFlat.BorderColor = P_3 ?? field13939_C;
		}
		if (P_4 > 0)
		{
			styleBoxFlat.ShadowSize = P_4;
			styleBoxFlat.ShadowColor = new Color(0f, 0f, 0f, 0.28f);
			styleBoxFlat.ShadowOffset = new Vector2(0f, (float)P_4 * 0.45f);
		}
		if (P_5 > 0f)
		{
			styleBoxFlat.SetContentMarginAll(P_5);
		}
		return styleBoxFlat;
	}

	public static (Color bg, Color edge, Color font) Method14063_A(BtnStyle P_0)
	{
		return P_0 switch
		{
			BtnStyle.Yellow => (bg: field13943_E, edge: field13944_e, font: field13939_C), 
			BtnStyle.Green => (bg: field13945_F, edge: field13946_f, font: field13955_K), 
			BtnStyle.Red => (bg: field13947_G, edge: field13948_g, font: field13955_K), 
			BtnStyle.Dark => (bg: field13951_I, edge: field13953_J, font: field13956_k), 
			BtnStyle.Ghost => (bg: new Color(1f, 1f, 1f, 0f), edge: new Color(0f, 0f, 0f, 0f), font: field13939_C), 
			_ => (bg: field13936_a, edge: field13938_b, font: field13939_C), 
		};
	}

	public static void Method14064_A(Theme P_0, string P_1, BtnStyle P_2, int P_3)
	{
		var (color, color2, color3) = Method14063_A(P_2);
		P_0.SetStylebox("normal", P_1, Method14070_A(color, color2, 0));
		P_0.SetStylebox("hover", P_1, Method14070_A(color.Lightened(0.12f), color2, 0));
		P_0.SetStylebox("pressed", P_1, Method14070_A(color.Darkened(0.08f), color2, 1));
		P_0.SetStylebox("disabled", P_1, Method14070_A(new Color(color, color.A * 0.45f), new Color(color2, color2.A * 0.45f), 0));
		P_0.SetStylebox("focus", P_1, new StyleBoxEmpty());
		P_0.SetColor("font_color", P_1, color3);
		P_0.SetColor("font_hover_color", P_1, color3);
		P_0.SetColor("font_pressed_color", P_1, color3);
		P_0.SetColor("font_focus_color", P_1, color3);
		P_0.SetColor("font_disabled_color", P_1, new Color(color3, 0.4f));
		P_0.SetFont("font", P_1, FontBold);
		P_0.SetFontSize("font_size", P_1, P_3);
	}

	public static Rect2 Method14067_A(Control P_0)
	{
		Rect2 result = new Rect2(Vector2.Zero, P_0.Size);
		if (!Type976_p.IsMobile || !P_0.IsInsideTree())
		{
			return result;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		float num = Mathf.Max(0.05f, globalTransformWithCanvas.X.Length());
		float num2 = Mathf.Max(0.05f, globalTransformWithCanvas.Y.Length());
		float num3 = Mathf.Clamp((FingerSize / num - result.Size.X) * 0.5f, 0f, 22f);
		float num4 = Mathf.Clamp((FingerSize / num2 - result.Size.Y) * 0.5f, 0f, 22f);
		return result.GrowIndividual(num3, num4, num3, num4);
	}

	public static bool Method14068_A(Control P_0, Vector2 P_1)
	{
		if (new Rect2(Vector2.Zero, P_0.Size).HasPoint(P_1))
		{
			return true;
		}
		if (!Type976_p.IsMobile || !Method14067_A(P_0).HasPoint(P_1))
		{
			return false;
		}
		Vector2 vector = P_0.GetGlobalTransformWithCanvas() * P_1;
		Node node = P_0;
		for (int i = 0; i < 4; i++)
		{
			if (!(node.GetParent() is Control control))
			{
				break;
			}
			node = control;
		}
		return !Method14069_A(node, P_0, vector);
	}

	private static bool Method14069_A(Node P_0, Control P_1, Vector2 P_2)
	{
		int childCount = P_0.GetChildCount();
		for (int i = 0; i < childCount; i++)
		{
			Node child = P_0.GetChild(i);
			if (child == P_1)
			{
				continue;
			}
			if (child is Control control)
			{
				if (!control.Visible || (control.ClipContents && !new Rect2(Vector2.Zero, control.Size).HasPoint(control.GetGlobalTransformWithCanvas().AffineInverse() * P_2)))
				{
					continue;
				}
				if ((control is BaseButton || control is Type1445_s || control is Type1450_T || control is Type2088_v { field17406_B: not false }) && control.MouseFilter != Control.MouseFilterEnum.Ignore && !control.IsAncestorOf(P_1) && new Rect2(Vector2.Zero, control.Size).HasPoint(control.GetGlobalTransformWithCanvas().AffineInverse() * P_2))
				{
					return true;
				}
			}
			if (Method14069_A(child, P_1, P_2))
			{
				return true;
			}
		}
		return false;
	}

	public static StyleBoxFlat Method14070_A(Color P_0, Color P_1, int P_2)
	{
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat
		{
			BgColor = P_0,
			AntiAliasing = true,
			BorderColor = P_1
		};
		styleBoxFlat.SetCornerRadiusAll(12);
		styleBoxFlat.CornerDetail = 8;
		styleBoxFlat.BorderWidthBottom = ((P_2 == 1) ? 2 : 6);
		styleBoxFlat.BorderWidthTop = ((P_2 == 1) ? 4 : 0);
		styleBoxFlat.BorderBlend = false;
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 26f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = ((P_2 == 1) ? 14 : 10) + ButtonTouchPad;
		styleBoxFlat.ContentMarginBottom = ((P_2 == 1) ? 10 : 14) + ButtonTouchPad;
		if (P_0.A > 0.5f)
		{
			styleBoxFlat.ShadowSize = 6;
			styleBoxFlat.ShadowColor = new Color(0f, 0f, 0f, 0.18f);
			styleBoxFlat.ShadowOffset = new Vector2(0f, 3f);
		}
		return styleBoxFlat;
	}

	public static Label Method14071_A(string P_0, int P_1 = 26, Color? P_2 = null, bool P_3 = false, HorizontalAlignment P_4 = HorizontalAlignment.Left, bool P_5 = false)
	{
		Label label = new Label();
		label.Text = Type1076_Y.Method10137_a(P_0);
		label.HorizontalAlignment = P_4;
		label.VerticalAlignment = VerticalAlignment.Center;
		label.AddThemeFontOverride("font", P_5 ? FontHeavy : (P_3 ? FontBold : FontRegular));
		label.AddThemeFontSizeOverride("font_size", P_1);
		label.AddThemeColorOverride("font_color", P_2 ?? field13939_C);
		label.MouseFilter = Control.MouseFilterEnum.Ignore;
		return label;
	}

	public static Label Method14072_A(string P_0, int P_1 = 30, Color? P_2 = null, bool P_3 = true, int P_4 = 8)
	{
		Label label = Method14071_A(P_0, P_1, P_2 ?? field13956_k, P_3, HorizontalAlignment.Center);
		label.AddThemeConstantOverride("outline_size", P_4);
		label.AddThemeColorOverride("font_outline_color", new Color(0.08f, 0.08f, 0.1f, 0.9f));
		return label;
	}

	public static Label Method14073_A(string P_0, int P_1 = 26, Color? P_2 = null, bool P_3 = false)
	{
		Label label = Method14071_A(P_0, P_1, P_2, P_3, HorizontalAlignment.Left);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.VerticalAlignment = VerticalAlignment.Top;
		return label;
	}

	public static RichTextLabel Method14074_A(string P_0, int P_1 = 26, Color? P_2 = null)
	{
		RichTextLabel richTextLabel = new RichTextLabel();
		richTextLabel.BbcodeEnabled = true;
		richTextLabel.FitContent = true;
		richTextLabel.ScrollActive = false;
		richTextLabel.Text = Type1076_Y.Method10137_a(P_0);
		richTextLabel.AddThemeFontOverride("normal_font", FontRegular);
		richTextLabel.AddThemeFontOverride("bold_font", FontBold);
		richTextLabel.AddThemeFontSizeOverride("normal_font_size", P_1);
		richTextLabel.AddThemeFontSizeOverride("bold_font_size", P_1);
		richTextLabel.AddThemeColorOverride("default_color", P_2 ?? field13939_C);
		richTextLabel.MouseFilter = Control.MouseFilterEnum.Ignore;
		return richTextLabel;
	}

	public static Type1446_h Method14075_A(string P_0, BtnStyle P_1 = BtnStyle.Cream, int P_2 = 28, Action P_3 = null)
	{
		Type1446_h type1446_h = new Type1446_h
		{
			Text = P_0,
			Style = P_1,
			FontSize = P_2
		};
		if (P_3 != null)
		{
			type1446_h.Pressed += P_3;
		}
		return type1446_h;
	}

	public static TextureRect Method14076_A(string P_0, float P_1)
	{
		return new TextureRect
		{
			Texture = Type1080_A.Method10170_b(P_0),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			CustomMinimumSize = new Vector2(P_1, P_1),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
	}

	public static HBoxContainer Method14077_A(int P_0 = 12, params Control[] children)
	{
		HBoxContainer hBoxContainer = new HBoxContainer();
		hBoxContainer.AddThemeConstantOverride("separation", P_0);
		foreach (Control node in children)
		{
			hBoxContainer.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	public static VBoxContainer Method14078_a(int P_0 = 10, params Control[] children)
	{
		VBoxContainer vBoxContainer = new VBoxContainer();
		vBoxContainer.AddThemeConstantOverride("separation", P_0);
		foreach (Control node in children)
		{
			vBoxContainer.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return vBoxContainer;
	}

	public static MarginContainer Method14079_A(Control P_0, int P_1, int P_2, int P_3, int P_4)
	{
		MarginContainer marginContainer = new MarginContainer();
		marginContainer.AddThemeConstantOverride("margin_left", P_1);
		marginContainer.AddThemeConstantOverride("margin_top", P_2);
		marginContainer.AddThemeConstantOverride("margin_right", P_3);
		marginContainer.AddThemeConstantOverride("margin_bottom", P_4);
		if (P_0 != null)
		{
			marginContainer.AddChild(P_0, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return marginContainer;
	}

	public static Control Method14080_A(float P_0 = 0f, float P_1 = 0f, bool P_2 = false)
	{
		Control control = new Control
		{
			CustomMinimumSize = new Vector2(P_0, P_1),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		if (P_2)
		{
			control.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
			control.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
		}
		return control;
	}

	public static HSeparator Method14081_a()
	{
		return new HSeparator();
	}

	public static PanelContainer Method14082_A(Color? P_0 = null, int P_1 = 16, int P_2 = 16, int P_3 = 0)
	{
		PanelContainer panelContainer = new PanelContainer();
		StringName name = "panel";
		Color obj = P_0 ?? field13954_j;
		float num = P_2;
		panelContainer.AddThemeStyleboxOverride(name, Method14062_A(obj, P_1, 0, null, P_3, num));
		return panelContainer;
	}

	public static A Method14083_A<A>(A P_0) where A : Control
	{
		P_0.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
		return P_0;
	}

	public static ScrollContainer Method14084_A(ScrollContainer P_0)
	{
		if (Type976_p.IsMobile)
		{
			P_0?.AddChild(new Type1431_R
			{
				Name = "FingerScroll"
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return P_0;
	}

	public static void Method14085_A(Control P_0, float P_1 = 0f, float P_2 = 0.82f, float P_3 = 0.28f)
	{
		if (P_0 == null)
		{
			return;
		}
		P_0.Modulate = new Color(P_0.Modulate, 0f);
		P_0.Scale = new Vector2(P_2, P_2);
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(P_0) && P_0.IsInsideTree())
			{
				P_0.PivotOffset = P_0.Size / 2f;
				Tween tween = P_0.CreateTween().SetParallel();
				tween.TweenProperty(P_0, "scale", Vector2.One, P_3).SetDelay(P_1).SetTrans(Tween.TransitionType.Back)
					.SetEase(Tween.EaseType.Out);
				tween.TweenProperty(P_0, "modulate:a", 1f, P_3 * 0.7f).SetDelay(P_1);
			}
		}).CallDeferred();
	}

	public static void Method14086_A(CanvasItem P_0, float P_1 = 0.25f, float P_2 = 0f)
	{
		P_0.Modulate = new Color(P_0.Modulate, 0f);
		P_0.CreateTween().TweenProperty(P_0, "modulate:a", 1f, P_1).SetDelay(P_2);
	}

	public static void Method14087_A(CanvasItem P_0, float P_1 = 0.2f)
	{
		if (GodotObject.IsInstanceValid(P_0))
		{
			Tween tween = P_0.CreateTween();
			tween.TweenProperty(P_0, "modulate:a", 0f, P_1);
			tween.TweenCallback(Callable.From(P_0.QueueFree));
		}
	}

	public static void Method14088_A(Control P_0, Vector2 P_1, float P_2 = 0.35f, float P_3 = 0f)
	{
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(P_0) && P_0.IsInsideTree())
			{
				Vector2 position = P_0.Position;
				P_0.Position = position + P_1;
				P_0.Modulate = new Color(P_0.Modulate, 0f);
				Tween tween = P_0.CreateTween().SetParallel();
				tween.TweenProperty(P_0, "position", position, P_2).SetDelay(P_3).SetTrans(Tween.TransitionType.Cubic)
					.SetEase(Tween.EaseType.Out);
				tween.TweenProperty(P_0, "modulate:a", 1f, P_2 * 0.6f).SetDelay(P_3);
			}
		}).CallDeferred();
	}

	public static void Method14089_A(Control P_0, float P_1 = 1.18f, float P_2 = 0.22f)
	{
		if (GodotObject.IsInstanceValid(P_0) && P_0.IsInsideTree())
		{
			P_0.PivotOffset = P_0.Size / 2f;
			Tween tween = P_0.CreateTween();
			tween.TweenProperty(P_0, "scale", new Vector2(P_1, P_1), P_2 * 0.35f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.TweenProperty(P_0, "scale", Vector2.One, P_2 * 0.65f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		}
	}

	public static void Method14090_a(Control P_0, float P_1 = 10f, float P_2 = 0.3f)
	{
		if (GodotObject.IsInstanceValid(P_0) && P_0.IsInsideTree())
		{
			Vector2 position = P_0.Position;
			Tween tween = P_0.CreateTween();
			for (int i = 0; i < 5; i++)
			{
				tween.TweenProperty(P_0, "position:x", position.X + ((i % 2 == 0) ? P_1 : (0f - P_1)) * (1f - (float)i / 5f), P_2 / 6f);
			}
			tween.TweenProperty(P_0, "position:x", position.X, P_2 / 6f);
		}
	}

	public static string Method14091_A(string P_0, Color P_1)
	{
		return $"[color=#{P_1.ToHtml(includeAlpha: false)}]{P_0}[/color]";
	}

	public static string Method14092_A(string P_0)
	{
		return "[b]" + P_0 + "[/b]";
	}

	public static void Method14093_A(CanvasItem P_0, Font P_1, string P_2, Vector2 P_3, int P_4, Color P_5)
	{
		Vector2 stringSize = P_1.GetStringSize(P_2, HorizontalAlignment.Left, -1f, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		float y = P_3.Y + (P_1.GetAscent(P_4) - P_1.GetDescent(P_4)) * 0.5f;
		P_0.DrawString(P_1, new Vector2(P_3.X - stringSize.X * 0.5f, y), P_2, HorizontalAlignment.Left, -1f, P_4, P_5, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public static Color Method14094_A(float P_0)
	{
		if (!(P_0 > 0.6f))
		{
			if (!(P_0 > 0.3f))
			{
				return field13947_G;
			}
			return field13943_E;
		}
		return field13945_F;
	}
}
