using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Godot;
using Recovered_a;

namespace Recovered_B;

public static class Type979_Q
{

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type981_a
	{
		public Dictionary<string, string> field8717_A;
	}

	public static string field8702_A = "user://play_trail.txt";

	public static bool field8703_A = true;

	public const double field8704_A = 10.0;

	private const int field8705_A = 6;

	[CompilerGenerated]
	private static string field8706_a = "";

	private static readonly List<string> field8707_A = new List<string>();

	private static bool field8708_a;

	private static bool field8709_B;

	private static ulong field8710_A;

	private static int field8711_a;

	private static double field8712_a = 10.0;

	public static Func<long, string> field8713_A;

	private static readonly string[] field8714_A = new string[17]
	{
		"tidak diketahui", "keluar sendiri", "dimatikan sinyal", "memori rendah", "crash", "crash native", "macet (ANR)", "gagal mulai", "izin berubah", "boros sumber daya",
		"diminta pengguna", "dihentikan pengguna", "dependensi mati", "lain-lain", "freezer", "status paket berubah", "paket diperbarui"
	};

	public static string Last
	{
		[CompilerGenerated]
		get
		{
			return field8706_a;
		}
		[CompilerGenerated]
		private set
		{
			field8706_a = value;
		}
	}

	public static IReadOnlyList<string> Steps => field8707_A;

	private static void Method7715_A(string P_0)
	{
		GD.Print("[Trail] " + P_0);
	}

	public static void Method7716_A()
	{
		field8707_A.Clear();
		field8708_a = false;
		field8709_B = false;
		field8711_a = 0;
		field8712_a = 10.0;
		Last = "";
		if (!field8703_A)
		{
			return;
		}
		try
		{
			if (Godot.FileAccess.FileExists(field8702_A))
			{
				Type981_a type981_a = default(Type981_a);
				type981_a.field8717_A = new Dictionary<string, string>();
				using (Godot.FileAccess fileAccess = Godot.FileAccess.Open(field8702_A, Godot.FileAccess.ModeFlags.Read))
				{
					string[] array = fileAccess.GetAsText().Split('\n');
					foreach (string text in array)
					{
						int num = text.IndexOf('=');
						if (num > 0)
						{
							type981_a.field8717_A[text.Substring(0, num).Trim()] = text.Substring(num + 1).Trim();
						}
					}
				}
				if (Method7730_A("open", ref type981_a) == "1" && Method7730_A("steps", ref type981_a) != "")
				{
					long.TryParse(Method7730_A("at", ref type981_a), out var result);
					string text2 = Method7723_A(result);
					Last = $"{Method7730_A("steps", ref type981_a)} · +{Method7730_A("since", ref type981_a)} dtk · main {Method7730_A("up", ref type981_a)} mnt · {((text2 == "") ? "" : (text2 + " · "))}{Method7730_A("mem", ref type981_a)} · peringatan memori {Method7730_A("warn", ref type981_a)}x · {Method7730_A("gfx", ref type981_a)} · {Method7730_A("device", ref type981_a)} · versi {Method7730_A("version", ref type981_a)}";
				}
				else if (Method7730_A("shown", ref type981_a) == "0" && Method7730_A("last", ref type981_a) != "")
				{
					Last = Method7730_A("last", ref type981_a);
				}
			}
		}
		catch (Exception ex)
		{
			Method7715_A("not read: " + ex.Message);
		}
		if (Last != "")
		{
			Method7715_A("the run before this one ended without closing: " + Last);
		}
		Method7727_D();
	}

	public static void Method7717_a()
	{
		if (!(Last == ""))
		{
			Last = "";
			Method7727_D();
		}
	}

	public static void Method7718_a(string P_0)
	{
		if (field8703_A && !string.IsNullOrEmpty(P_0))
		{
			P_0 = P_0.Replace('\n', ' ').Replace('=', ':');
			if (P_0.Length > 48)
			{
				P_0 = P_0.Substring(0, 48);
			}
			field8707_A.Add(P_0);
			if (field8707_A.Count > 6)
			{
				field8707_A.RemoveAt(0);
			}
			field8710_A = Time.GetTicksMsec();
			field8708_a = true;
			field8712_a = 10.0;
			Method7727_D();
		}
	}

	public static void Method7719_A(double P_0)
	{
		if (field8703_A && field8708_a && !field8709_B && !((field8712_a -= P_0) > 0.0))
		{
			field8712_a = 10.0;
			Method7727_D();
		}
	}

	public static void Method7720_A(bool P_0)
	{
		if (field8703_A && field8709_B != P_0)
		{
			field8709_B = P_0;
			if (!P_0)
			{
				field8712_a = 10.0;
			}
			if (field8708_a)
			{
				Method7727_D();
			}
		}
	}

	public static void Method7721_B()
	{
		if (field8703_A)
		{
			field8711_a++;
			Method7715_A("the system warns about memory (" + field8711_a + "): " + Method7724_C());
			if (field8708_a && !field8709_B)
			{
				Method7727_D();
			}
		}
	}

	public static void Method7722_b()
	{
		if (field8703_A && field8708_a)
		{
			field8708_a = false;
			Method7727_D();
		}
	}

	private static string Method7723_A(long P_0)
	{
		try
		{
			if (field8713_A != null)
			{
				return field8713_A(P_0) ?? "";
			}
			if (!Type976_p.IsAndroid || !Engine.HasSingleton("AndroidRuntime"))
			{
				return "";
			}
			GodotObject obj = Engine.GetSingleton("AndroidRuntime").Call("getApplicationContext").AsGodotObject()?.Call("getSystemService", "activity").AsGodotObject();
			string packageId = Type769_s.PackageId;
			GodotObject godotObject = obj?.Call("getHistoricalProcessExitReasons", packageId, 0, 8).AsGodotObject();
			if (JavaClassWrapper.GetException() != null || godotObject == null)
			{
				return "";
			}
			int num = godotObject.Call("size").AsInt32();
			for (int i = 0; i < num; i++)
			{
				GodotObject godotObject2 = godotObject.Call("get", i).AsGodotObject();
				if (godotObject2 != null && !(godotObject2.Call("getProcessName").AsString() != packageId))
				{
					long num2 = godotObject2.Call("getTimestamp").AsInt64() / 1000;
					if (P_0 > 0 && num2 < P_0 - 5)
					{
						break;
					}
					int num3 = godotObject2.Call("getReason").AsInt32();
					int value = godotObject2.Call("getStatus").AsInt32();
					int num4 = godotObject2.Call("getImportance").AsInt32();
					string text = godotObject2.Call("getDescription").AsString() ?? "";
					text = text.Replace('\n', ' ').Replace('=', ':').Replace('·', ' ')
						.Trim();
					if (text.Length > 60)
					{
						text = text.Substring(0, 60);
					}
					JavaClassWrapper.GetException();
					string value2 = ((num3 >= 0 && num3 < field8714_A.Length) ? field8714_A[num3] : ("nomor " + num3));
					return $"sebab {value2}, status {value}, {((num4 <= 100) ? "depan" : ("latar " + num4))}{((text == "") ? "" : (", " + text))}";
				}
			}
			JavaClassWrapper.GetException();
			return "sebab ?";
		}
		catch (Exception ex)
		{
			Method7715_A("the system was not asked why: " + ex.Message);
			return "";
		}
	}

	public static string Method7724_C()
	{
		long num = -1L;
		long value = 0L;
		long num2 = -1L;
		long value2 = -1L;
		try
		{
			if (File.Exists("/proc/self/status"))
			{
				foreach (string item in File.ReadLines("/proc/self/status"))
				{
					if (item.StartsWith("VmRSS:", StringComparison.Ordinal))
					{
						num = Method7725_B(item) / 1024;
					}
					else if (item.StartsWith("VmSwap:", StringComparison.Ordinal))
					{
						value = Method7725_B(item) / 1024;
					}
				}
			}
			if (File.Exists("/proc/meminfo"))
			{
				foreach (string item2 in File.ReadLines("/proc/meminfo"))
				{
					if (item2.StartsWith("MemTotal:", StringComparison.Ordinal))
					{
						num2 = Method7725_B(item2) / 1024;
					}
					else if (item2.StartsWith("MemAvailable:", StringComparison.Ordinal))
					{
						value2 = Method7725_B(item2) / 1024;
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		long value3 = -1L;
		long value4 = -1L;
		try
		{
			value3 = (long)(OS.GetStaticMemoryUsage() / 1048576);
			value4 = (long)(Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed) / 1048576.0);
		}
		catch (Exception)
		{
		}
		string value5 = ((num < 0) ? "game ? MB" : $"game {num} MB (swap {value})");
		string value6 = ((num2 < 0) ? "HP ?" : $"HP sisa {value2} dari {num2} MB");
		return $"{value5}, {value6}, mesin {value3}, video {value4}";
	}

	private static long Method7725_B(string P_0)
	{
		long num = 0L;
		foreach (char c in P_0)
		{
			if (c >= '0' && c <= '9')
			{
				num = num * 10 + (c - 48);
			}
		}
		return num;
	}

	private static string Method7726_c()
	{
		try
		{
			Type1039_U settings = Type841_x.Settings;
			return (settings == null) ? "grafis ?" : $"grafis {settings.Quality}{(settings.Fps30 ? " 30fps" : "")}{(Type976_p.SafeGraphics ? " aman" : "")}";
		}
		catch (Exception)
		{
			return "grafis ?";
		}
	}

	private static void Method7727_D()
	{
		if (!field8703_A)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("version=").Append(Type873_d.Method6882_a()).Append('\n');
			stringBuilder.Append("open=").Append((field8708_a && !field8709_B) ? "1" : "0").Append('\n');
			stringBuilder.Append("steps=").Append(string.Join(" > ", field8707_A)).Append('\n');
			stringBuilder.Append("since=").Append((Time.GetTicksMsec() - field8710_A) / 1000).Append('\n');
			stringBuilder.Append("up=").Append(Time.GetTicksMsec() / 60000).Append('\n');
			stringBuilder.Append("at=").Append((long)Time.GetUnixTimeFromSystem()).Append('\n');
			stringBuilder.Append("mem=").Append(Method7724_C()).Append('\n');
			stringBuilder.Append("warn=").Append(field8711_a).Append('\n');
			stringBuilder.Append("gfx=").Append(Method7726_c()).Append('\n');
			stringBuilder.Append("device=").Append(Loader.Method6915_B().Replace('\n', ' ')).Append('\n');
			stringBuilder.Append("shown=").Append((Last == "") ? "1" : "0").Append('\n');
			if (Last != "")
			{
				stringBuilder.Append("last=").Append(Last.Replace('\n', ' ')).Append('\n');
			}
			string text = ProjectSettings.GlobalizePath(field8702_A);
			string text2 = text + ".tmp";
			File.WriteAllText(text2, stringBuilder.ToString());
			File.Move(text2, text, overwrite: true);
		}
		catch (Exception ex)
		{
			Method7715_A("not written: " + ex.Message);
		}
	}

	[Type842_Y(-50)]
	private static void Method7728_A(GameRoot P_0)
	{
		P_0.A(delegate(GameRoot.Screen screen)
		{
			Method7718_a("layar " + screen);
		});
	}

	[CompilerGenerated]
	private static string Method7730_A(string P_0, ref Type981_a P_1)
	{
		if (!P_1.field8717_A.TryGetValue(P_0, out var value))
		{
			return "";
		}
		return value;
	}
}
