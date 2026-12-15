using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;

namespace Recovered_B;

public static class Type873_d
{
	public static string field7951_A = "user://boot_trail.txt";

	[CompilerGenerated]
	private static string field7952_a = "";

	[CompilerGenerated]
	private static string field7953_B = "";

	private static readonly Dictionary<string, int> field7954_A = new Dictionary<string, int>();

	private static readonly HashSet<string> field7955_A = new HashSet<string>();

	private static readonly HashSet<string> field7956_a = new HashSet<string>();

	private static bool field7957_A;

	private static string field7958_b;

	public static string DiedAt
	{
		[CompilerGenerated]
		get
		{
			return field7952_a;
		}
		[CompilerGenerated]
		private set
		{
			field7952_a = value;
		}
	}

	public static string Stage
	{
		[CompilerGenerated]
		get
		{
			return field7953_B;
		}
		[CompilerGenerated]
		private set
		{
			field7953_B = value;
		}
	}

	public static int Method6878_A(string P_0)
	{
		if (!field7954_A.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return value;
	}

	public static string Method6879_A()
	{
		List<string> list = new List<string>();
		foreach (var (text2, num2) in field7954_A)
		{
			list.Add(text2 + " x" + num2);
		}
		list.Sort(StringComparer.Ordinal);
		return string.Join(", ", list);
	}

	public static void Method6880_a(string P_0)
	{
		if (field7956_a.Add(P_0))
		{
			Method6887_C();
		}
	}

	public static bool Method6881_B(string P_0)
	{
		return field7956_a.Contains(P_0);
	}

	internal static string Method6882_a()
	{
		if (field7958_b != null)
		{
			return field7958_b;
		}
		string text = "";
		string text2 = "";
		try
		{
			text = ProjectSettings.GetSetting("application/config/version", "").AsString();
		}
		catch (Exception)
		{
		}
		try
		{
			text2 = typeof(Type873_d).Module.ModuleVersionId.ToString("N").Substring(0, 8);
		}
		catch (Exception)
		{
		}
		return field7958_b = text + "/" + Engine.GetVersionInfo()["string"].AsString() + "/" + text2;
	}

	public static void Method6883_B()
	{
		field7954_A.Clear();
		field7955_A.Clear();
		field7956_a.Clear();
		field7957_A = false;
		DiedAt = "";
		Stage = "";
		try
		{
			if (FileAccess.FileExists(field7951_A))
			{
				using FileAccess fileAccess = FileAccess.Open(field7951_A, FileAccess.ModeFlags.Read);
				string text = "";
				string text2 = "";
				string[] array = fileAccess.GetAsText().Split('\n');
				for (int i = 0; i < array.Length; i++)
				{
					string text3 = array[i].Trim();
					int num = text3.IndexOf('=');
					if (num > 0)
					{
						string text4 = text3.Substring(0, num);
						string text5 = text3.Substring(num + 1);
						int result;
						if (text4 == "version")
						{
							text = text5;
						}
						else if (text4 == "stage")
						{
							text2 = text5;
						}
						else if (text4.StartsWith("died.") && int.TryParse(text5, out result) && result > 0)
						{
							field7954_A[text4.Substring(5)] = result;
						}
						else if (text4.StartsWith("kept."))
						{
							field7956_a.Add(text4.Substring(5));
						}
					}
				}
				if (text != Method6882_a())
				{
					field7954_A.Clear();
					field7956_a.Clear();
				}
				else if (text2 != "")
				{
					DiedAt = text2;
					field7954_A[text2] = Method6878_A(text2) + 1;
				}
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Boot] trail not read: " + ex.Message);
		}
		if (DiedAt != "")
		{
			GD.Print($"[Boot] the run before this one stopped in stage '{DiedAt}' ({Method6878_A(DiedAt)} time(s) in this version)");
		}
		Method6887_C();
	}

	public static void Method6884_b(string P_0)
	{
		Stage = P_0 ?? "";
		if (Stage != "")
		{
			field7955_A.Add(Stage);
		}
		Method6887_C();
	}

	public static void Method6885_b()
	{
		foreach (string item in field7955_A)
		{
			field7954_A.Remove(item);
		}
		field7955_A.Clear();
		Method6884_b("");
	}

	public static void Method6886_A(bool P_0)
	{
		if (field7957_A != P_0)
		{
			field7957_A = P_0;
			if (Stage != "")
			{
				Method6887_C();
			}
		}
	}

	private static void Method6887_C()
	{
		try
		{
			using FileAccess fileAccess = FileAccess.Open(field7951_A, FileAccess.ModeFlags.Write);
			if (fileAccess == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("version=").Append(Method6882_a()).Append('\n');
			if (Stage != "" && !field7957_A)
			{
				stringBuilder.Append("stage=").Append(Stage).Append('\n');
			}
			foreach (var (value, value2) in field7954_A)
			{
				stringBuilder.Append("died.").Append(value).Append('=')
					.Append(value2)
					.Append('\n');
			}
			foreach (string item in field7956_a)
			{
				stringBuilder.Append("kept.").Append(item).Append("=1\n");
			}
			fileAccess.StoreString(stringBuilder.ToString());
			fileAccess.Flush();
		}
		catch (Exception ex)
		{
			GD.Print("[Boot] trail not written: " + ex.Message);
		}
	}
}
