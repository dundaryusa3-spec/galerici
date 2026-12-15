using System;
using Godot;
using Recovered_B;

namespace Recovered_a;

public static class Type781_V
{
	public const string field7301_A = "https://forms.gle/aYsfQhBaXKq9YEA57";

	public static Action<string> field7302_A;

	public static bool Available
	{
		get
		{
			if (field7302_A == null)
			{
				if (Type976_p.IsIos)
				{
					return !Type1045_v.Active;
				}
				return false;
			}
			return true;
		}
	}

	public static void Method5971_A()
	{
		GD.Print("[BugReport] form: https://forms.gle/aYsfQhBaXKq9YEA57");
		if (field7302_A != null)
		{
			field7302_A("https://forms.gle/aYsfQhBaXKq9YEA57");
			return;
		}
		try
		{
			OS.ShellOpen("https://forms.gle/aYsfQhBaXKq9YEA57");
		}
		catch (Exception ex)
		{
			GD.PushWarning("[BugReport] cannot open the form: " + ex.Message);
		}
	}
}
