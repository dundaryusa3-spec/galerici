using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Recovered_B;

public static class Type1076_Y
{
	private const string field11192_A = "(?:\\[lb\\]|\\[)";

	private const string field11193_a = "(?:\\[rb\\]|\\])";

	private static readonly (Regex find, string put)[] field11194_A = new(Regex, string)[21]
	{
		(Method10131_A("Tekan (?:\\[lb\\]|\\[)Spasi(?:\\[rb\\]|\\]) untuk menjeda waktu, (?:\\[lb\\]|\\[)1(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)2(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)3(?:\\[rb\\]|\\]) untuk kecepatan\\."), "Tombol jeda dan kecepatan waktu ada di kiri atas."),
		(Method10131_A("Tekan (?:\\[lb\\]|\\[)Spasi(?:\\[rb\\]|\\]) untuk melanjutkan\\."), "Ketuk tombol putar di kiri atas untuk melanjutkan."),
		(Method10131_A("Pilih harga dengan klik kartu atau tombol (?:\\[lb\\]|\\[)1(?:\\[rb\\]|\\]) (?:\\[lb\\]|\\[)2(?:\\[rb\\]|\\]) (?:\\[lb\\]|\\[)3(?:\\[rb\\]|\\])\\."), "Pilih harga dengan mengetuk kartunya."),
		(Method10131_A("Tekan (?:\\[lb\\]|\\[)Esc(?:\\[rb\\]|\\])"), "Tekan tombol kembali"),
		(Method10131_A("((?:\\[lb\\]|\\[))LMB((?:\\[rb\\]|\\]))(\\s+[A-Z])"), "$1Ketuk$2$3"),
		(Method10131_A("(?:\\[lb\\]|\\[)RMB(?:\\[rb\\]|\\])\\s*/\\s*(?:\\[lb\\]|\\[)Spasi(?:\\[rb\\]|\\])\\s*Tandai Rusak"), "Tombol TANDAI RUSAK = titik yang rusak"),
		(Method10131_A("\\s*atau\\s+(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)Spasi(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?"), ""),
		(Method10131_A("Gunakan\\s+(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)A, B, C, D(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?\\s+atau\\s+Klik\\s+untuk\\s+menjawab"), "Ketuk jawaban yang benar"),
		(Method10131_A("(?:\\[lb\\]|\\[)A(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)B(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)C(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)D(?:\\[rb\\]|\\])\\s*Pilih Jawaban\\s*Tekan\\s*(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])\\s*untuk Konfirmasi"), "Ketuk jawaban yang benar"),
		(Method10131_A("TAHAN LMB"), "TAHAN JARI"),
		(Method10131_A("Tahan LMB"), "Tahan jari"),
		(Method10131_A("(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])"), "jari"),
		(Method10131_A("\\bLMB\\b"), "jari"),
		(Method10131_A("Lepas tombol"), "Lepas jari"),
		(Method10131_A("tarikan mouse"), "tarikan jari"),
		(Method10131_A("\\bmouse\\b"), "jari"),
		(Method10131_A("\\bMouse\\b"), "Jari"),
		(Method10131_A("\\bKlik\\b"), "Ketuk"),
		(Method10131_A("\\bklik\\b"), "ketuk"),
		(Method10131_A("\\s*(?:\\[lb\\]|\\[)Tab(?:\\[rb\\]|\\])"), ""),
		(Method10131_A("(?:\\[lb\\]|\\[)\\d(?:\\[rb\\]|\\])\\s*"), "")
	};

	private static readonly (Regex find, string put)[] field11195_a = new(Regex, string)[27]
	{
		(Method10131_A("Press (?:\\[lb\\]|\\[)Space(?:\\[rb\\]|\\]) to pause time, (?:\\[lb\\]|\\[)1(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)2(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)3(?:\\[rb\\]|\\]) for the speed\\."), "The pause and speed buttons are at the top left."),
		(Method10131_A("Press (?:\\[lb\\]|\\[)Space(?:\\[rb\\]|\\]) to continue\\."), "Tap the play button at the top left to continue."),
		(Method10131_A("Pick a price by clicking its card or with the keys (?:\\[lb\\]|\\[)1(?:\\[rb\\]|\\]) (?:\\[lb\\]|\\[)2(?:\\[rb\\]|\\]) (?:\\[lb\\]|\\[)3(?:\\[rb\\]|\\])\\."), "Pick a price by tapping its card."),
		(Method10131_A("Press (?:\\[lb\\]|\\[)Esc(?:\\[rb\\]|\\])"), "Press the back button"),
		(Method10131_A("((?:\\[lb\\]|\\[))LMB((?:\\[rb\\]|\\]))(\\s+[A-Z])"), "$1Tap$2$3"),
		(Method10131_A("(?:\\[lb\\]|\\[)RMB(?:\\[rb\\]|\\])\\s*/\\s*(?:\\[lb\\]|\\[)Space(?:\\[rb\\]|\\])\\s*Mark Faulty"), "The MARK FAULTY button = the faulty point"),
		(Method10131_A("\\s*or\\s+(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)Space(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?"), ""),
		(Method10131_A("Use\\s+(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)A, B, C, D(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?\\s+or\\s+Click\\s+to\\s+answer"), "Tap the right answer"),
		(Method10131_A("(?:\\[lb\\]|\\[)A(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)B(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)C(?:\\[rb\\]|\\])(?:\\[lb\\]|\\[)D(?:\\[rb\\]|\\])\\s*Pick an Answer\\s*Press\\s*(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])\\s*to Confirm"), "Tap the right answer"),
		(Method10131_A("HOLD LMB"), "TOUCH & HOLD"),
		(Method10131_A("Hold (?:(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?|LMB)"), "Touch & hold"),
		(Method10131_A("hold (?:(?:\\[b\\])?(?:\\[color=[^\\]]*\\])?(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])(?:\\[/color\\])?(?:\\[/b\\])?|LMB)"), "touch & hold"),
		(Method10131_A("(?:\\[lb\\]|\\[)LMB(?:\\[rb\\]|\\])"), "the screen"),
		(Method10131_A("\\bLMB\\b"), "touch"),
		(Method10131_A("Release the button"), "Lift your finger"),
		(Method10131_A("release the button"), "lift your finger"),
		(Method10131_A("mouse pull"), "finger drag"),
		(Method10131_A("\\bmouse\\b"), "finger"),
		(Method10131_A("\\bMouse\\b"), "Finger"),
		(Method10131_A("\\bCLICK\\b"), "TAP"),
		(Method10131_A("\\bClick(s?)\\b"), "Tap$1"),
		(Method10131_A("\\bclick(s?)\\b"), "tap$1"),
		(Method10131_A("\\bClicking\\b"), "Tapping"),
		(Method10131_A("\\bclicking\\b"), "tapping"),
		(Method10131_A("\\bclicked\\b"), "tapped"),
		(Method10131_A("\\s*(?:\\[lb\\]|\\[)Tab(?:\\[rb\\]|\\])"), ""),
		(Method10131_A("(?:\\[lb\\]|\\[)\\d(?:\\[rb\\]|\\])\\s*"), "")
	};

	private static string field11196_B;

	private static string field11197_b;

	private static string field11198_C;

	[CompilerGenerated]
	private static bool field11199_A;

	public static string Hold
	{
		get
		{
			Method10132_A();
			return field11196_B;
		}
	}

	public static string HoldCaps
	{
		get
		{
			Method10132_A();
			return field11197_b;
		}
	}

	public static bool Verbatim
	{
		[CompilerGenerated]
		get
		{
			return field11199_A;
		}
		[CompilerGenerated]
		set
		{
			field11199_A = value;
		}
	}

	private static Regex Method10131_A(string P_0)
	{
		return new Regex(P_0, RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	private static void Method10132_A()
	{
		if (!(field11198_C == Type870_c.Current))
		{
			field11198_C = Type870_c.Current;
			field11196_B = Method10137_a(Type870_c.Method6855_b("Tahan LMB"));
			field11197_b = Method10137_a(Type870_c.Method6855_b("TAHAN LMB"));
		}
	}

	public static string Method10137_a(string P_0)
	{
		if (!Type976_p.IsMobile || Verbatim || string.IsNullOrEmpty(P_0))
		{
			return P_0;
		}
		(Regex, string)[] array;
		if (Type870_c.English)
		{
			array = field11195_a;
			for (int i = 0; i < array.Length; i++)
			{
				(Regex, string) tuple = array[i];
				Regex item = tuple.Item1;
				string item2 = tuple.Item2;
				P_0 = item.Replace(P_0, item2);
			}
		}
		array = field11194_A;
		for (int i = 0; i < array.Length; i++)
		{
			(Regex, string) tuple2 = array[i];
			Regex item3 = tuple2.Item1;
			string item4 = tuple2.Item2;
			P_0 = item3.Replace(P_0, item4);
		}
		return P_0;
	}
}
