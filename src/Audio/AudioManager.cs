using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;

namespace Recovered_A;

[ScriptPath("res://src/Audio/AudioManager.cs")]
public class AudioManager : Node
{
	public class Type67_A : MethodName
	{
		public static readonly StringName field782_A = "_Ready";

		public static readonly StringName field783_a = "MakePlayer";

		public static readonly StringName field784_B = "SetBus";

		public static readonly StringName field785_b = "Stream";

		public static readonly StringName field786_C = "Read";

		public static readonly StringName field787_c = "ReadAhead";

		public static readonly StringName field788_D = "Has";

		public static readonly StringName field789_d = "Sfx";

		public static readonly StringName field790_E = "Footstep";

		public static readonly StringName field791_e = "StartLoop";

		public static readonly StringName field792_F = "SetLoopVolume";

		public static readonly StringName field793_f = "IsLooping";

		public static readonly StringName field794_G = "StopLoop";

		public static readonly StringName field795_g = "StopAllLoops";

		public static readonly StringName field796_H = "Music";

		public static readonly StringName field797_h = "Ambience";

		public static readonly StringName field798_I = "CutFade";

		public static readonly StringName field799_i = "LayerName";

		public static readonly StringName field800_J = "Layer";

		public static readonly StringName field801_j = "Radio";

		public static readonly StringName field802_K = "BedMusic";

		public static readonly StringName field803_k = "HushMusic";

		public static readonly StringName field804_L = "AdMute";

		public static readonly StringName field805_l = "DuckMusic";

		public static readonly StringName field806_M = "Voice";

		public static readonly StringName field807_m = "OnVoiceFinished";
	}

	public class Type68_a : PropertyName
	{
		public static readonly StringName field808_A = "CurrentMusic";

		public static readonly StringName field809_a = "CurrentAmbience";

		public static readonly StringName field810_B = "MusicName";

		public static readonly StringName field811_b = "RadioName";

		public static readonly StringName field812_C = "MusicHushed";

		public static readonly StringName field813_c = "AdMuted";

		public static readonly StringName field814_D = "_musicA";

		public static readonly StringName field815_d = "_musicB";

		public static readonly StringName field816_E = "_ambA";

		public static readonly StringName field817_e = "_ambB";

		public static readonly StringName field818_F = "_voices";

		public static readonly StringName field819_f = "_voiceThen";

		public static readonly StringName field820_G = "_voiceOldest";

		public static readonly StringName field821_g = "_musicOnA";

		public static readonly StringName field822_H = "_ambOnA";

		public static readonly StringName field823_h = "_musicName";

		public static readonly StringName field824_I = "_ambName";

		public static readonly StringName field825_i = "_next";

		public static readonly StringName field826_J = "Silent";

		public static readonly StringName field827_j = "_hushTween";

		public static readonly StringName field828_K = "_bedDb";
	}

	public class Type69_B : SignalName
	{
	}

	public const string field750_A = "res://assets/audio/";

	private const int field751_A = 14;

	private readonly Dictionary<string, AudioStream> field752_A = new Dictionary<string, AudioStream>();

	private readonly HashSet<string> field753_A = new HashSet<string>();

	private readonly List<AudioStreamPlayer> field754_A = new List<AudioStreamPlayer>();

	private readonly Dictionary<string, AudioStreamPlayer> field755_A = new Dictionary<string, AudioStreamPlayer>();

	private readonly Dictionary<string, double> field756_A = new Dictionary<string, double>();

	private AudioStreamPlayer field757_A;

	private AudioStreamPlayer field758_a;

	private AudioStreamPlayer field759_B;

	private AudioStreamPlayer field760_b;

	private readonly AudioStreamPlayer[] field761_A = new AudioStreamPlayer[2];

	private readonly AudioStream[] field762_A = new AudioStream[2];

	private int field763_a;

	private bool field764_A = true;

	private bool field765_a = true;

	private string field766_a;

	private string field767_B;

	private int field768_B;

	private static readonly Dictionary<string, float> field769_A = new Dictionary<string, float> { ["multimeter_beep"] = -8f };

	public bool field770_B;

	private readonly Dictionary<string, AudioStream> field771_a = new Dictionary<string, AudioStream>();

	private static readonly Dictionary<string, float> field772_a = new Dictionary<string, float>
	{
		["music_rain"] = 1.05f,
		["music_loft"] = 1.1f,
		["music_budi_pamit"] = 1.549f
	};

	private readonly Dictionary<AudioStreamPlayer, Tween> field773_A = new Dictionary<AudioStreamPlayer, Tween>();

	private readonly Dictionary<string, (AudioStreamPlayer player, string name, float volumeDb)> field774_A = new Dictionary<string, (AudioStreamPlayer, string, float)>();

	private const string field775_b = "MusicTrack";

	private Tween field776_A;

	private const string field777_C = "Radio";

	private const string field778_c = "radio";

	private float field779_A;

	[CompilerGenerated]
	private bool field780_b;

	[CompilerGenerated]
	private bool field781_C;

	public string CurrentMusic => field766_a;

	public string CurrentAmbience => field767_B;

	public string MusicName => field766_a;

	public string RadioName => Method573_C("radio");

	public bool MusicHushed
	{
		[CompilerGenerated]
		get
		{
			return field780_b;
		}
		[CompilerGenerated]
		private set
		{
			field780_b = value;
		}
	}

	public bool AdMuted
	{
		[CompilerGenerated]
		get
		{
			return field781_C;
		}
		[CompilerGenerated]
		private set
		{
			field781_C = value;
		}
	}

	public override void _Ready()
	{
		base.ProcessMode = ProcessModeEnum.Always;
		string[] array = new string[4] { "Music", "SFX", "Ambience", "Voice" };
		foreach (string text in array)
		{
			if (AudioServer.GetBusIndex(text) < 0)
			{
				AudioServer.AddBus();
				int busIdx = AudioServer.BusCount - 1;
				AudioServer.SetBusName(busIdx, text);
				AudioServer.SetBusSend(busIdx, "Master");
			}
		}
		for (int j = 0; j < 14; j++)
		{
			AudioStreamPlayer audioStreamPlayer = new AudioStreamPlayer
			{
				Bus = "SFX"
			};
			AddChild(audioStreamPlayer, forceReadableName: false, InternalMode.Disabled);
			field754_A.Add(audioStreamPlayer);
		}
		if (AudioServer.GetBusIndex("MusicTrack") < 0)
		{
			AudioServer.AddBus();
			int busIdx2 = AudioServer.BusCount - 1;
			AudioServer.SetBusName(busIdx2, "MusicTrack");
			AudioServer.SetBusSend(busIdx2, "Music");
		}
		field757_A = Method553_A("MusicTrack");
		field758_a = Method553_A("MusicTrack");
		field759_B = Method553_A("Ambience");
		field760_b = Method553_A("Ambience");
		for (int k = 0; k < field761_A.Length; k++)
		{
			int field829_A = k;
			field761_A[k] = Method553_A("Voice");
			field761_A[k].Finished += delegate
			{
				Method586_A(field829_A);
			};
		}
		Method554_A(Type841_x.Settings ?? new Type1039_U());
	}

	private AudioStreamPlayer Method553_A(string P_0)
	{
		AudioStreamPlayer audioStreamPlayer = new AudioStreamPlayer
		{
			Bus = P_0,
			VolumeDb = -60f
		};
		AddChild(audioStreamPlayer, forceReadableName: false, InternalMode.Disabled);
		return audioStreamPlayer;
	}

	public void Method554_A(Type1039_U P_0)
	{
		Method555_A("Master", P_0.MasterVolume);
		Method555_A("Music", P_0.MusicVolume);
		Method555_A("SFX", P_0.SfxVolume);
		Method555_A("Ambience", P_0.AmbienceVolume);
		Method555_A("Voice", P_0.VoiceVolume);
	}

	private static void Method555_A(string P_0, float P_1)
	{
		int busIndex = AudioServer.GetBusIndex(P_0);
		if (busIndex >= 0)
		{
			AudioServer.SetBusMute(busIndex, P_1 <= 0.001f);
			AudioServer.SetBusVolumeDb(busIndex, Mathf.LinearToDb(Mathf.Clamp(P_1, 0.001f, 1f)));
		}
	}

	public AudioStream Method556_A(string P_0, string P_1, bool P_2 = false)
	{
		string text = P_0 + "/" + P_1;
		string key = (P_2 ? (text + "#loop") : text);
		string key2 = (P_2 ? text : (text + "#loop"));
		if (field752_A.TryGetValue(key, out var value))
		{
			return value;
		}
		if (field753_A.Contains(text))
		{
			return null;
		}
		AudioStream value3;
		if (field752_A.TryGetValue(key2, out var value2))
		{
			value3 = ((value2 is AudioStreamMP3) ? ((AudioStream)value2.Duplicate()) : value2);
		}
		else if (!field771_a.Remove(text, out value3))
		{
			value3 = Method557_a("res://assets/audio/" + text + ".mp3");
		}
		if (value3 == null)
		{
			field753_A.Add(text);
			GD.Print("[Audio] missing: " + text);
			return null;
		}
		if (value3 is AudioStreamMP3 audioStreamMP)
		{
			audioStreamMP.Loop = P_2;
		}
		field752_A[key] = value3;
		return value3;
	}

	private static AudioStream Method557_a(string P_0)
	{
		try
		{
			if (ResourceLoader.Exists(P_0))
			{
				return GD.Load<AudioStream>(P_0);
			}
			if (FileAccess.FileExists(P_0))
			{
				byte[] fileAsBytes = FileAccess.GetFileAsBytes(P_0);
				if (fileAsBytes != null && fileAsBytes.Length != 0)
				{
					return new AudioStreamMP3
					{
						Data = fileAsBytes
					};
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Audio] cannot load " + P_0 + ": " + ex.Message);
		}
		return null;
	}

	public bool Method558_A(string P_0, string P_1)
	{
		string text = P_0 + "/" + P_1;
		if (field752_A.ContainsKey(text) || field752_A.ContainsKey(text + "#loop") || field771_a.ContainsKey(text))
		{
			return true;
		}
		if (field753_A.Contains(text))
		{
			return false;
		}
		AudioStream audioStream = Method557_a("res://assets/audio/" + text + ".mp3");
		if (audioStream == null)
		{
			return false;
		}
		field771_a[text] = audioStream;
		return true;
	}

	public static List<string> Method559_B(string P_0)
	{
		List<string> list = new List<string>();
		try
		{
			using DirAccess dirAccess = DirAccess.Open("res://assets/audio/" + P_0);
			if (dirAccess == null)
			{
				return list;
			}
			string[] files = dirAccess.GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				string text = files[i];
				if (text.EndsWith(".import", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 7);
				}
				else if (text.EndsWith(".remap", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 6);
				}
				if (text.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
				{
					string item = text.Substring(0, text.Length - 4);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Audio] cannot list " + P_0 + ": " + ex.Message);
		}
		return list;
	}

	public bool Method560_a(string P_0, string P_1)
	{
		return Method556_A(P_0, P_1) != null;
	}

	public void Method561_A(string P_0, float P_1 = 0f, float P_2 = 1f, float P_3 = 0.04f, float P_4 = 0.03f)
	{
		if (field770_B || string.IsNullOrEmpty(P_0))
		{
			return;
		}
		double num = (double)Time.GetTicksMsec() / 1000.0;
		if (field756_A.TryGetValue(P_0, out var value) && num - value < (double)P_4)
		{
			return;
		}
		AudioStream audioStream = Method556_A("sfx", P_0);
		if (audioStream == null)
		{
			return;
		}
		field756_A[P_0] = num;
		AudioStreamPlayer audioStreamPlayer = null;
		for (int i = 0; i < field754_A.Count; i++)
		{
			AudioStreamPlayer audioStreamPlayer2 = field754_A[(field768_B + i) % field754_A.Count];
			if (!audioStreamPlayer2.Playing)
			{
				audioStreamPlayer = audioStreamPlayer2;
				field768_B = (field768_B + i + 1) % field754_A.Count;
				break;
			}
		}
		if (audioStreamPlayer == null)
		{
			audioStreamPlayer = field754_A[field768_B];
			field768_B = (field768_B + 1) % field754_A.Count;
		}
		audioStreamPlayer.Stream = audioStream;
		audioStreamPlayer.VolumeDb = P_1 + (field769_A.TryGetValue(P_0, out var value2) ? value2 : 0f);
		audioStreamPlayer.PitchScale = Mathf.Max(0.05f, P_2 + (float)(Type841_x.field7594_A.NextDouble() * 2.0 - 1.0) * P_3);
		audioStreamPlayer.Play();
	}

	public void Method562_A(float P_0 = -14f)
	{
		Method561_A("footstep_" + (1 + Type841_x.field7594_A.Next(4)), P_0, 1f, 0.1f, 0.12f);
	}

	public void Method563_A(string P_0, float P_1 = -4f, float P_2 = 0.12f)
	{
		if (field770_B)
		{
			return;
		}
		if (field755_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			Method564_a(P_0, P_1);
			return;
		}
		AudioStream audioStream = Method556_A("sfx", P_0, true);
		if (audioStream != null)
		{
			value = new AudioStreamPlayer
			{
				Bus = "SFX",
				Stream = audioStream,
				VolumeDb = -50f
			};
			AddChild(value, forceReadableName: false, InternalMode.Disabled);
			value.Play();
			field755_A[P_0] = value;
			CreateTween().TweenProperty(value, "volume_db", P_1, P_2);
		}
	}

	public void Method564_a(string P_0, float P_1, float P_2 = -1f)
	{
		if (field755_A.TryGetValue(P_0, out var value) && GodotObject.IsInstanceValid(value))
		{
			value.VolumeDb = P_1;
			if (P_2 > 0f)
			{
				value.PitchScale = P_2;
			}
		}
	}

	public bool Method565_b(string P_0)
	{
		if (field755_A.TryGetValue(P_0, out var value))
		{
			return GodotObject.IsInstanceValid(value);
		}
		return false;
	}

	public void Method566_a(string P_0, float P_1 = 0.15f)
	{
		if (field755_A.TryGetValue(P_0, out var value))
		{
			field755_A.Remove(P_0);
			if (GodotObject.IsInstanceValid(value))
			{
				Tween tween = CreateTween();
				tween.TweenProperty(value, "volume_db", -50f, P_1);
				tween.TweenCallback(Callable.From(value.QueueFree));
			}
		}
	}

	public void Method567_A()
	{
		foreach (string item in new List<string>(field755_A.Keys))
		{
			Method566_a(item);
		}
	}

	public void Method569_B(string P_0, float P_1 = 1.6f, float P_2 = -7f)
	{
		if (!field770_B && !(P_0 == field766_a))
		{
			field766_a = P_0;
			if (P_0 != null && field772_a.TryGetValue(P_0, out var value))
			{
				P_2 += Mathf.LinearToDb(value);
			}
			Method571_A(ref field764_A, field757_A, field758_a, string.IsNullOrEmpty(P_0) ? null : Method556_A("music", P_0, true), P_1, P_2);
		}
	}

	public void Method570_b(string P_0, float P_1 = 1.2f, float P_2 = -9f)
	{
		if (!field770_B && !(P_0 == field767_B))
		{
			field767_B = P_0;
			Method571_A(ref field765_a, field759_B, field760_b, string.IsNullOrEmpty(P_0) ? null : Method556_A("ambience", P_0, true), P_1, P_2);
		}
	}

	private void Method571_A(ref bool P_0, AudioStreamPlayer P_1, AudioStreamPlayer P_2, AudioStream P_3, float P_4, float P_5)
	{
		AudioStreamPlayer audioStreamPlayer = (P_0 ? P_1 : P_2);
		AudioStreamPlayer audioStreamPlayer2 = (P_0 ? P_2 : P_1);
		P_0 = !P_0;
		Method572_A(audioStreamPlayer);
		Method572_A(audioStreamPlayer2);
		if (audioStreamPlayer.Playing)
		{
			Tween tween = CreateTween();
			tween.TweenProperty(audioStreamPlayer, "volume_db", -60f, Mathf.Max(0.05f, P_4));
			tween.TweenCallback(Callable.From(audioStreamPlayer.Stop));
			field773_A[audioStreamPlayer] = tween;
		}
		if (P_3 != null)
		{
			audioStreamPlayer2.Stream = P_3;
			audioStreamPlayer2.VolumeDb = -60f;
			audioStreamPlayer2.Play();
			Tween tween2 = CreateTween();
			tween2.TweenProperty(audioStreamPlayer2, "volume_db", P_5, Mathf.Max(0.05f, P_4));
			field773_A[audioStreamPlayer2] = tween2;
		}
		else
		{
			audioStreamPlayer2.Stop();
		}
	}

	private void Method572_A(AudioStreamPlayer P_0)
	{
		if (field773_A.Remove(P_0, out var value) && value != null && value.IsValid())
		{
			value.Kill();
		}
	}

	public string Method573_C(string P_0)
	{
		if (!field774_A.TryGetValue(P_0, out (AudioStreamPlayer, string, float) value))
		{
			return null;
		}
		return value.Item2;
	}

	public void Method574_A(string P_0, string P_1, float P_2 = -10f, float P_3 = 1.5f, string P_4 = "ambience", string P_5 = "Ambience")
	{
		if (string.IsNullOrEmpty(P_1))
		{
			P_1 = null;
		}
		field774_A.TryGetValue(P_0, out (AudioStreamPlayer, string, float) value);
		if (value.Item2 == P_1)
		{
			if (P_1 != null && !Mathf.IsEqualApprox(value.Item3, P_2) && GodotObject.IsInstanceValid(value.Item1))
			{
				field774_A[P_0] = (value.Item1, P_1, P_2);
				CreateTween().TweenProperty(value.Item1, "volume_db", P_2, Mathf.Max(0.05f, P_3));
			}
			return;
		}
		if (value.Item1 != null && GodotObject.IsInstanceValid(value.Item1))
		{
			AudioStreamPlayer item = value.Item1;
			Tween tween = CreateTween();
			tween.TweenProperty(item, "volume_db", -60f, Mathf.Max(0.05f, P_3));
			tween.TweenCallback(Callable.From(item.QueueFree));
		}
		field774_A.Remove(P_0);
		if (P_1 != null && !field770_B)
		{
			AudioStream audioStream = Method556_A(P_4, P_1, true);
			if (audioStream != null)
			{
				AudioStreamPlayer audioStreamPlayer = Method553_A(P_5);
				audioStreamPlayer.Stream = audioStream;
				audioStreamPlayer.Play();
				field774_A[P_0] = (audioStreamPlayer, P_1, P_2);
				CreateTween().TweenProperty(audioStreamPlayer, "volume_db", P_2, Mathf.Max(0.05f, P_3));
			}
		}
	}

	public void Method576_C(string P_0, float P_1 = -12f, float P_2 = 0.9f)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			P_0 = null;
		}
		if (P_0 != null && AudioServer.GetBusIndex("Radio") < 0)
		{
			AudioServer.AddBus();
			int busIdx = AudioServer.BusCount - 1;
			AudioServer.SetBusName(busIdx, "Radio");
			AudioServer.SetBusSend(busIdx, "Music");
			AudioServer.AddBusEffect(busIdx, new AudioEffectHighPassFilter
			{
				CutoffHz = 430f
			});
			AudioServer.AddBusEffect(busIdx, new AudioEffectLowPassFilter
			{
				CutoffHz = 2900f
			});
		}
		Method574_A("radio", P_0, P_1, P_2, "music", "Radio");
		Method577_A((Method573_C("radio") != null) ? (-30f) : 0f, P_2);
	}

	private void Method577_A(float P_0, float P_1)
	{
		if (Mathf.IsEqualApprox(P_0, field779_A))
		{
			return;
		}
		field779_A = P_0;
		if (MusicHushed)
		{
			return;
		}
		int field831_A = AudioServer.GetBusIndex("MusicTrack");
		if (field831_A >= 0)
		{
			field776_A?.Kill();
			field776_A = CreateTween();
			field776_A.TweenMethod(Callable.From(delegate(float volumeDb)
			{
				AudioServer.SetBusVolumeDb(field831_A, volumeDb);
			}), AudioServer.GetBusVolumeDb(field831_A), P_0, Mathf.Max(0.02f, P_1));
		}
	}

	public void Method580_A(bool P_0, float P_1 = 0.08f)
	{
		if (P_0 == MusicHushed)
		{
			return;
		}
		MusicHushed = P_0;
		int field832_A = AudioServer.GetBusIndex("MusicTrack");
		if (field832_A < 0)
		{
			return;
		}
		field776_A?.Kill();
		if (!P_0)
		{
			AudioServer.SetBusMute(field832_A, enable: false);
		}
		field776_A = CreateTween();
		field776_A.TweenMethod(Callable.From(delegate(float volumeDb)
		{
			AudioServer.SetBusVolumeDb(field832_A, volumeDb);
		}), AudioServer.GetBusVolumeDb(field832_A), P_0 ? (-60f) : field779_A, Mathf.Max(0.02f, P_1));
		if (P_0)
		{
			field776_A.TweenCallback(Callable.From(delegate
			{
				AudioServer.SetBusMute(field832_A, enable: true);
			}));
		}
	}

	public void Method583_A(bool P_0)
	{
		if (P_0 == AdMuted)
		{
			return;
		}
		AdMuted = P_0;
		int busIndex = AudioServer.GetBusIndex("Music");
		if (busIndex >= 0)
		{
			if (P_0)
			{
				AudioServer.SetBusMute(busIndex, enable: true);
			}
			else
			{
				Method554_A(Type841_x.Settings ?? new Type1039_U());
			}
		}
	}

	public void Method584_a(bool P_0, float P_1 = 0.4f)
	{
		AudioStreamPlayer audioStreamPlayer = (field764_A ? field757_A : field758_a);
		if (audioStreamPlayer.Playing)
		{
			CreateTween().TweenProperty(audioStreamPlayer, "volume_db", P_0 ? (-20f) : (-7f), P_1);
		}
	}

	public void Method585_A(string P_0, string P_1, float P_2 = -2f, string P_3 = null)
	{
		if (!field770_B && !string.IsNullOrEmpty(P_0))
		{
			AudioStream audioStream = (string.IsNullOrEmpty(P_1) ? null : Method556_A("voice", P_0 + "_" + P_1));
			AudioStream audioStream2 = (string.IsNullOrEmpty(P_3) ? null : Method556_A("voice", P_0 + "_" + P_3));
			if (audioStream == null)
			{
				audioStream = audioStream2;
				audioStream2 = null;
			}
			if (audioStream != null)
			{
				int num = (field761_A[0].Playing ? ((!field761_A[1].Playing) ? 1 : field763_a) : 0);
				field763_a = 1 - num;
				field762_A[num] = audioStream2;
				AudioStreamPlayer obj = field761_A[num];
				obj.Stream = audioStream;
				obj.VolumeDb = P_2;
				obj.PitchScale = 1f;
				obj.Play();
			}
		}
	}

	private void Method586_A(int P_0)
	{
		AudioStream audioStream = field762_A[P_0];
		field762_A[P_0] = null;
		if (audioStream != null && !field770_B)
		{
			field761_A[P_0].Stream = audioStream;
			field761_A[P_0].Play();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(26)
		{
			new MethodInfo(Type67_A.field782_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type67_A.field783_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bus", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field784_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "linear", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field785_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStream"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "category", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "loop", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field786_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStream"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "path", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field787_c, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "category", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field788_D, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "category", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field789_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitch", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitchRand", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "minGap", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field790_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field791_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fadeIn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field792_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "pitch", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field793_f, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field794_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fadeOut", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field795_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type67_A.field796_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field797_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field798_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "p", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer"), exported: false)
			}, null),
			new MethodInfo(Type67_A.field799_i, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field800_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "category", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "bus", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field801_j, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "track", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field802_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "db", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field803_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "hush", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fade", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field804_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "mute", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field805_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "duck", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field806_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "voice", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "volumeDb", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "thenKey", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type67_A.field807_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type67_A.field782_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field783_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<AudioStreamPlayer>(Method553_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type67_A.field784_B && P_1.Count == 2)
		{
			Method555_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field785_b && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<AudioStream>(Method556_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type67_A.field786_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<AudioStream>(Method557_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type67_A.field787_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method558_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type67_A.field788_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method560_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type67_A.field789_d && P_1.Count == 5)
		{
			Method561_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field790_E && P_1.Count == 1)
		{
			Method562_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field791_e && P_1.Count == 3)
		{
			Method563_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field792_F && P_1.Count == 3)
		{
			Method564_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field793_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method565_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type67_A.field794_G && P_1.Count == 2)
		{
			Method566_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field795_g && P_1.Count == 0)
		{
			Method567_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field796_H && P_1.Count == 3)
		{
			Method569_B(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field797_h && P_1.Count == 3)
		{
			Method570_b(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field798_I && P_1.Count == 1)
		{
			Method572_A(VariantUtils.ConvertTo<AudioStreamPlayer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field799_i && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method573_C(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type67_A.field800_J && P_1.Count == 6)
		{
			Method574_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<string>(in P_1[4]), VariantUtils.ConvertTo<string>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field801_j && P_1.Count == 3)
		{
			Method576_C(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field802_K && P_1.Count == 2)
		{
			Method577_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field803_k && P_1.Count == 2)
		{
			Method580_A(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field804_L && P_1.Count == 1)
		{
			Method583_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field805_l && P_1.Count == 2)
		{
			Method584_a(VariantUtils.ConvertTo<bool>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field806_M && P_1.Count == 4)
		{
			Method585_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field807_m && P_1.Count == 1)
		{
			Method586_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method589_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type67_A.field784_B && P_1.Count == 2)
		{
			Method555_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type67_A.field786_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<AudioStream>(Method557_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type67_A.field782_A)
		{
			return true;
		}
		if (method == Type67_A.field783_a)
		{
			return true;
		}
		if (method == Type67_A.field784_B)
		{
			return true;
		}
		if (method == Type67_A.field785_b)
		{
			return true;
		}
		if (method == Type67_A.field786_C)
		{
			return true;
		}
		if (method == Type67_A.field787_c)
		{
			return true;
		}
		if (method == Type67_A.field788_D)
		{
			return true;
		}
		if (method == Type67_A.field789_d)
		{
			return true;
		}
		if (method == Type67_A.field790_E)
		{
			return true;
		}
		if (method == Type67_A.field791_e)
		{
			return true;
		}
		if (method == Type67_A.field792_F)
		{
			return true;
		}
		if (method == Type67_A.field793_f)
		{
			return true;
		}
		if (method == Type67_A.field794_G)
		{
			return true;
		}
		if (method == Type67_A.field795_g)
		{
			return true;
		}
		if (method == Type67_A.field796_H)
		{
			return true;
		}
		if (method == Type67_A.field797_h)
		{
			return true;
		}
		if (method == Type67_A.field798_I)
		{
			return true;
		}
		if (method == Type67_A.field799_i)
		{
			return true;
		}
		if (method == Type67_A.field800_J)
		{
			return true;
		}
		if (method == Type67_A.field801_j)
		{
			return true;
		}
		if (method == Type67_A.field802_K)
		{
			return true;
		}
		if (method == Type67_A.field803_k)
		{
			return true;
		}
		if (method == Type67_A.field804_L)
		{
			return true;
		}
		if (method == Type67_A.field805_l)
		{
			return true;
		}
		if (method == Type67_A.field806_M)
		{
			return true;
		}
		if (method == Type67_A.field807_m)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type68_a.field812_C)
		{
			MusicHushed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type68_a.field813_c)
		{
			AdMuted = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type68_a.field814_D)
		{
			field757_A = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == Type68_a.field815_d)
		{
			field758_a = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == Type68_a.field816_E)
		{
			field759_B = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == Type68_a.field817_e)
		{
			field760_b = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == Type68_a.field820_G)
		{
			field763_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type68_a.field821_g)
		{
			field764_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type68_a.field822_H)
		{
			field765_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type68_a.field823_h)
		{
			field766_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type68_a.field824_I)
		{
			field767_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type68_a.field825_i)
		{
			field768_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type68_a.field826_J)
		{
			field770_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type68_a.field827_j)
		{
			field776_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type68_a.field828_K)
		{
			field779_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type68_a.field808_A)
		{
			from = CurrentMusic;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type68_a.field809_a)
		{
			from = CurrentAmbience;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type68_a.field810_B)
		{
			from = MusicName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type68_a.field811_b)
		{
			from = RadioName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from2;
		if (name == Type68_a.field812_C)
		{
			from2 = MusicHushed;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type68_a.field813_c)
		{
			from2 = AdMuted;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type68_a.field814_D)
		{
			value = VariantUtils.CreateFrom(in field757_A);
			return true;
		}
		if (name == Type68_a.field815_d)
		{
			value = VariantUtils.CreateFrom(in field758_a);
			return true;
		}
		if (name == Type68_a.field816_E)
		{
			value = VariantUtils.CreateFrom(in field759_B);
			return true;
		}
		if (name == Type68_a.field817_e)
		{
			value = VariantUtils.CreateFrom(in field760_b);
			return true;
		}
		if (name == Type68_a.field818_F)
		{
			GodotObject[] array = field761_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type68_a.field819_f)
		{
			GodotObject[] array = field762_A;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == Type68_a.field820_G)
		{
			value = VariantUtils.CreateFrom(in field763_a);
			return true;
		}
		if (name == Type68_a.field821_g)
		{
			value = VariantUtils.CreateFrom(in field764_A);
			return true;
		}
		if (name == Type68_a.field822_H)
		{
			value = VariantUtils.CreateFrom(in field765_a);
			return true;
		}
		if (name == Type68_a.field823_h)
		{
			value = VariantUtils.CreateFrom(in field766_a);
			return true;
		}
		if (name == Type68_a.field824_I)
		{
			value = VariantUtils.CreateFrom(in field767_B);
			return true;
		}
		if (name == Type68_a.field825_i)
		{
			value = VariantUtils.CreateFrom(in field768_B);
			return true;
		}
		if (name == Type68_a.field826_J)
		{
			value = VariantUtils.CreateFrom(in field770_B);
			return true;
		}
		if (name == Type68_a.field827_j)
		{
			value = VariantUtils.CreateFrom(in field776_A);
			return true;
		}
		if (name == Type68_a.field828_K)
		{
			value = VariantUtils.CreateFrom(in field779_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type68_a.field814_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type68_a.field815_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type68_a.field816_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type68_a.field817_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type68_a.field818_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, Type68_a.field819_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type68_a.field820_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type68_a.field821_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type68_a.field822_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field823_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field824_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type68_a.field825_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type68_a.field826_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field808_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field809_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field810_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type68_a.field827_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type68_a.field828_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type68_a.field811_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type68_a.field812_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type68_a.field813_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type68_a.field812_C, Variant.From<bool>(MusicHushed));
		P_0.AddProperty(Type68_a.field813_c, Variant.From<bool>(AdMuted));
		P_0.AddProperty(Type68_a.field814_D, Variant.From(in field757_A));
		P_0.AddProperty(Type68_a.field815_d, Variant.From(in field758_a));
		P_0.AddProperty(Type68_a.field816_E, Variant.From(in field759_B));
		P_0.AddProperty(Type68_a.field817_e, Variant.From(in field760_b));
		P_0.AddProperty(Type68_a.field820_G, Variant.From(in field763_a));
		P_0.AddProperty(Type68_a.field821_g, Variant.From(in field764_A));
		P_0.AddProperty(Type68_a.field822_H, Variant.From(in field765_a));
		P_0.AddProperty(Type68_a.field823_h, Variant.From(in field766_a));
		P_0.AddProperty(Type68_a.field824_I, Variant.From(in field767_B));
		P_0.AddProperty(Type68_a.field825_i, Variant.From(in field768_B));
		P_0.AddProperty(Type68_a.field826_J, Variant.From(in field770_B));
		P_0.AddProperty(Type68_a.field827_j, Variant.From(in field776_A));
		P_0.AddProperty(Type68_a.field828_K, Variant.From(in field779_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type68_a.field812_C, out var value))
		{
			MusicHushed = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type68_a.field813_c, out var value2))
		{
			AdMuted = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type68_a.field814_D, out var value3))
		{
			field757_A = value3.As<AudioStreamPlayer>();
		}
		if (P_0.TryGetProperty(Type68_a.field815_d, out var value4))
		{
			field758_a = value4.As<AudioStreamPlayer>();
		}
		if (P_0.TryGetProperty(Type68_a.field816_E, out var value5))
		{
			field759_B = value5.As<AudioStreamPlayer>();
		}
		if (P_0.TryGetProperty(Type68_a.field817_e, out var value6))
		{
			field760_b = value6.As<AudioStreamPlayer>();
		}
		if (P_0.TryGetProperty(Type68_a.field820_G, out var value7))
		{
			field763_a = value7.As<int>();
		}
		if (P_0.TryGetProperty(Type68_a.field821_g, out var value8))
		{
			field764_A = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type68_a.field822_H, out var value9))
		{
			field765_a = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type68_a.field823_h, out var value10))
		{
			field766_a = value10.As<string>();
		}
		if (P_0.TryGetProperty(Type68_a.field824_I, out var value11))
		{
			field767_B = value11.As<string>();
		}
		if (P_0.TryGetProperty(Type68_a.field825_i, out var value12))
		{
			field768_B = value12.As<int>();
		}
		if (P_0.TryGetProperty(Type68_a.field826_J, out var value13))
		{
			field770_B = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type68_a.field827_j, out var value14))
		{
			field776_A = value14.As<Tween>();
		}
		if (P_0.TryGetProperty(Type68_a.field828_K, out var value15))
		{
			field779_A = value15.As<float>();
		}
	}
}
