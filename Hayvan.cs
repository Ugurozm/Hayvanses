using System;

namespace odev2 
{
    public abstract class Hayvan
    {
        
        public string Ad { get; set; }
        public string Tur { get; protected set; }

        protected Hayvan(string ad)
        {
            Ad = ad;
        }

       
        public abstract string SesCikar();

        
        public string SesKaydet()
        {
            return $"[KAYIT] {Ad} ({Tur})  başarıyla kaydedildi.";
        }
    }
}