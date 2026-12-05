using odev2;
using System;

namespace HayvanSesleri
{
    public class Ordek : Hayvan
    {
        public Ordek(string ad) : base(ad)
        {
            Tur = "Ördek";
        }

        public override string SesCikar()
        {
            return $"{Ad} ({Tur}): Vak Vak";
        }
    }
}