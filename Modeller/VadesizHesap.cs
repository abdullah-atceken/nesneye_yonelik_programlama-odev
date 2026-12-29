namespace BankaSistemi
{
    public class VadesizHesap : Hesap
    {
        private decimal ekHesapLimiti;

        public decimal EkHesapLimiti { get { return ekHesapLimiti; } }

        public VadesizHesap(Musteri sahip, decimal ekHesapLimiti) : base(sahip)
        {
            if (ekHesapLimiti < 0)
                throw new GecersizIslemException("Ek hesap limiti negatif olamaz.");
            this.ekHesapLimiti = ekHesapLimiti;
        }

        public override decimal CekimLimiti()
        {
            return Bakiye + ekHesapLimiti;
        }

        public override string ToString()
        {
            return "Vadesiz  | " + base.ToString() + $" | Ek limit: {ekHesapLimiti:N2}";
        }
    }
}
