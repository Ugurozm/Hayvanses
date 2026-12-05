using odev2;
using System;

namespace HayvanSesleri
{
    public class Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad)
        {
            Tur = "Köpek";
        }

        public override string SesCikar()
        {
            return $"{Ad} ({Tur}): Hav Hav";
        }
    }
}