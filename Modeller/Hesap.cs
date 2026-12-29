using System;

namespace BankaSistemi
{
    public abstract class Hesap : IAranabilir
    {
        private static int sayac = 0;
        private int id;
        private Musteri sahip;
        private DateTime acilisTarihi;

        public int Id { get { return id; } }
        public string HesapNo { get { return "TR" + (1000 + id); } }
        public Musteri Sahip { get { return sahip; } }
        public DateTime AcilisTarihi { get { return acilisTarihi; } }
        public decimal Bakiye { get; private set; }
        public HesapDurumu Durum { get; private set; }

        protected Hesap(Musteri sahip)
        {
            if (sahip == null)
                throw new GecersizIslemException("Hesabın bir sahibi olmalı.");

            this.sahip = sahip;
            acilisTarihi = DateTime.Now;
            Durum = HesapDurumu.Aktif;
            id = ++sayac;
        }

        public abstract decimal CekimLimiti();

        public void ParaYatir(decimal tutar)
        {
            Kontrol(tutar);
            Bakiye += tutar;
        }

        public void ParaCek(decimal tutar)
        {
            Kontrol(tutar);
            if (tutar > CekimLimiti())
                throw new GecersizIslemException($"Çekim limiti aşıldı. Limit: {CekimLimiti():N2} TL");
            Bakiye -= tutar;
        }

        public void Kapat()
        {
            if (Durum == HesapDurumu.Kapali)
                throw new GecersizIslemException("Hesap zaten kapalı.");
            if (Bakiye != 0)
                throw new GecersizIslemException("Bakiyesi sıfır olmayan hesap kapatılamaz.");
            Durum = HesapDurumu.Kapali;
        }

        private void Kontrol(decimal tutar)
        {
            if (Durum == HesapDurumu.Kapali)
                throw new GecersizIslemException("Kapalı hesapta işlem yapılamaz.");
            if (tutar <= 0)
                throw new GecersizIslemException("Tutar sıfırdan büyük olmalı.");
        }

        public bool Eslesir(string metin)
        {
            return HesapNo.Contains(metin, StringComparison.OrdinalIgnoreCase) || sahip.Eslesir(metin);
        }

        public override string ToString()
        {
            return $"Id: {id} | {HesapNo} | {sahip.AdSoyad} | Bakiye: {Bakiye:N2} TL | {Durum}";
        }
    }
}
