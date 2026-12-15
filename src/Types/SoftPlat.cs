using System;

namespace ServisJaya;

[Flags]
public enum SoftPlat
{
	None = 0,
	J11 = 1,
	J10 = 2,
	Pinguin = 4,
	Mentol = 8,
	Enteng = 0x10,
	Studio = 0x20,
	Kala = 0x40,
	Lengkung = 0x80,
	Jendela = 3,
	PMain = 0x8C,
	All = 0xFF
}
