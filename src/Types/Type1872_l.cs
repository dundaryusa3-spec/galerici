using System;
using Godot;
using Recovered_b;
using Recovered_c;

namespace Recovered_D;

public static class Type1872_l
{
	public const string field15816_A = "res://assets/brand/lapakpos_mark.png";

	public static readonly Color field15817_A = new Color("#24A349");

	public static readonly Color field15818_a = new Color("#15803D");

	public static readonly Color field15819_B = new Color("#3B5BFC");

	public static readonly Color field15820_b = new Color("#0F172A");

	public static readonly Color field15821_C = new Color("#64748B");

	public static readonly Color field15822_c = new Color("#94A3B8");

	public static readonly Color field15823_D = new Color("#F4F6F8");

	public static readonly Color field15824_d = new Color("#FFFFFF");

	public static readonly Color field15825_E = new Color("#E2E8F0");

	public static readonly Color field15826_e = new Color("#D97706");

	public static readonly Color field15827_F = new Color("#FEF3C7");

	public static readonly Color field15828_f = new Color("#EA580C");

	public static readonly Color field15829_G = new Color("#DC2626");

	public static readonly Color field15830_g = new Color("#FEE2E2");

	public static readonly Color field15831_H = new Color("#DCFCE7");

	public const string field15832_a = "lapakpos.id";

	private static Texture2D field15833_A;

	private static bool field15834_A;

	public static bool HasMark => Type2049_R.Method17842_A("res://assets/brand/lapakpos_mark.png");

	public static Texture2D Mark
	{
		get
		{
			if (!HasMark)
			{
				return null;
			}
			return Type1080_A.Method10170_b("res://assets/brand/lapakpos_mark.png");
		}
	}

	public static Texture2D MarkInked
	{
		get
		{
			if (field15834_A)
			{
				return field15833_A ?? Mark;
			}
			Texture2D mark = Mark;
			if (mark == null)
			{
				return null;
			}
			field15834_A = true;
			try
			{
				using Image image = mark.GetImage();
				Rect2I rect2I = image?.GetUsedRect() ?? default(Rect2I);
				if (rect2I.Size.X > 8 && rect2I.Size.Y > 8 && (rect2I.Size.X < image.GetWidth() || rect2I.Size.Y < image.GetHeight()))
				{
					field15833_A = new AtlasTexture
					{
						Atlas = mark,
						Region = new Rect2(rect2I.Position, rect2I.Size),
						FilterClip = true
					};
				}
			}
			catch (Exception ex)
			{
				GD.PushWarning("[LapakPos] cannot measure the mark: " + ex.Message);
			}
			return field15833_A ?? mark;
		}
	}

	public static Control Method16441_A(float P_0)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(Mathf.RoundToInt(P_0 * 0.22f));
		hBoxContainer.Name = "Wordmark";
		hBoxContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
		hBoxContainer.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		Texture2D markInked = MarkInked;
		if (markInked != null)
		{
			float num = P_0 * 0.86f;
			float x = num * (float)markInked.GetWidth() / Mathf.Max(1f, markInked.GetHeight());
			TextureRect node = new TextureRect
			{
				Name = "Mark",
				Texture = markInked,
				ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
				StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
				CustomMinimumSize = new Vector2(x, num),
				MouseFilter = Control.MouseFilterEnum.Ignore,
				SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
				TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps
			};
			hBoxContainer.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
		}
		int num2 = Mathf.RoundToInt(P_0 * 0.86f);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(Mathf.RoundToInt(P_0 * 0.13f));
		hBoxContainer2.MouseFilter = Control.MouseFilterEnum.Ignore;
		hBoxContainer2.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(Type1419_p.Method14071_A("Lapak", num2, field15820_b, false, HorizontalAlignment.Left, true), forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A("POS", num2, field15817_A, false, HorizontalAlignment.Left, true), forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, Node.InternalMode.Disabled);
		return hBoxContainer;
	}
}
