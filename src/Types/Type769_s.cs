using System;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;
using Recovered_B;

namespace Recovered_a;

public static class Type769_s
{

	private static readonly string[] field7242_A = new string[5] { "id.elek", "tronik", "servis", ".simu", "lator" };

	private static readonly string[][] field7243_A = new string[3][]
	{
		new string[6] { "0E819D51CF6A", "2823ABF70E78", "107C1BECF569", "E0755D489FCF", "C90E26732F53", "4B3F" },
		new string[6] { "66BD2B9432FD", "E7C2F87718D1", "349FF6C87C59", "A5C363C4570B", "856C853A5980", "E6F5" },
		new string[6] { "0CCA2110207A", "EF673A11450E", "8BCA04FD60F3", "6D8608987B9B", "5F2E737B029E", "8EBF" }
	};

	private static bool field7244_A;

	private static bool field7245_a;

	public static bool ChecksSignature => string.Concat(field7243_A[0]).Length == 64;

	public static string PackageId => string.Concat(field7242_A);

	public static bool Method5898_A(out string P_0)
	{
		P_0 = "";
		if (OS.GetName() != "Android")
		{
			return true;
		}
		string text = string.Concat(field7242_A);
		bool flag = false;
		string[] array = new string[2]
		{
			OS.GetUserDataDir(),
			OS.GetExecutablePath()
		};
		foreach (string text2 in array)
		{
			if (string.IsNullOrEmpty(text2) || !text2.StartsWith("/", StringComparison.Ordinal))
			{
				continue;
			}
			flag = true;
			P_0 = P_0 + ((P_0.Length > 0) ? " | " : "") + text2;
			string[] array2 = text2.Split('/', StringSplitOptions.RemoveEmptyEntries);
			foreach (string text3 in array2)
			{
				if (text3 == text || text3.StartsWith(text + "-", StringComparison.Ordinal))
				{
					return Method5899_a(ref P_0) >= 0;
				}
			}
		}
		if (!flag)
		{
			return Method5899_a(ref P_0) >= 0;
		}
		return false;
	}

	private static int Method5899_a(ref string P_0)
	{
		if (!ChecksSignature)
		{
			return 0;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				return 0;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject();
			GodotObject godotObject2 = godotObject?.Call("getPackageManager").AsGodotObject();
			if (godotObject2 == null || JavaClassWrapper.GetException() != null)
			{
				return 0;
			}
			if (!godotObject2.Call("has_java_method", "hasSigningCertificate").AsBool())
			{
				return 0;
			}
			string text = godotObject.Call("getPackageName").AsString();
			if (string.IsNullOrEmpty(text) || JavaClassWrapper.GetException() != null)
			{
				return 0;
			}
			int num = 0;
			string[][] array = field7243_A;
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = string.Concat(array[i]);
				if (text2.Length == 64)
				{
					bool flag = godotObject2.Call("hasSigningCertificate", text, Convert.FromHexString(text2), 1).AsBool();
					if (JavaClassWrapper.GetException() != null)
					{
						return 0;
					}
					if (flag)
					{
						return 1;
					}
					num++;
				}
			}
			if (num == 0)
			{
				return 0;
			}
			P_0 = P_0 + ((P_0.Length > 0) ? " | " : "") + "signed by somebody else";
			return -1;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public static void Method5900_A()
	{
		if (field7244_A)
		{
			return;
		}
		field7244_A = true;
		if (!ChecksSignature || OS.GetName() != "Android" || Type841_x.Root == null)
		{
			return;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				return;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject();
			GodotObject godotObject2 = godotObject?.Call("getPackageManager").AsGodotObject();
			if (godotObject2 == null || JavaClassWrapper.GetException() != null || !godotObject2.Call("has_java_method", "hasSigningCertificate").AsBool())
			{
				return;
			}
			string text = godotObject.Call("getPackageName").AsString();
			if (string.IsNullOrEmpty(text) || JavaClassWrapper.GetException() != null)
			{
				return;
			}
			int num = 0;
			for (int num2 = field7243_A.Length - 1; num2 >= 0; num2--)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string[] array = field7243_A[num2];
				foreach (string value in array)
				{
					stringBuilder.Append(value);
				}
				if (stringBuilder.Length == 64)
				{
					byte[] array2 = new byte[32];
					for (int j = 0; j < 32; j++)
					{
						array2[j] = Convert.ToByte(stringBuilder.ToString(j * 2, 2), 16);
					}
					if (godotObject2.Call("hasSigningCertificate", text, array2, 1).AsBool() || JavaClassWrapper.GetException() != null)
					{
						return;
					}
					num++;
				}
			}
			if (num != 0)
			{
				GD.PushWarning("[Boot] not signed by us");
				Method5901_A(Type841_x.Root);
				Type841_x.Root.GetTree().Paused = true;
			}
		}
		catch (Exception)
		{
		}
	}

	public static void Method5901_A(Node P_0)
	{
		if (!field7245_a)
		{
			field7245_a = true;
			Type870_c.Method6849_A(Type1039_U.Method9901_A());
			CanvasLayer canvasLayer = new CanvasLayer
			{
				Name = "IntegrityNotice",
				Layer = 100,
				ProcessMode = Node.ProcessModeEnum.Always
			};
			ColorRect colorRect = new ColorRect
			{
				Color = new Color("#16171e")
			};
			colorRect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
			canvasLayer.AddChild(colorRect, forceReadableName: false, Node.InternalMode.Disabled);
			CenterContainer centerContainer = new CenterContainer();
			centerContainer.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
			canvasLayer.AddChild(centerContainer, forceReadableName: false, Node.InternalMode.Disabled);
			VBoxContainer vBoxContainer = new VBoxContainer
			{
				CustomMinimumSize = new Vector2(900f, 0f)
			};
			vBoxContainer.AddThemeConstantOverride("separation", 28);
			centerContainer.AddChild(vBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
			Label label = new Label
			{
				Text = Type870_c.Method6855_b("Versi Tidak Resmi"),
				HorizontalAlignment = HorizontalAlignment.Center
			};
			label.AddThemeFontSizeOverride("font_size", 56);
			label.AddThemeColorOverride("font_color", new Color("#F7C531"));
			vBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
			Label label2 = new Label
			{
				Text = Type870_c.Method6855_b("Aplikasi ini bukan Sosy's Workbench yang asli. Isinya sudah diubah dan disebarkan ulang oleh pihak lain, jadi keamanannya tidak bisa dijamin.\n\nHapus aplikasi ini, lalu pasang Sosy's Workbench yang resmi dari Google Play."),
				HorizontalAlignment = HorizontalAlignment.Center,
				AutowrapMode = TextServer.AutowrapMode.WordSmart,
				CustomMinimumSize = new Vector2(900f, 0f)
			};
			label2.AddThemeFontSizeOverride("font_size", 32);
			label2.AddThemeColorOverride("font_color", new Color("#FFF6DC"));
			vBoxContainer.AddChild(label2, forceReadableName: false, Node.InternalMode.Disabled);
			Button button = new Button
			{
				Text = Type870_c.Method6855_b("Tutup"),
				CustomMinimumSize = new Vector2(320f, 96f),
				SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter
			};
			button.AddThemeFontSizeOverride("font_size", 34);
			button.Pressed += delegate
			{
				P_0.GetTree().Quit();
			};
			vBoxContainer.AddChild(button, forceReadableName: false, Node.InternalMode.Disabled);
			P_0.AddChild(canvasLayer, forceReadableName: false, Node.InternalMode.Disabled);
		}
	}
}
