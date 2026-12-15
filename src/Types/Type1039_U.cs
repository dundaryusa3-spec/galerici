using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using Godot;
using Recovered_a;

namespace Recovered_B;

public sealed class Type1039_U
{

	[CompilerGenerated]
	private float field10958_A = 0.9f;

	[CompilerGenerated]
	private float field10959_a = 0.55f;

	[CompilerGenerated]
	private float field10960_B = 0.9f;

	[CompilerGenerated]
	private float field10961_b = 0.6f;

	[CompilerGenerated]
	private float field10962_C = 0.85f;

	[CompilerGenerated]
	private bool field10963_A;

	[CompilerGenerated]
	private bool field10964_a = true;

	[CompilerGenerated]
	private int field10965_A = 2;

	public const int field10966_a = -1;

	[CompilerGenerated]
	private bool field10967_B;

	[CompilerGenerated]
	private int field10968_B = 1;

	public const int field10969_b = 1;

	[CompilerGenerated]
	private bool field10970_b = true;

	[CompilerGenerated]
	private bool field10971_C = true;

	[CompilerGenerated]
	private bool field10972_c;

	[CompilerGenerated]
	private bool field10973_D;

	[CompilerGenerated]
	private bool field10974_d;

	[CompilerGenerated]
	private bool field10975_E = true;

	[CompilerGenerated]
	private float field10976_c = 1f;

	[CompilerGenerated]
	private string field10977_A = "";

	[CompilerGenerated]
	private bool field10978_e;

	private const string field10979_a = "user://settings.json";

	[CompilerGenerated]
	private static Action field10980_A;

	private static readonly JsonSerializerOptions field10981_A = Type992_T.Method7830_A(true);

	public float MasterVolume
	{
		[CompilerGenerated]
		get
		{
			return field10958_A;
		}
		[CompilerGenerated]
		set
		{
			field10958_A = value;
		}
	}

	public float MusicVolume
	{
		[CompilerGenerated]
		get
		{
			return field10959_a;
		}
		[CompilerGenerated]
		set
		{
			field10959_a = value;
		}
	}

	public float SfxVolume
	{
		[CompilerGenerated]
		get
		{
			return field10960_B;
		}
		[CompilerGenerated]
		set
		{
			field10960_B = value;
		}
	}

	public float AmbienceVolume
	{
		[CompilerGenerated]
		get
		{
			return field10961_b;
		}
		[CompilerGenerated]
		set
		{
			field10961_b = value;
		}
	}

	public float VoiceVolume
	{
		[CompilerGenerated]
		get
		{
			return field10962_C;
		}
		[CompilerGenerated]
		set
		{
			field10962_C = value;
		}
	}

	public bool Fullscreen
	{
		[CompilerGenerated]
		get
		{
			return field10963_A;
		}
		[CompilerGenerated]
		set
		{
			field10963_A = value;
		}
	}

	public bool VSync
	{
		[CompilerGenerated]
		get
		{
			return field10964_a;
		}
		[CompilerGenerated]
		set
		{
			field10964_a = value;
		}
	}

	public int Quality
	{
		[CompilerGenerated]
		get
		{
			return field10965_A;
		}
		[CompilerGenerated]
		set
		{
			field10965_A = value;
		}
	}

	public static int QualityMin
	{
		get
		{
			if (!Type976_p.PhoneBuild)
			{
				return 0;
			}
			return -1;
		}
	}

	public bool Fps30
	{
		[CompilerGenerated]
		get
		{
			return field10967_B;
		}
		[CompilerGenerated]
		set
		{
			field10967_B = value;
		}
	}

	public int FpsRev
	{
		[CompilerGenerated]
		get
		{
			return field10968_B;
		}
		[CompilerGenerated]
		set
		{
			field10968_B = value;
		}
	}

	[JsonIgnore]
	public int FrameCap
	{
		get
		{
			if (!Fps30)
			{
				return 120;
			}
			return 30;
		}
	}

	public bool ScreenShake
	{
		[CompilerGenerated]
		get
		{
			return field10970_b;
		}
		[CompilerGenerated]
		set
		{
			field10970_b = value;
		}
	}

	public bool ShowTutorial
	{
		[CompilerGenerated]
		get
		{
			field10971_C = false;
            return field10971_C;
		}
		[CompilerGenerated]
		set
		{
			field10971_C = false;
		}
	}

	public bool BeginnerSeen
	{
		[CompilerGenerated]
		get
		{
			return field10972_c;
		}
		[CompilerGenerated]
		set
		{
			field10972_c = value;
		}
	}

	public bool SignInAsked
	{
		[CompilerGenerated]
		get
		{
			return field10973_D;
		}
		[CompilerGenerated]
		set
		{
			field10973_D = value;
		}
	}

	public bool SupportShown
	{
		[CompilerGenerated]
		get
		{
			return field10974_d;
		}
		[CompilerGenerated]
		set
		{
			field10974_d = value;
		}
	}

	public bool PullTabKeys
	{
		[CompilerGenerated]
		get
		{
			return field10975_E;
		}
		[CompilerGenerated]
		set
		{
			field10975_E = value;
		}
	}

	public float UiScale
	{
		[CompilerGenerated]
		get
		{
			return field10976_c;
		}
		[CompilerGenerated]
		set
		{
			field10976_c = value;
		}
	}

	public string Language
	{
		[CompilerGenerated]
		get
		{
			return field10977_A;
		}
		[CompilerGenerated]
		set
		{
			field10977_A = value;
		}
	}

	public bool LanguageAsked
	{
		[CompilerGenerated]
		get
		{
			return field10978_e;
		}
		[CompilerGenerated]
		set
		{
			field10978_e = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void A(Action P_0)
	{
		Action action = field10980_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field10980_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void a(Action P_0)
	{
		Action action = field10980_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field10980_A, value, action2);
		}
		while ((object)action != action2);
	}

	public static Type1039_U Method9901_A()
	{
		try
		{
			if (FileAccess.FileExists("user://settings.json"))
			{
				using FileAccess fileAccess = FileAccess.Open("user://settings.json", FileAccess.ModeFlags.Read);
				string asText = fileAccess.GetAsText();
				Type1039_U type1039_U = JsonSerializer.Deserialize<Type1039_U>(asText, field10981_A);
				if (type1039_U != null)
				{
					if (!asText.Contains("\"FpsRev\""))
					{
						type1039_U.FpsRev = 0;
					}
					if (type1039_U.FpsRev < 1)
					{
						if (Type976_p.IsIos)
						{
							type1039_U.Fps30 = true;
						}
						type1039_U.FpsRev = 1;
					}
					return type1039_U;
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Settings] load failed: " + ex.Message);
		}
		return Method9902_a();
	}

	public static Type1039_U Method9902_a()
	{
		return new Type1039_U
		{
			Quality = (Type976_p.PhoneBuild ? Type976_p.Method7667_A() : 2),
			Fps30 = Type976_p.IsIos
		};
	}

	public void Method9903_B()
	{
		try
		{
			Type1041_u.Method9933_a("user://settings.json", JsonSerializer.Serialize(this, field10981_A));
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Settings] save failed: " + ex.Message);
		}
	}

	public void Method9904_b()
	{
		if (!Type1045_v.Active && !Type976_p.PhoneBuild)
		{
			DisplayServer.WindowMode windowMode = (DisplayServer.WindowMode)(Fullscreen ? 3 : 0);
			if (DisplayServer.WindowGetMode() != windowMode && (windowMode != DisplayServer.WindowMode.Windowed || DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Maximized))
			{
				DisplayServer.WindowSetMode(windowMode);
			}
			DisplayServer.WindowSetVsyncMode((DisplayServer.VSyncMode)(VSync ? 1 : 0));
		}
		if (true)
		{
			Engine.MaxFps = FrameCap;
		}
		Type841_x.Audio?.Method554_A(this);
		Type814_X.Method6304_A(field10980_A, delegate(Action P_0)
		{
			P_0();
		});
	}
}
