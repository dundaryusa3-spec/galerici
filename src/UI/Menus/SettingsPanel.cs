using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

[ScriptPath("res://src/UI/Menus/SettingsPanel.cs")]
public class SettingsPanel : Type1422_Q
{
	public class Type1632_A : Type1423_A
	{
		public static readonly StringName field14854_A = "QualityIndex";

		public static readonly StringName field14855_a = "Build";

		public static readonly StringName field14856_B = "_ExitTree";

		public static readonly StringName field14857_b = "ApplyLive";

		public static readonly StringName field14858_C = "OnSettingsChanged";

		public static readonly StringName field14859_c = "KeepGraphics";

		public static readonly StringName field14860_D = "ResetDefaults";

		public static readonly StringName field14861_d = "Save";

		public static readonly StringName field14862_E = "OnClosed";
	}

	public class Type1633_a : Type1424_a
	{
		public static readonly StringName field14863_A = "_saved";

		public static readonly StringName field14864_a = "_syncing";

		public static readonly StringName field14865_B = "_qualityHint";
	}

	public class Type1634_B : Type1425_B
	{
	}


	private static readonly string[] field14845_A = new string[3]
	{
		Type870_c.Method6860_d("Rendah"),
		Type870_c.Method6860_d("Sedang"),
		Type870_c.Method6860_d("Tinggi")
	};

	private static readonly string[] field14846_a = new string[3]
	{
		Type870_c.Method6860_d("Paling ringan — cocok untuk laptop lama."),
		Type870_c.Method6860_d("Seimbang antara tampilan dan kelancaran."),
		Type870_c.Method6860_d("Bayangan halus dan cahaya lampu penuh.")
	};

	private static readonly string[] field14847_B = new string[4]
	{
		Type870_c.Method6860_d("Hemat"),
		Type870_c.Method6860_d("Rendah"),
		Type870_c.Method6860_d("Sedang"),
		Type870_c.Method6860_d("Tinggi")
	};

	private static readonly string[] field14848_b = new string[4]
	{
		Type870_c.Method6860_d("Paling ringan, gambar lebih kasar."),
		Type870_c.Method6860_d("Ringan, tanpa bayangan."),
		Type870_c.Method6860_d("Seimbang: tampilan dan kelancaran."),
		Type870_c.Method6860_d("Paling tajam, lebih berat.")
	};

	private Type1039_U field14849_A;

	private bool field14850_A;

	private bool field14851_a;

	private readonly List<Action<bool>> field14852_A = new List<Action<bool>>();

	private Label field14853_A;

	private static string[] QualityNames => Array.ConvertAll(Type976_p.PhoneBuild ? field14847_B : field14845_A, (string P_0) => Type870_c.Method6861_a("grafis", P_0));

	private static string[] QualityHints => Array.ConvertAll(Type976_p.PhoneBuild ? field14848_b : field14846_a, Type870_c.Method6855_b);

	private static int QualityFirst => Type1039_U.QualityMin;

	private static int Method15193_A(int P_0)
	{
		return Mathf.Clamp(P_0, QualityFirst, 2) - QualityFirst;
	}

	public SettingsPanel()
	{
		field13976_A = (Type976_p.PhoneBuild ? 1480 : 1000);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1039_U type1039_U = Type841_x.Settings ?? new Type1039_U();
		field14849_A = Method15205_A(type1039_U);
		P_0.AddThemeConstantOverride("separation", 10);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("PENGATURAN"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		bool phoneBuild = Type976_p.PhoneBuild;
		Control node = Type1613_A.Method15102_A(Type870_c.Method6855_b("Suara"));
		if (!phoneBuild)
		{
			P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.AddChild(Method15197_A(Type870_c.Method6855_b("Volume Utama"), Type1472_V.Kind.Bell, () => Type841_x.Settings.MasterVolume, delegate(float masterVolume)
		{
			Type841_x.Settings.MasterVolume = masterVolume;
		}, "ui_tab", null), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method15197_A(Type870_c.Method6855_b("Musik"), Type1472_V.Kind.Play, () => Type841_x.Settings.MusicVolume, delegate(float musicVolume)
		{
			Type841_x.Settings.MusicVolume = musicVolume;
		}, "ui_hover", null), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method15197_A(Type870_c.Method6855_b("Efek Suara"), Type1472_V.Kind.Bolt, () => Type841_x.Settings.SfxVolume, delegate(float sfxVolume)
		{
			Type841_x.Settings.SfxVolume = sfxVolume;
		}, "ui_tab", null), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method15197_A(Type870_c.Method6855_b("Suasana Toko"), Type1472_V.Kind.Home, () => Type841_x.Settings.AmbienceVolume, delegate(float ambienceVolume)
		{
			Type841_x.Settings.AmbienceVolume = ambienceVolume;
		}, "ui_hover", null), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method15197_A(Type870_c.Method6855_b("Suara Pelanggan"), Type1472_V.Kind.Person, () => Type841_x.Settings.VoiceVolume, delegate(float voiceVolume)
		{
			Type841_x.Settings.VoiceVolume = voiceVolume;
		}, "ui_hover", delegate
		{
			Type841_x.Audio?.Method585_A("bapak", "greet_1");
		}), forceReadableName: false, InternalMode.Disabled);
		if (!phoneBuild)
		{
			P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(44);
		if (!phoneBuild)
		{
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(6);
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer2.AddChild(Type1613_A.Method15102_A(Type870_c.Method6855_b("Tampilan")), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Method15198_A(Type870_c.Method6855_b("Layar Penuh"), Type870_c.Method6855_b("Bisa juga dengan tombol F11"), () => Type841_x.Settings.Fullscreen, delegate(bool fullscreen)
			{
				Type841_x.Settings.Fullscreen = fullscreen;
			}), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Method15198_A("VSync", Type870_c.Method6855_b("Gerakan lebih halus tanpa layar sobek"), () => Type841_x.Settings.VSync, delegate(bool vSync)
			{
				Type841_x.Settings.VSync = vSync;
			}), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(6);
		vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer3.AddChild(Type1613_A.Method15102_A(Type870_c.Method6855_b("Permainan")), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(Method15198_A(Type870_c.Method6855_b("Getaran Layar"), Type870_c.Method6855_b("Guncangan kecil saat salah langkah"), () => Type841_x.Settings.ScreenShake, delegate(bool screenShake)
		{
			Type841_x.Settings.ScreenShake = screenShake;
		}), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(Method15198_A(Type870_c.Method6855_b("Petunjuk Tutorial"), Type870_c.Method6855_b("Kartu petunjuk untuk hal-hal baru"), () => Type841_x.Settings.ShowTutorial, delegate(bool showTutorial)
		{
			Type841_x.Settings.ShowTutorial = showTutorial;
		}), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(Method15198_A(Type870_c.Method6855_b("Tombol Cabut Baterai"), Type870_c.Method6855_b("Tombol bonus. Di WNI selalu ada"), () => Type841_x.Settings.PullTabKeys, delegate(bool pullTabKeys)
		{
			Type841_x.Settings.PullTabKeys = pullTabKeys;
		}), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (phoneBuild)
		{
			VBoxContainer vBoxContainer4 = Type1419_p.Method14078_a(0);
			vBoxContainer4.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer4.SizeFlagsStretchRatio = 1.3f;
			vBoxContainer4.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer4.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.MoveChild(vBoxContainer4, 0);
		}
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer, 0, 6, 0, 0), forceReadableName: false, InternalMode.Disabled);
		BoxContainer boxContainer = (phoneBuild ? ((BoxContainer)Type1419_p.Method14078_a(10)) : ((BoxContainer)Type1419_p.Method14077_A(16)));
		VBoxContainer vBoxContainer5 = Type1419_p.Method14078_a(0);
		vBoxContainer5.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kualitas Grafis"), 27, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		field14853_A = Type1419_p.Method14071_A(QualityHints[Method15193_A(type1039_U.Quality)], 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		vBoxContainer5.AddChild(field14853_A, forceReadableName: false, InternalMode.Disabled);
		if (phoneBuild)
		{
			field14853_A.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			field14853_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
			hBoxContainer2.AddChild(vBoxContainer5, forceReadableName: false, InternalMode.Disabled);
			Type1605_O field14894_A = new Type1605_O
			{
				Name = "Fps",
				field14753_A = new string[2] { "120 FPS", "30 FPS" },
				field14754_A = 104f
			};
			field14894_A.Method15053_A(type1039_U.Fps30 ? 1 : 0);
			field14894_A.A(delegate(int num)
			{
				Type841_x.Settings.Fps30 = num == 1;
				Method15199_a();
				Method15201_b();
			});
			field14852_A.Add(delegate(bool flag)
			{
				int num = (Type841_x.Settings.Fps30 ? 1 : 0);
				if (field14894_A.Selected != num)
				{
					if (flag)
					{
						field14894_A.Selected = num;
					}
					else
					{
						field14894_A.Method15053_A(num);
					}
				}
			});
			hBoxContainer2.AddChild(field14894_A, forceReadableName: false, InternalMode.Disabled);
			boxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			boxContainer.AddChild(vBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		}
		Type1605_O field14893_A = new Type1605_O
		{
			Name = "Quality",
			field14753_A = QualityNames,
			field14754_A = (phoneBuild ? 136 : 160)
		};
		field14893_A.Method15053_A(Method15193_A(type1039_U.Quality));
		field14893_A.A(delegate(int num)
		{
			Type841_x.Settings.Quality = num + QualityFirst;
			field14853_A.Text = QualityHints[num];
			Method15199_a();
			Method15201_b();
		});
		field14852_A.Add(delegate(bool flag)
		{
			int num = Method15193_A(Type841_x.Settings.Quality);
			if (field14893_A.Selected != num)
			{
				if (flag)
				{
					field14893_A.Selected = num;
				}
				else
				{
					field14893_A.Method15053_A(num);
				}
			}
			field14853_A.Text = QualityHints[num];
		});
		boxContainer.AddChild(field14893_A, forceReadableName: false, InternalMode.Disabled);
		if (phoneBuild)
		{
			field14893_A.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
			vBoxContainer3.AddChild(Type1419_p.Method14079_A(boxContainer, 0, 10, 0, 0), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			P_0.AddChild(Type1419_p.Method14079_A(boxContainer, 0, 6, 0, 0), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(14);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Bawaan"), BtnStyle.Cream, 24, Method15202_C);
		type1446_h.TooltipText = Type870_c.Method6855_b("Kembalikan semua pengaturan ke nilai awal");
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		if (Type870_c.Offered)
		{
			GameRoot root = Type841_x.Root;
			if (root != null && root.Current == GameRoot.Screen.Menu)
			{
				Type1605_O field14895_A = new Type1605_O
				{
					Name = "Language",
					field14753_A = new string[2] { "Indonesia", "English" },
					field14754_A = 150f
				};
				field14895_A.TooltipText = Type870_c.Method6855_b("Bahasa permainan. Berlaku setelah disimpan.");
				field14895_A.Method15053_A(Type870_c.English ? 1 : 0);
				field14895_A.A(delegate(int num)
				{
					Type841_x.Settings.Language = ((num == 1) ? "en" : "id");
				});
				field14852_A.Add(delegate(bool flag)
				{
					int num = (((string.IsNullOrEmpty(Type841_x.Settings.Language) ? Type870_c.Current : Type841_x.Settings.Language) == "en") ? 1 : 0);
					if (field14895_A.Selected != num)
					{
						if (flag)
						{
							field14895_A.Selected = num;
						}
						else
						{
							field14895_A.Method15053_A(num);
						}
					}
				});
				hBoxContainer3.AddChild(Type1419_p.Method14080_A(10f), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(field14895_A, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (Type767_S.PrivacyOptionsRequired)
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Pilihan privasi"), BtnStyle.Cream, 24, Type767_S.Method5883_A);
			type1446_h2.Name = "PrivacyOptions";
			type1446_h2.TooltipText = Type870_c.Method6855_b("Buka lagi formulir persetujuan iklan");
			hBoxContainer3.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer3.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Batal"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h3.field14069_A = null;
		type1446_h3.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer3.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h4 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Simpan"), BtnStyle.Yellow, 28, Method15203_c);
		type1446_h4.field14069_A = "ui_confirm";
		type1446_h4.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer3.AddChild(type1446_h4, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		field13980_a = "ui_cancel";
		Type1039_U.A(Method15200_B);
	}

	public override void _ExitTree()
	{
		Type1039_U.a(Method15200_B);
		base._ExitTree();
	}

	private Control Method15197_A(string P_0, Type1472_V.Kind P_1, Func<float> P_2, Action<float> P_3, string P_4, Action P_5)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_1,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 26f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_0, 27, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.CustomMinimumSize = new Vector2(236f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Type1597_N field14900_A = new Type1597_N
		{
			CustomMinimumSize = new Vector2(360f, Type976_p.IsMobile ? 84 : 50),
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		field14900_A.Value = P_2();
		hBoxContainer.AddChild(field14900_A, forceReadableName: false, InternalMode.Disabled);
		Label field14897_A = Type1419_p.Method14071_A(Type1077_y.Method10146_B(P_2()), 27, Type1419_p.field13939_C, true, HorizontalAlignment.Right);
		field14897_A.CustomMinimumSize = new Vector2(84f, 0f);
		hBoxContainer.AddChild(field14897_A, forceReadableName: false, InternalMode.Disabled);
		field14900_A.A(delegate(float num)
		{
			P_3(num);
			field14897_A.Text = Type1077_y.Method10146_B(num);
			Method15199_a();
			if (P_4 != null)
			{
				Type841_x.Audio?.Method561_A(P_4, -4f, 1f, 0f, 0.07f);
			}
		});
		if (P_5 != null)
		{
			field14900_A.A(P_5);
		}
		field14852_A.Add(delegate
		{
			field14900_A.Value = P_2();
			field14897_A.Text = Type1077_y.Method10146_B(P_2());
		});
		return hBoxContainer;
	}

	private Control Method15198_A(string P_0, string P_1, Func<bool> P_2, Action<bool> P_3)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.CustomMinimumSize = new Vector2(0f, Type976_p.IsMobile ? 84 : 62);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(1);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 27, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1601_n field14904_A = new Type1601_n();
		field14904_A.Method15026_A(P_2());
		field14904_A.A(delegate(bool obj)
		{
			P_3(obj);
			Method15199_a();
		});
		hBoxContainer.AddChild(field14904_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.MouseFilter = MouseFilterEnum.Stop;
		vBoxContainer.MouseDefaultCursorShape = CursorShape.PointingHand;
		vBoxContainer.GuiInput += delegate(InputEvent inputEvent)
		{
			if (inputEvent is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				field14904_A.Method15029_A();
			}
		};
		field14852_A.Add(delegate(bool flag)
		{
			if (field14904_A.On != P_2())
			{
				if (flag)
				{
					field14904_A.On = P_2();
				}
				else
				{
					field14904_A.Method15026_A(P_2());
				}
			}
		});
		return hBoxContainer;
	}

	private void Method15199_a()
	{
		field14851_a = true;
		try
		{
			Type841_x.Settings.Method9904_b();
		}
		finally
		{
			field14851_a = false;
		}
	}

	private void Method15200_B()
	{
		if (field14851_a)
		{
			return;
		}
		if (field14849_A != null && Type841_x.Settings != null)
		{
			field14849_A.Fullscreen = Type841_x.Settings.Fullscreen;
		}
		foreach (Action<bool> item in field14852_A)
		{
			item(obj: true);
		}
	}

	private void Method15201_b()
	{
		if (field14849_A != null && Type841_x.Settings != null)
		{
			field14849_A.Quality = Type841_x.Settings.Quality;
			field14849_A.Fps30 = Type841_x.Settings.Fps30;
			field14849_A.Method9903_B();
		}
	}

	private void Method15202_C()
	{
		Type1039_U type1039_U = Type1039_U.Method9902_a();
		type1039_U.UiScale = Type841_x.Settings.UiScale;
		type1039_U.Language = Type841_x.Settings.Language;
		Method15206_A(type1039_U, Type841_x.Settings);
		foreach (Action<bool> item in field14852_A)
		{
			item(obj: true);
		}
		Method15199_a();
		Method15201_b();
	}

	private void Method15203_c()
	{
		field14850_A = true;
		Type841_x.Settings.Method9903_B();
		field13980_a = null;
		string current = Type870_c.Current;
		if (!string.IsNullOrEmpty(Type841_x.Settings.Language) && Type870_c.field7938_b == null)
		{
			Type870_c.Method6853_B(Type841_x.Settings.Language);
		}
		Type814_X.Method6302_A(Type870_c.Method6855_b("Pengaturan disimpan."), ToastKind.Good);
		Method14116_C();
		if (Type870_c.Current != current)
		{
			GameRoot root = Type841_x.Root;
			if (root != null && root.Current == GameRoot.Screen.Menu)
			{
				Type841_x.Root.Method6460_a();
			}
		}
	}

	protected override void Virtual_A()
	{
		if (!field14850_A && field14849_A != null && Type841_x.Settings != null)
		{
			Method15206_A(field14849_A, Type841_x.Settings);
			Method15199_a();
		}
	}

	private static Type1039_U Method15205_A(Type1039_U P_0)
	{
		Type1039_U type1039_U = new Type1039_U();
		Method15206_A(P_0, type1039_U);
		type1039_U.BeginnerSeen = P_0.BeginnerSeen;
		type1039_U.LanguageAsked = P_0.LanguageAsked;
		return type1039_U;
	}

	private static void Method15206_A(Type1039_U P_0, Type1039_U P_1)
	{
		P_1.MasterVolume = P_0.MasterVolume;
		P_1.MusicVolume = P_0.MusicVolume;
		P_1.SfxVolume = P_0.SfxVolume;
		P_1.AmbienceVolume = P_0.AmbienceVolume;
		P_1.VoiceVolume = P_0.VoiceVolume;
		P_1.Fullscreen = P_0.Fullscreen;
		P_1.VSync = P_0.VSync;
		P_1.Quality = P_0.Quality;
		P_1.Fps30 = P_0.Fps30;
		P_1.FpsRev = P_0.FpsRev;
		P_1.ScreenShake = P_0.ScreenShake;
		P_1.ShowTutorial = P_0.ShowTutorial;
		P_1.PullTabKeys = P_0.PullTabKeys;
		P_1.UiScale = P_0.UiScale;
		P_1.Language = P_0.Language;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(Type1632_A.field14854_A, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "quality", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1632_A.field14855_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1632_A.field14856_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14857_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14858_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14859_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14860_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14861_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1632_A.field14862_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1632_A.field14854_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method15193_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1632_A.field14855_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14856_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14857_b && P_1.Count == 0)
		{
			Method15199_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14858_C && P_1.Count == 0)
		{
			Method15200_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14859_c && P_1.Count == 0)
		{
			Method15201_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14860_D && P_1.Count == 0)
		{
			Method15202_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14861_d && P_1.Count == 0)
		{
			Method15203_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1632_A.field14862_E && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15209_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1632_A.field14854_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method15193_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1632_A.field14854_A)
		{
			return true;
		}
		if (method == Type1632_A.field14855_a)
		{
			return true;
		}
		if (method == Type1632_A.field14856_B)
		{
			return true;
		}
		if (method == Type1632_A.field14857_b)
		{
			return true;
		}
		if (method == Type1632_A.field14858_C)
		{
			return true;
		}
		if (method == Type1632_A.field14859_c)
		{
			return true;
		}
		if (method == Type1632_A.field14860_D)
		{
			return true;
		}
		if (method == Type1632_A.field14861_d)
		{
			return true;
		}
		if (method == Type1632_A.field14862_E)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1633_a.field14863_A)
		{
			field14850_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1633_a.field14864_a)
		{
			field14851_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1633_a.field14865_B)
		{
			field14853_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1633_a.field14863_A)
		{
			value = VariantUtils.CreateFrom(in field14850_A);
			return true;
		}
		if (name == Type1633_a.field14864_a)
		{
			value = VariantUtils.CreateFrom(in field14851_a);
			return true;
		}
		if (name == Type1633_a.field14865_B)
		{
			value = VariantUtils.CreateFrom(in field14853_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1633_a.field14863_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1633_a.field14864_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1633_a.field14865_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1633_a.field14863_A, Variant.From(in field14850_A));
		P_0.AddProperty(Type1633_a.field14864_a, Variant.From(in field14851_a));
		P_0.AddProperty(Type1633_a.field14865_B, Variant.From(in field14853_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1633_a.field14863_A, out var value))
		{
			field14850_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1633_a.field14864_a, out var value2))
		{
			field14851_a = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1633_a.field14865_B, out var value3))
		{
			field14853_A = value3.As<Label>();
		}
	}
}
