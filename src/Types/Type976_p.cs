using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Collections;
using Recovered_a;

namespace Recovered_B;

public static class Type976_p
{

	[CompilerGenerated]
	private static bool field8649_A;

	[CompilerGenerated]
	private static bool field8650_a;

	[CompilerGenerated]
	private static bool field8651_B;

	[CompilerGenerated]
	private static bool field8652_b;

	public const string field8653_A = "com.google.android.play.feature.HPE_EXPERIENCE";

	public const string field8654_a = "android.hardware.type.pc";

	[CompilerGenerated]
	private static bool field8655_C;

	[CompilerGenerated]
	private static bool field8656_c;

	public const string field8657_B = "user://sj_args.txt";

	[CompilerGenerated]
	private static float field8658_A = 1f;

	public const float field8659_a = 1.4f;

	[CompilerGenerated]
	private static bool field8660_D;

	[CompilerGenerated]
	private static bool field8661_d;

	[CompilerGenerated]
	private static bool field8662_E;

	[CompilerGenerated]
	private static bool field8663_e;

	[CompilerGenerated]
	private static bool field8664_F;

	[CompilerGenerated]
	private static float field8665_B;

	[CompilerGenerated]
	private static float field8666_b;

	[CompilerGenerated]
	private static float field8667_C;

	[CompilerGenerated]
	private static Action field8668_A;

	[CompilerGenerated]
	private static float field8669_c;

	[CompilerGenerated]
	private static float field8670_D;

	public const float field8671_d = 10f;

	public const float field8672_E = 0.3f;

	private static bool field8673_f;

	private static bool field8674_G;

	private static float[] field8675_A;

	[CompilerGenerated]
	private static float field8676_e = 12f;

	private static float field8677_F;

	public static bool IsMobile
	{
		[CompilerGenerated]
		get
		{
			return field8649_A;
		}
		[CompilerGenerated]
		private set
		{
			field8649_A = value;
		}
	}

	public static bool PhoneBuild
	{
		[CompilerGenerated]
		get
		{
			return field8650_a;
		}
		[CompilerGenerated]
		private set
		{
			field8650_a = value;
		}
	}

	public static bool IsPcHost
	{
		[CompilerGenerated]
		get
		{
			return field8651_B;
		}
		[CompilerGenerated]
		private set
		{
			field8651_B = value;
		}
	}

	public static bool MousePlay
	{
		[CompilerGenerated]
		get
		{
			return field8652_b;
		}
		[CompilerGenerated]
		private set
		{
			field8652_b = value;
		}
	}

	public static bool IsAndroid
	{
		[CompilerGenerated]
		get
		{
			return field8655_C;
		}
		[CompilerGenerated]
		private set
		{
			field8655_C = value;
		}
	}

	public static bool IsIos
	{
		[CompilerGenerated]
		get
		{
			return field8656_c;
		}
		[CompilerGenerated]
		private set
		{
			field8656_c = value;
		}
	}

	public static bool IsDevice
	{
		get
		{
			if (!IsAndroid)
			{
				return IsIos;
			}
			return true;
		}
	}

	public static float UiScale
	{
		[CompilerGenerated]
		get
		{
			return field8658_A;
		}
		[CompilerGenerated]
		private set
		{
			field8658_A = value;
		}
	}

	public static bool NoGpuParticles
	{
		[CompilerGenerated]
		get
		{
			return field8660_D;
		}
		[CompilerGenerated]
		set
		{
			field8660_D = value;
		}
	}

	public static bool NoShadows
	{
		[CompilerGenerated]
		get
		{
			return field8661_d;
		}
		[CompilerGenerated]
		set
		{
			field8661_d = value;
		}
	}

	public static bool PlainLook
	{
		[CompilerGenerated]
		get
		{
			return field8662_E;
		}
		[CompilerGenerated]
		set
		{
			field8662_E = value;
		}
	}

	public static bool FullSize3D
	{
		[CompilerGenerated]
		get
		{
			return field8663_e;
		}
		[CompilerGenerated]
		set
		{
			field8663_e = value;
		}
	}

	public static bool SafeGraphics
	{
		[CompilerGenerated]
		get
		{
			return field8664_F;
		}
		[CompilerGenerated]
		set
		{
			field8664_F = value;
		}
	}

	public static float SafeSide
	{
		[CompilerGenerated]
		get
		{
			return field8665_B;
		}
		[CompilerGenerated]
		private set
		{
			field8665_B = value;
		}
	}

	public static float SafeTop
	{
		[CompilerGenerated]
		get
		{
			return field8666_b;
		}
		[CompilerGenerated]
		private set
		{
			field8666_b = value;
		}
	}

	public static float SafeBottom
	{
		[CompilerGenerated]
		get
		{
			return field8667_C;
		}
		[CompilerGenerated]
		private set
		{
			field8667_C = value;
		}
	}

	public static float SafeLeft
	{
		[CompilerGenerated]
		get
		{
			return field8669_c;
		}
		[CompilerGenerated]
		private set
		{
			field8669_c = value;
		}
	}

	public static float SafeRight
	{
		[CompilerGenerated]
		get
		{
			return field8670_D;
		}
		[CompilerGenerated]
		private set
		{
			field8670_D = value;
		}
	}

	public static bool PaddedInsets
	{
		get
		{
			if (!IsIos)
			{
				return field8673_f;
			}
			return true;
		}
	}

	public static float CanvasPerMm
	{
		[CompilerGenerated]
		get
		{
			return field8676_e;
		}
		[CompilerGenerated]
		private set
		{
			field8676_e = value;
		}
	}

	public static void Method7644_A(InputEvent P_0)
	{
		if (IsMobile && P_0 != null && (long)P_0.Device != -1)
		{
			if (P_0 is InputEventMouseButton { Pressed: not false })
			{
				MousePlay = true;
			}
			else if (P_0 is InputEventScreenTouch { Pressed: not false })
			{
				MousePlay = false;
			}
		}
	}

	public static string[] Method7650_A(string[] P_0)
	{
		List<string> list = new List<string>(P_0 ?? System.Array.Empty<string>());
		try
		{
			if (OS.HasFeature("android") && OS.IsDebugBuild() && Godot.FileAccess.FileExists("user://sj_args.txt"))
			{
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open("user://sj_args.txt", Godot.FileAccess.ModeFlags.Read);
				list.AddRange(fileAccess.GetAsText().Split(new char[4] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries));
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Platform] cannot read user://sj_args.txt: " + ex.Message);
		}
		return list.ToArray();
	}

	public static void Method7651_a(string[] P_0)
	{
		IsAndroid = OS.HasFeature("android");
		IsIos = OS.HasFeature("ios");
		bool num = Method7652_A(P_0, "--mobile");
		bool flag = Method7652_A(P_0, "--pchost");
		PhoneBuild = num || flag || OS.HasFeature("mobile");
		IsPcHost = PhoneBuild && !Method7652_A(P_0, "--no-pchost") && (flag || (IsAndroid && Method7653_A("com.google.android.play.feature.HPE_EXPERIENCE")));
		IsMobile = PhoneBuild && !IsPcHost;
		if (IsMobile)
		{
			UiScale = Method7656_B(P_0);
			Method7690_b(P_0);
		}
		if (IsMobile && (!IsAndroid || Method7653_A("android.hardware.type.pc")))
		{
			Input.EmulateTouchFromMouse = true;
		}
	}

	private static bool Method7652_A(string[] P_0, string P_1)
	{
		if (Method7692_B(P_0, P_1))
		{
			return true;
		}
		string environmentVariable = System.Environment.GetEnvironmentVariable("SJ_ARGS");
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			return Method7692_B(environmentVariable.Split(' ', StringSplitOptions.RemoveEmptyEntries), P_1);
		}
		return false;
	}

	private static bool Method7653_A(string P_0)
	{
		if (!IsAndroid)
		{
			return false;
		}
		try
		{
			if (!Engine.HasSingleton("AndroidRuntime"))
			{
				return false;
			}
			GodotObject godotObject = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject()?.Call("getPackageManager").AsGodotObject();
			if (godotObject == null || JavaClassWrapper.GetException() != null)
			{
				return false;
			}
			bool flag = godotObject.Call("hasSystemFeature", P_0).AsBool();
			return JavaClassWrapper.GetException() == null && flag;
		}
		catch (Exception ex)
		{
			GD.Print("[Platform] system feature " + P_0 + " unknown: " + ex.Message);
			return false;
		}
	}

	private static float Method7656_B(string[] P_0)
	{
		string text = Method7691_a(P_0, "--uiscale");
		if (text == null)
		{
			string environmentVariable = System.Environment.GetEnvironmentVariable("SJ_ARGS");
			if (!string.IsNullOrWhiteSpace(environmentVariable))
			{
				text = Method7691_a(environmentVariable.Split(' ', StringSplitOptions.RemoveEmptyEntries), "--uiscale");
			}
		}
		if (text != null && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return Mathf.Clamp(result, 0.8f, 2f);
		}
		if (!IsDevice)
		{
			return 1.4f;
		}
		int num = DisplayServer.ScreenGetDpi();
		Vector2I vector2I = DisplayServer.ScreenGetSize();
		if (num <= 0 || vector2I.X <= 0 || vector2I.Y <= 0)
		{
			return 1.4f;
		}
		float num2 = (float)Mathf.Min(vector2I.X, vector2I.Y) / (float)num * 25.4f;
		return Mathf.Lerp(1.4f, 1f, Mathf.Clamp((num2 - 70f) / 45f, 0f, 1f));
	}

	public static int Method7667_A()
	{
		if (!IsDevice)
		{
			return 1;
		}
		Vector2I vector2I = DisplayServer.ScreenGetSize();
		int result = Method7668_A(Mathf.Min(vector2I.X, vector2I.Y), Method7669_a());
		if (!IsIos)
		{
			return result;
		}
		return Mathf.Max(result, 0);
	}

	public static int Method7668_A(int P_0, long P_1)
	{
		if (P_1 > 0 && P_1 <= 3300)
		{
			return -1;
		}
		if ((P_0 > 0 && P_0 <= 720) || (P_1 > 0 && P_1 <= 4400))
		{
			return 0;
		}
		return 1;
	}

	public static long Method7669_a()
	{
		try
		{
			Dictionary memoryInfo = OS.GetMemoryInfo();
			if (memoryInfo != null && memoryInfo.ContainsKey("physical"))
			{
				long num = memoryInfo["physical"].AsInt64();
				if (num > 0)
				{
					return num / 1048576;
				}
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Platform] memory size unknown: " + ex.Message);
		}
		try
		{
			if (File.Exists("/proc/meminfo"))
			{
				foreach (string item in File.ReadLines("/proc/meminfo"))
				{
					if (!item.StartsWith("MemTotal:", StringComparison.Ordinal))
					{
						continue;
					}
					string text = "";
					string text2 = item;
					foreach (char c in text2)
					{
						if (c >= '0' && c <= '9')
						{
							text += c;
						}
					}
					if (long.TryParse(text, out var result) && result > 0)
					{
						return result / 1024;
					}
					break;
				}
			}
		}
		catch (Exception ex2)
		{
			GD.Print("[Platform] memory size unknown: " + ex2.Message);
		}
		return 0L;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field8668_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field8668_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field8668_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field8668_A, value, action2);
		}
		while ((object)action != action2);
	}

	public static float Method7682_A(float P_0)
	{
		if (!PaddedInsets)
		{
			return SafeLeft;
		}
		return Mathf.Max(0f, SafeLeft + 10f - P_0);
	}

	public static float Method7683_a(float P_0)
	{
		if (!PaddedInsets)
		{
			return SafeRight;
		}
		return Mathf.Max(0f, SafeRight + 10f - P_0);
	}

	private static void Method7685_B()
	{
		if (!field8674_G && IsIos)
		{
			field8674_G = true;
			DisplayServer.ScreenSetOrientation(DisplayServer.ScreenOrientation.ReverseLandscape);
			GD.Print("[Platform] iPhone with a notch: screen locked, notch on the left");
		}
	}

	public static bool Method7686_A(Window P_0)
	{
		if (!IsMobile || P_0 == null)
		{
			return false;
		}
		float value = 0f;
		float value2 = 0f;
		float num = 0f;
		float value3 = 0f;
		Vector2I value4 = DisplayServer.WindowGetSize();
		if (value4.X <= 0 || value4.Y <= 0)
		{
			return false;
		}
		if (field8675_A != null)
		{
			value = field8675_A[0];
			value2 = field8675_A[1];
			num = field8675_A[2];
			value3 = field8675_A[3];
		}
		else if (IsDevice)
		{
			Rect2I displaySafeArea = DisplayServer.GetDisplaySafeArea();
			if (displaySafeArea.Size.X > 0 && displaySafeArea.Size.Y > 0)
			{
				value = displaySafeArea.Position.X;
				value2 = displaySafeArea.Position.Y;
				num = value4.X - displaySafeArea.End.X;
				value3 = value4.Y - displaySafeArea.End.Y;
			}
		}
		float num2 = 1f / Mathf.Max(0.01f, P_0.GetFinalTransform().X.X);
		CanvasPerMm = Mathf.Clamp(Method7689_b() * num2, 6f, 20f);
		float num3 = Mathf.Clamp(Mathf.Max(value, num), 0f, (float)value4.X * 0.2f) * num2;
		float num4 = Mathf.Clamp(value2, 0f, (float)value4.Y * 0.2f) * num2;
		float num5 = Mathf.Clamp(value3, 0f, (float)value4.Y * 0.2f) * num2;
		float num6 = num3;
		float num7 = num3;
		if (PaddedInsets)
		{
			num5 = 0f;
			if (num3 > 0.5f)
			{
				num7 = num3 * 0.3f;
				Method7685_B();
			}
		}
		if (Mathf.Abs(num3 - SafeSide) < 0.5f && Mathf.Abs(num4 - SafeTop) < 0.5f && Mathf.Abs(num5 - SafeBottom) < 0.5f && Mathf.Abs(num6 - SafeLeft) < 0.5f && Mathf.Abs(num7 - SafeRight) < 0.5f)
		{
			return false;
		}
		SafeSide = num3;
		SafeTop = num4;
		SafeBottom = num5;
		SafeLeft = num6;
		SafeRight = num7;
		GD.Print($"[Platform] safe area: side {num3:0} (left {num6:0} right {num7:0}) top {num4:0} bottom {num5:0} canvas px (window {value4}, insets l{value:0} t{value2:0} r{num:0} b{value3:0} px)");
		Type814_X.Method6304_A(field8668_A, delegate(Action action)
		{
			action();
		});
		return true;
	}

	public static float Method7689_b()
	{
		if (IsDevice)
		{
			int num = DisplayServer.ScreenGetDpi();
			if (num > 0)
			{
				return (float)num / 25.4f;
			}
		}
		Vector2I vector2I = DisplayServer.WindowGetSize();
		float num2 = ((field8677_F > 20f) ? field8677_F : ((UiScale < 1.1f) ? 114f : 65f));
		return Mathf.Max(1f, Mathf.Min(vector2I.X, vector2I.Y)) / num2;
	}

	private static void Method7690_b(string[] P_0)
	{
		string environmentVariable = System.Environment.GetEnvironmentVariable("SJ_ARGS");
		field8673_f = Method7692_B(P_0, "--iosinsets") || (!string.IsNullOrWhiteSpace(environmentVariable) && Method7692_B(environmentVariable.Split(' ', StringSplitOptions.RemoveEmptyEntries), "--iosinsets"));
		string text = Method7691_a(P_0, "--phone-mm");
		if (text == null)
		{
			string environmentVariable2 = System.Environment.GetEnvironmentVariable("SJ_ARGS");
			if (!string.IsNullOrWhiteSpace(environmentVariable2))
			{
				text = Method7691_a(environmentVariable2.Split(' ', StringSplitOptions.RemoveEmptyEntries), "--phone-mm");
			}
		}
		if (text != null)
		{
			float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out field8677_F);
		}
		string text2 = Method7691_a(P_0, "--safearea");
		if (text2 == null)
		{
			string environmentVariable3 = System.Environment.GetEnvironmentVariable("SJ_ARGS");
			if (!string.IsNullOrWhiteSpace(environmentVariable3))
			{
				text2 = Method7691_a(environmentVariable3.Split(' ', StringSplitOptions.RemoveEmptyEntries), "--safearea");
			}
		}
		if (text2 != null)
		{
			string[] array = text2.Split(',');
			float[] array2 = new float[4];
			for (int i = 0; i < 4 && i < array.Length; i++)
			{
				float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out array2[i]);
			}
			field8675_A = array2;
		}
	}

	private static string Method7691_a(string[] P_0, string P_1)
	{
		if (P_0 == null)
		{
			return null;
		}
		for (int i = 0; i + 1 < P_0.Length; i++)
		{
			if (string.Equals(P_0[i], P_1, StringComparison.OrdinalIgnoreCase))
			{
				return P_0[i + 1];
			}
		}
		return null;
	}

	private static bool Method7692_B(string[] P_0, string P_1)
	{
		if (P_0 == null)
		{
			return false;
		}
		for (int i = 0; i < P_0.Length; i++)
		{
			if (string.Equals(P_0[i], P_1, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
