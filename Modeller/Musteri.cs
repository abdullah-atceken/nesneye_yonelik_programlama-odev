using System;
using System.Collections.Generic;
using System.Linq;

namespace BankaSistemi
{
    public class Musteri : IAranabilir
    {
        private static int sayac = 0;
        private int id;
        private string adSoyad;
        private string tcKimlikNo;
        private List<Hesap> hesaplar = new List<Hesap>();

        public int Id { get { return id; } }
        public string AdSoyad { get { return adSoyad; } }
        public string TcKimlikNo { get { return tcKimlikNo; } }
        public IReadOnlyList<Hesap> Hesaplar { get { return hesaplar.AsReadOnly(); } }

        public Musteri(string adSoyad, string tcKimlikNo)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new GecersizIslemException("Ad boş olamaz.");
            if (tcKimlikNo == null || tcKimlikNo.Length != 11 || !tcKimlikNo.All(c => c >= '0' && c <= '9'))
                throw new GecersizIslemException("TC kimlik no 11 haneli rakam olmalı.");

            this.adSoyad = adSoyad.Trim();
            this.tcKimlikNo = tcKimlikNo;
            id = ++sayac;
        }

        // sadece Banka sinifi hesap ekler
        internal void HesapEkle(Hesap hesap)
        {
            hesaplar.Add(hesap);
        }

        public bool Eslesir(string metin)
        {
            return adSoyad.Contains(metin, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            return $"Müşteri {id}: {adSoyad} (TC: {tcKimlikNo})";
        }
    }
}
