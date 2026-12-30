using System;

namespace Zajednicko
{
    public enum TipPoruke { Pocetak, Podmornice, Igraci, Izbor, Tabla, Polje, Rezultat, Kraj, Nova }

    [Serializable]
    public class Poruka
    {
        public TipPoruke Tip { get; set; }
        public int Broj { get; set; }                       // id igraca ili broj polja
        public int Dimenzija { get; set; }
        public string Tekst { get; set; } = "";
        public int[] Polja { get; set; } = new int[0];      // podmornice, tabla ili preostale podmornice po igracu
    }
}
