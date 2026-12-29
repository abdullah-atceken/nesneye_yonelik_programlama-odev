using System;

namespace BankaSistemi
{
    public class BirikimHesabi : Hesap
    {
        private decimal faizOrani; // aylik, yuzde

        public decimal FaizOrani { get { return faizOrani; } }

        public BirikimHesabi(Musteri sahip, decimal faizOrani) : base(sahip)
        {
            if (faizOrani < 0 || faizOrani > 100)
                throw new GecersizIslemException("Faiz oranı 0 ile 100 arasında olmalı.");
            this.faizOrani = faizOrani;
        }

        public override decimal CekimLimiti()
        {
            return Bakiye;
        }

        public void FaizEkle()
        {
            decimal faiz = Math.Round(Bakiye * faizOrani / 100, 2);
            if (faiz <= 0)
                throw new GecersizIslemException("Eklenecek faiz yok.");
            ParaYatir(faiz);
        }

        public override string ToString()
        {
            return "Birikim  | " + base.ToString() + $" | Aylık faiz: %{faizOrani}";
        }
    }
}
