using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_A;

public class Type116_i : VBoxContainer
{
	public class Type117_A : MethodName
	{
		public static readonly StringName field1309_A = "_ExitTree";

		public static readonly StringName field1310_a = "OldId";

		public static readonly StringName field1311_B = "IsOld";

		public static readonly StringName field1312_b = "KindOf";

		public static readonly StringName field1313_C = "StockOf";

		public static readonly StringName field1314_c = "SetChoice";

		public static readonly StringName field1315_D = "ClearChoice";

		public static readonly StringName field1316_d = "OnResto";

		public static readonly StringName field1317_E = "OnInventory";

		public static readonly StringName field1318_e = "CardOf";

		public static readonly StringName field1319_F = "IsOverPanel";

		public static readonly StringName field1320_f = "SetWanted";

		public static readonly StringName field1321_G = "SetOpen";

		public static readonly StringName field1322_g = "Toggle";

		public static readonly StringName field1323_H = "AcceptDrop";

		public static readonly StringName field1324_h = "BeginDrag";

		public static readonly StringName field1325_I = "MoveDrag";

		public static readonly StringName field1326_i = "PlaceGhost";

		public static readonly StringName field1327_J = "_Input";

		public static readonly StringName field1328_j = "_Process";

		public static readonly StringName field1329_K = "EndDrag";

		public static readonly StringName field1330_k = "CancelDrag";
	}

	public class Type118_a : PropertyName
	{
		public static readonly StringName field1331_A = "Dragging";

		public static readonly StringName field1332_a = "DragPos";

		public static readonly StringName field1333_B = "GhostVisible";

		public static readonly StringName field1334_b = "GhostOffset";

		public static readonly StringName field1335_C = "IsOpen";

		public static readonly StringName field1336_c = "Wanted";

		public static readonly StringName field1337_D = "PanelRect";

		public static readonly StringName field1338_d = "_panel";

		public static readonly StringName field1339_E = "_grid";

		public static readonly StringName field1340_e = "_tab";

		public static readonly StringName field1341_F = "_dragLayer";

		public static readonly StringName field1342_f = "_ghost";

		public static readonly StringName field1343_G = "_accepted";

		public static readonly StringName field1344_g = "_oldCard";

		public static readonly StringName field1345_H = "_notedCard";

		public static readonly StringName field1346_h = "_madeRoom";

		public static readonly StringName field1347_I = "_byMouse";

		public static readonly StringName field1348_i = "_releasedFrames";

		public static readonly StringName field1349_J = "_ghostShift";
	}

	public class Type119_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action<string> field1285_A;

	[CompilerGenerated]
	private Action<string, Vector2, Vector3> field1286_A;

	[CompilerGenerated]
	private string field1287_A;

	[CompilerGenerated]
	private Vector2 field1288_A;

	[CompilerGenerated]
	private bool field1289_A = true;

	[CompilerGenerated]
	private Vector2 field1290_a;

	[CompilerGenerated]
	private bool field1291_a = true;

	[CompilerGenerated]
	private string field1292_a;

	public const float field1293_A = 356f;

	private Type1441_S field1294_A;

	private GridContainer field1295_A;

	private Type1446_h field1296_A;

	private Control field1297_A;

	private TextureRect field1298_A;

	private bool field1299_B;

	private Func<Vector2, Vector3> field1300_A;

	private readonly Dictionary<string, Type122_J> field1301_A = new Dictionary<string, Type122_J>();

	private const string field1302_B = "old:";

	private string field1303_b;

	private string field1304_C;

	private Control field1305_a;

	private bool field1306_b;

	private int field1307_A;

	private Vector2 field1308_B;

	public string Dragging
	{
		[CompilerGenerated]
		get
		{
			return field1287_A;
		}
		[CompilerGenerated]
		private set
		{
			field1287_A = value;
		}
	}

	public Vector2 DragPos
	{
		[CompilerGenerated]
		get
		{
			return field1288_A;
		}
		[CompilerGenerated]
		private set
		{
			field1288_A = value;
		}
	}

	public bool GhostVisible
	{
		[CompilerGenerated]
		get
		{
			return field1289_A;
		}
		[CompilerGenerated]
		set
		{
			field1289_A = value;
		}
	}

	public Vector2 GhostOffset
	{
		[CompilerGenerated]
		get
		{
			return field1290_a;
		}
		[CompilerGenerated]
		set
		{
			field1290_a = value;
		}
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		get
		{
			return field1291_a;
		}
		[CompilerGenerated]
		private set
		{
			field1291_a = value;
		}
	}

	public string Wanted
	{
		[CompilerGenerated]
		get
		{
			return field1292_a;
		}
		[CompilerGenerated]
		private set
		{
			field1292_a = value;
		}
	}

	public Rect2 PanelRect
	{
		get
		{
			if (!IsOpen || field1294_A == null || !field1294_A.IsVisibleInTree())
			{
				return default(Rect2);
			}
			return field1294_A.GetGlobalRect();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string> P_0)
	{
		Action<string> action = field1285_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1285_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string> P_0)
	{
		Action<string> action = field1285_A;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1285_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<string, Vector2, Vector3> P_0)
	{
		Action<string, Vector2, Vector3> action = field1286_A;
		Action<string, Vector2, Vector3> action2;
		do
		{
			action2 = action;
			Action<string, Vector2, Vector3> value = (Action<string, Vector2, Vector3>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field1286_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<string, Vector2, Vector3> P_0)
	{
		Action<string, Vector2, Vector3> action = field1286_A;
		Action<string, Vector2, Vector3> action2;
		do
		{
			action2 = action;
			Action<string, Vector2, Vector3> value = (Action<string, Vector2, Vector3>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field1286_A, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Method1041_A(IEnumerable<string> P_0, Control P_1, Func<Vector2, Vector3> P_2)
	{
		field1297_A = P_1;
		field1300_A = P_2;
		AddThemeConstantOverride("separation", 8);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Alignment = AlignmentMode.End;
		field1294_A = new Type1441_S
		{
			field14050_A = false,
			field14051_a = false,
			field14054_A = 16,
			CustomMinimumSize = new Vector2(356f, 0f),
			MouseFilter = MouseFilterEnum.Stop
		};
		AddChild(field1294_A, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		field1294_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label node = Type1419_p.Method14071_A(Type870_c.Method6855_b("Laci Part"), 34, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true);
		vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		panelContainer.AddThemeStyleboxOverride("panel", Type1419_p.Method14062_A(new Color(Type1419_p.field13937_B, 0.75f), 10, 0, null, 0, 8f));
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		ScrollContainer scrollContainer = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(0f, 336f),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			VerticalScrollMode = ScrollContainer.ScrollMode.Auto
		};
		panelContainer.AddChild(scrollContainer, forceReadableName: false, InternalMode.Disabled);
		field1295_A = new GridContainer
		{
			Columns = 2,
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		field1295_A.AddThemeConstantOverride("h_separation", 8);
		field1295_A.AddThemeConstantOverride("v_separation", 8);
		scrollContainer.AddChild(field1295_A, forceReadableName: false, InternalMode.Disabled);
		foreach (string item in P_0)
		{
			if (Type1082_a.Method10206_b(item) != null && !field1301_A.ContainsKey(item))
			{
				Type122_J type122_J = new Type122_J(this, item);
				field1295_A.AddChild(type122_J, forceReadableName: false, InternalMode.Disabled);
				field1301_A[item] = type122_J;
			}
		}
		field1296_A = Type1419_p.Method14075_A(Type1076_Y.Method10137_a(Type870_c.Method6855_b("Laci Part  [Tab]")), BtnStyle.Cream, 24, delegate
		{
			Method1055_A(true);
		});
		field1296_A.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field1296_A.Visible = false;
		AddChild(field1296_A, forceReadableName: false, InternalMode.Disabled);
		Type814_X.A(Method1050_C);
		Type814_X.F(Method1049_a);
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method1050_C);
		Type814_X.f(Method1049_a);
	}

	public static string Method1043_A(string P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return "old:" + P_0;
		}
		return null;
	}

	public static bool Method1044_a(string P_0)
	{
		return P_0?.StartsWith("old:", StringComparison.Ordinal) ?? false;
	}

	private static string Method1045_B(string P_0)
	{
		return P_0.Substring("old:".Length);
	}

	public static int Method1046_b(string P_0)
	{
		if (P_0 != null)
		{
			if (!Method1044_a(P_0))
			{
				return Type841_x.State?.Method6802_A(P_0) ?? 0;
			}
			return Type841_x.Sim?.Method11953_R(Method1045_B(P_0)) ?? 0;
		}
		return 0;
	}

	public void Method1047_A(string P_0, string P_1, string P_2, string P_3)
	{
		Method1048_A();
		Type122_J value = null;
		if (P_0 != null && field1301_A.TryGetValue(P_0, out value))
		{
			value.Method1091_A(P_2, false);
			field1304_C = P_0;
		}
		string text = Method1043_A(P_1);
		if (text != null && Method1046_b(text) > 0 && field1295_A != null)
		{
			Type122_J type122_J = new Type122_J(this, text, P_0);
			field1295_A.AddChild(type122_J, forceReadableName: false, InternalMode.Disabled);
			field1295_A.MoveChild(type122_J, Math.Min(1, field1295_A.GetChildCount() - 1));
			type122_J.Method1091_A(P_3, true);
			type122_J.Method1095_A(true);
			field1301_A[text] = type122_J;
			field1303_b = text;
			if (Type976_p.IsMobile && field1295_A.GetChildCount() > 4 && field1295_A.GetChild(field1295_A.GetChildCount() - 1) is Control control && control != type122_J && control != value)
			{
				control.Visible = false;
				field1305_a = control;
			}
		}
	}

	public void Method1048_A()
	{
		if (field1304_C != null && field1301_A.TryGetValue(field1304_C, out var value))
		{
			value.Method1091_A(null, false);
		}
		field1304_C = null;
		if (field1305_a != null && GodotObject.IsInstanceValid(field1305_a))
		{
			field1305_a.Visible = true;
		}
		field1305_a = null;
		if (field1303_b != null)
		{
			if (Dragging == field1303_b)
			{
				Method1065_c();
			}
			if (field1301_A.Remove(field1303_b, out var value2) && GodotObject.IsInstanceValid(value2))
			{
				value2.QueueFree();
			}
			field1303_b = null;
		}
	}

	private void Method1049_a()
	{
		if (field1303_b != null && field1301_A.TryGetValue(field1303_b, out var value))
		{
			value.Method1094_a();
		}
	}

	private void Method1050_C(string P_0)
	{
		if (field1301_A.TryGetValue(P_0, out var value))
		{
			value.Method1094_a();
			Type1419_p.Method14089_A(value, 1.08f, 0.2f);
		}
	}

	public Control Method1051_c(string P_0)
	{
		if (P_0 == null || !field1301_A.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public bool Method1053_A(Vector2 P_0)
	{
		return PanelRect.Grow(6f).HasPoint(P_0);
	}

	public void Method1054_D(string P_0)
	{
		Wanted = P_0;
		foreach (KeyValuePair<string, Type122_J> item in field1301_A)
		{
			item.Value.Method1095_A(item.Key == P_0);
		}
		if (P_0 != null && field1301_A.TryGetValue(P_0, out var value) && value.GetParent() is Control control && value.GetIndex() != 0)
		{
			control.MoveChild(value, 0);
		}
	}

	public void Method1055_A(bool P_0, bool P_1 = true)
	{
		if (IsOpen != P_0 && field1294_A != null)
		{
			IsOpen = P_0;
			if (P_1)
			{
				Type841_x.Audio?.Method561_A(P_0 ? "drawer_open" : "drawer_close", -6f);
			}
			if (!P_0 && Dragging != null)
			{
				Method1065_c();
			}
			field1294_A.Visible = P_0;
			field1296_A.Visible = !P_0;
			if (P_0)
			{
				Type1419_p.Method14085_A(field1294_A, 0f, 0.92f, 0.2f);
			}
			else
			{
				Type1419_p.Method14085_A(field1296_A, 0f, 0.9f, 0.18f);
			}
		}
	}

	public void Method1056_B()
	{
		Method1055_A(!IsOpen);
	}

	public void Method1057_b()
	{
		field1299_B = true;
	}

	public bool Method1058_d(string P_0)
	{
		Type122_J value;
		return Method1059_A(P_0, field1301_A.TryGetValue(P_0 ?? "", out value) ? value.GetGlobalRect().GetCenter() : DragPos);
	}

	internal bool Method1059_A(string P_0, Vector2 P_1, bool P_2 = false)
	{
		if (Dragging != null || P_0 == null || !field1301_A.TryGetValue(P_0, out var value))
		{
			return false;
		}
		if (Type841_x.State == null || Method1046_b(P_0) <= 0)
		{
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			Type1419_p.Method14090_a(value, 6f, 0.25f);
			return false;
		}
		Dragging = P_0;
		field1306_b = P_2;
		field1307_A = 0;
		DragPos = P_1;
		field1298_A = Type1419_p.Method14076_A(Type1082_a.Method10211_E(value.IconPart), 110f);
		field1298_A.Texture = Type108_h.Method982_A(Type1082_a.Method10211_E(value.IconPart));
		if (value.Old)
		{
			field1298_A.SelfModulate = Type122_J.field1367_A;
		}
		field1298_A.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		field1298_A.Size = new Vector2(110f, 110f);
		field1298_A.PivotOffset = field1298_A.Size / 2f;
		field1298_A.RotationDegrees = -8f;
		field1297_A.AddChild(field1298_A, forceReadableName: false, InternalMode.Disabled);
		field1298_A.Scale = new Vector2(0.7f, 0.7f);
		field1298_A.CreateTween().TweenProperty(field1298_A, "scale", Vector2.One, 0.14000000059604645).SetTrans(Tween.TransitionType.Back)
			.SetEase(Tween.EaseType.Out);
		value.Method1096_a(true);
		Method1061_C();
		Type841_x.Audio?.Method561_A("part_pick", -3f);
		Type814_X.Method6304_A(field1285_A, delegate(Action<string> action)
		{
			action(P_0);
		});
		return true;
	}

	public void Method1060_a(Vector2 P_0)
	{
		if (Dragging != null)
		{
			DragPos = P_0;
			Method1061_C();
		}
	}

	private void Method1061_C()
	{
		if (field1298_A != null && GodotObject.IsInstanceValid(field1298_A))
		{
			field1298_A.Position = DragPos - field1298_A.Size / 2f + new Vector2(0f, -6f) + field1308_B;
			bool flag = GhostVisible || Method1053_A(DragPos);
			field1298_A.Modulate = new Color(1f, 1f, 1f, flag ? 1f : 0f);
		}
	}

	public override void _Input(InputEvent P_0)
	{
		if (Dragging != null && field1306_b)
		{
			if (P_0 is InputEventMouseMotion inputEventMouseMotion)
			{
				Method1060_a(inputEventMouseMotion.Position);
			}
			else if (P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && !inputEventMouseButton.Pressed)
			{
				Method1064_B(inputEventMouseButton.Position);
			}
		}
	}

	public override void _Process(double P_0)
	{
		if (Dragging == null)
		{
			field1308_B = Vector2.Zero;
			return;
		}
		field1308_B = field1308_B.Lerp(GhostOffset, Type1078_Z.Method10151_A(16f, (float)P_0));
		Method1061_C();
		if (field1306_b && !Input.IsMouseButtonPressed(MouseButton.Left))
		{
			if (++field1307_A > 4)
			{
				Method1065_c();
			}
		}
		else
		{
			field1307_A = 0;
		}
	}

	public void Method1064_B(Vector2 P_0)
	{
		if (Dragging == null)
		{
			return;
		}
		string field1351_A = Dragging;
		DragPos = P_0;
		if (Method1053_A(P_0))
		{
			Method1065_c();
			return;
		}
		field1299_B = false;
		Vector3 field1353_A = ((field1300_A != null) ? field1300_A(P_0) : Vector3.Zero);
		Type814_X.Method6304_A(field1286_A, delegate(Action<string, Vector2, Vector3> action)
		{
			action(field1351_A, P_0, field1353_A);
		});
		if (!field1299_B)
		{
			Method1065_c();
			return;
		}
		Dragging = null;
		if (field1301_A.TryGetValue(field1351_A, out var value))
		{
			value.Method1096_a(false);
		}
		if (field1298_A != null && GodotObject.IsInstanceValid(field1298_A))
		{
			field1298_A.QueueFree();
		}
		field1298_A = null;
	}

	public void Method1065_c()
	{
		if (Dragging != null)
		{
			string dragging = Dragging;
			Dragging = null;
			field1301_A.TryGetValue(dragging, out var value);
			value?.Method1096_a(false);
			TextureRect textureRect = field1298_A;
			field1298_A = null;
			if (textureRect != null && GodotObject.IsInstanceValid(textureRect))
			{
				textureRect.Modulate = Colors.White;
				Type841_x.Audio?.Method561_A("ui_cancel", -10f);
				Vector2 vector = ((value != null && value.IsVisibleInTree()) ? (value.GetGlobalRect().GetCenter() - textureRect.Size / 2f) : textureRect.Position);
				Tween tween = textureRect.CreateTween().SetParallel();
				tween.TweenProperty(textureRect, "position", vector, 0.2199999988079071).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
				tween.TweenProperty(textureRect, "scale", new Vector2(0.6f, 0.6f), 0.2199999988079071);
				tween.TweenProperty(textureRect, "modulate:a", 0f, 0.2199999988079071).SetEase(Tween.EaseType.In);
				tween.Chain().TweenCallback(Callable.From(textureRect.QueueFree));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(23)
		{
			new MethodInfo(Type117_A.field1309_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1310_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1311_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "cardId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1312_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "cardId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1313_C, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "cardId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1314_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "newPartId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "oldKind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "newNote", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "oldNote", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1315_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1316_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1317_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1318_e, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1319_F, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1320_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1321_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "open", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1322_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1323_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1324_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1324_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "byMouse", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1325_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1326_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type117_A.field1327_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type117_A.field1328_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1329_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screenPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type117_A.field1330_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type117_A.field1309_A && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1310_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method1043_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1311_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1044_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1312_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method1045_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1313_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method1046_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1314_c && P_1.Count == 4)
		{
			Method1047_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1315_D && P_1.Count == 0)
		{
			Method1048_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1316_d && P_1.Count == 0)
		{
			Method1049_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1317_E && P_1.Count == 1)
		{
			Method1050_C(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1318_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method1051_c(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1319_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1053_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1320_f && P_1.Count == 1)
		{
			Method1054_D(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1321_G && P_1.Count == 2)
		{
			Method1055_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1322_g && P_1.Count == 0)
		{
			Method1056_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1323_H && P_1.Count == 0)
		{
			Method1057_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1324_h && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1058_d(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1324_h && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1059_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type117_A.field1325_I && P_1.Count == 1)
		{
			Method1060_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1326_i && P_1.Count == 0)
		{
			Method1061_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1327_J && P_1.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1328_j && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1329_K && P_1.Count == 1)
		{
			Method1064_B(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type117_A.field1330_k && P_1.Count == 0)
		{
			Method1065_c();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method1068_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type117_A.field1310_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method1043_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1311_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method1044_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1312_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method1045_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type117_A.field1313_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method1046_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type117_A.field1309_A)
		{
			return true;
		}
		if (method == Type117_A.field1310_a)
		{
			return true;
		}
		if (method == Type117_A.field1311_B)
		{
			return true;
		}
		if (method == Type117_A.field1312_b)
		{
			return true;
		}
		if (method == Type117_A.field1313_C)
		{
			return true;
		}
		if (method == Type117_A.field1314_c)
		{
			return true;
		}
		if (method == Type117_A.field1315_D)
		{
			return true;
		}
		if (method == Type117_A.field1316_d)
		{
			return true;
		}
		if (method == Type117_A.field1317_E)
		{
			return true;
		}
		if (method == Type117_A.field1318_e)
		{
			return true;
		}
		if (method == Type117_A.field1319_F)
		{
			return true;
		}
		if (method == Type117_A.field1320_f)
		{
			return true;
		}
		if (method == Type117_A.field1321_G)
		{
			return true;
		}
		if (method == Type117_A.field1322_g)
		{
			return true;
		}
		if (method == Type117_A.field1323_H)
		{
			return true;
		}
		if (method == Type117_A.field1324_h)
		{
			return true;
		}
		if (method == Type117_A.field1325_I)
		{
			return true;
		}
		if (method == Type117_A.field1326_i)
		{
			return true;
		}
		if (method == Type117_A.field1327_J)
		{
			return true;
		}
		if (method == Type117_A.field1328_j)
		{
			return true;
		}
		if (method == Type117_A.field1329_K)
		{
			return true;
		}
		if (method == Type117_A.field1330_k)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type118_a.field1331_A)
		{
			Dragging = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type118_a.field1332_a)
		{
			DragPos = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type118_a.field1333_B)
		{
			GhostVisible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type118_a.field1334_b)
		{
			GhostOffset = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type118_a.field1335_C)
		{
			IsOpen = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type118_a.field1336_c)
		{
			Wanted = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type118_a.field1338_d)
		{
			field1294_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		if (name == Type118_a.field1339_E)
		{
			field1295_A = VariantUtils.ConvertTo<GridContainer>(in value);
			return true;
		}
		if (name == Type118_a.field1340_e)
		{
			field1296_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type118_a.field1341_F)
		{
			field1297_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type118_a.field1342_f)
		{
			field1298_A = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == Type118_a.field1343_G)
		{
			field1299_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type118_a.field1344_g)
		{
			field1303_b = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type118_a.field1345_H)
		{
			field1304_C = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type118_a.field1346_h)
		{
			field1305_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type118_a.field1347_I)
		{
			field1306_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type118_a.field1348_i)
		{
			field1307_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type118_a.field1349_J)
		{
			field1308_B = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type118_a.field1331_A)
		{
			from = Dragging;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector2 from2;
		if (name == Type118_a.field1332_a)
		{
			from2 = DragPos;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		bool from3;
		if (name == Type118_a.field1333_B)
		{
			from3 = GhostVisible;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type118_a.field1334_b)
		{
			from2 = GhostOffset;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type118_a.field1335_C)
		{
			from3 = IsOpen;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type118_a.field1336_c)
		{
			from = Wanted;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type118_a.field1337_D)
		{
			value = VariantUtils.CreateFrom<Rect2>(PanelRect);
			return true;
		}
		if (name == Type118_a.field1338_d)
		{
			value = VariantUtils.CreateFrom(in field1294_A);
			return true;
		}
		if (name == Type118_a.field1339_E)
		{
			value = VariantUtils.CreateFrom(in field1295_A);
			return true;
		}
		if (name == Type118_a.field1340_e)
		{
			value = VariantUtils.CreateFrom(in field1296_A);
			return true;
		}
		if (name == Type118_a.field1341_F)
		{
			value = VariantUtils.CreateFrom(in field1297_A);
			return true;
		}
		if (name == Type118_a.field1342_f)
		{
			value = VariantUtils.CreateFrom(in field1298_A);
			return true;
		}
		if (name == Type118_a.field1343_G)
		{
			value = VariantUtils.CreateFrom(in field1299_B);
			return true;
		}
		if (name == Type118_a.field1344_g)
		{
			value = VariantUtils.CreateFrom(in field1303_b);
			return true;
		}
		if (name == Type118_a.field1345_H)
		{
			value = VariantUtils.CreateFrom(in field1304_C);
			return true;
		}
		if (name == Type118_a.field1346_h)
		{
			value = VariantUtils.CreateFrom(in field1305_a);
			return true;
		}
		if (name == Type118_a.field1347_I)
		{
			value = VariantUtils.CreateFrom(in field1306_b);
			return true;
		}
		if (name == Type118_a.field1348_i)
		{
			value = VariantUtils.CreateFrom(in field1307_A);
			return true;
		}
		if (name == Type118_a.field1349_J)
		{
			value = VariantUtils.CreateFrom(in field1308_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type118_a.field1331_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type118_a.field1332_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type118_a.field1333_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type118_a.field1334_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type118_a.field1335_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type118_a.field1336_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1338_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1339_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1340_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1341_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1342_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type118_a.field1343_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type118_a.field1344_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type118_a.field1345_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type118_a.field1346_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type118_a.field1337_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type118_a.field1347_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type118_a.field1348_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type118_a.field1349_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type118_a.field1331_A, Variant.From<string>(Dragging));
		P_0.AddProperty(Type118_a.field1332_a, Variant.From<Vector2>(DragPos));
		P_0.AddProperty(Type118_a.field1333_B, Variant.From<bool>(GhostVisible));
		P_0.AddProperty(Type118_a.field1334_b, Variant.From<Vector2>(GhostOffset));
		P_0.AddProperty(Type118_a.field1335_C, Variant.From<bool>(IsOpen));
		P_0.AddProperty(Type118_a.field1336_c, Variant.From<string>(Wanted));
		P_0.AddProperty(Type118_a.field1338_d, Variant.From(in field1294_A));
		P_0.AddProperty(Type118_a.field1339_E, Variant.From(in field1295_A));
		P_0.AddProperty(Type118_a.field1340_e, Variant.From(in field1296_A));
		P_0.AddProperty(Type118_a.field1341_F, Variant.From(in field1297_A));
		P_0.AddProperty(Type118_a.field1342_f, Variant.From(in field1298_A));
		P_0.AddProperty(Type118_a.field1343_G, Variant.From(in field1299_B));
		P_0.AddProperty(Type118_a.field1344_g, Variant.From(in field1303_b));
		P_0.AddProperty(Type118_a.field1345_H, Variant.From(in field1304_C));
		P_0.AddProperty(Type118_a.field1346_h, Variant.From(in field1305_a));
		P_0.AddProperty(Type118_a.field1347_I, Variant.From(in field1306_b));
		P_0.AddProperty(Type118_a.field1348_i, Variant.From(in field1307_A));
		P_0.AddProperty(Type118_a.field1349_J, Variant.From(in field1308_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type118_a.field1331_A, out var value))
		{
			Dragging = value.As<string>();
		}
		if (P_0.TryGetProperty(Type118_a.field1332_a, out var value2))
		{
			DragPos = value2.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type118_a.field1333_B, out var value3))
		{
			GhostVisible = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type118_a.field1334_b, out var value4))
		{
			GhostOffset = value4.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type118_a.field1335_C, out var value5))
		{
			IsOpen = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type118_a.field1336_c, out var value6))
		{
			Wanted = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type118_a.field1338_d, out var value7))
		{
			field1294_A = value7.As<Type1441_S>();
		}
		if (P_0.TryGetProperty(Type118_a.field1339_E, out var value8))
		{
			field1295_A = value8.As<GridContainer>();
		}
		if (P_0.TryGetProperty(Type118_a.field1340_e, out var value9))
		{
			field1296_A = value9.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type118_a.field1341_F, out var value10))
		{
			field1297_A = value10.As<Control>();
		}
		if (P_0.TryGetProperty(Type118_a.field1342_f, out var value11))
		{
			field1298_A = value11.As<TextureRect>();
		}
		if (P_0.TryGetProperty(Type118_a.field1343_G, out var value12))
		{
			field1299_B = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type118_a.field1344_g, out var value13))
		{
			field1303_b = value13.As<string>();
		}
		if (P_0.TryGetProperty(Type118_a.field1345_H, out var value14))
		{
			field1304_C = value14.As<string>();
		}
		if (P_0.TryGetProperty(Type118_a.field1346_h, out var value15))
		{
			field1305_a = value15.As<Control>();
		}
		if (P_0.TryGetProperty(Type118_a.field1347_I, out var value16))
		{
			field1306_b = value16.As<bool>();
		}
		if (P_0.TryGetProperty(Type118_a.field1348_i, out var value17))
		{
			field1307_A = value17.As<int>();
		}
		if (P_0.TryGetProperty(Type118_a.field1349_J, out var value18))
		{
			field1308_B = value18.As<Vector2>();
		}
	}

	[CompilerGenerated]
	private void Method1076_D()
	{
		Method1055_A(true);
	}
}
