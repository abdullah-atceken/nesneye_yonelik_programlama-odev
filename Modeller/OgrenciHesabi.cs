using System;

namespace BankaSistemi
{
    public class OgrenciHesabi : Hesap
    {
        private string okul;

        public string Okul { get { return okul; } }

        public OgrenciHesabi(Musteri sahip, string okul) : base(sahip)
        {
            if (string.IsNullOrWhiteSpace(okul))
                throw new GecersizIslemException("Okul adı boş olamaz.");
            this.okul = okul.Trim();
        }

        public override decimal CekimLimiti()
        {
            return Math.Min(Bakiye, 2000);
        }

        public override string ToString()
        {
            return "Öğrenci  | " + base.ToString() + $" | Okul: {okul}";
        }
    }
}
