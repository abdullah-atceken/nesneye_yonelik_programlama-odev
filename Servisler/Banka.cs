using System.Collections.Generic;
using System.Linq;

namespace BankaSistemi
{
    public class Banka
    {
        private List<Musteri> musteriler = new List<Musteri>();
        private List<Hesap> hesaplar = new List<Hesap>();

        public IReadOnlyList<Musteri> Musteriler { get { return musteriler.AsReadOnly(); } }
        public IReadOnlyList<Hesap> Hesaplar { get { return hesaplar.AsReadOnly(); } }

        public Musteri MusteriEkle(string adSoyad, string tc)
        {
            if (musteriler.Any(m => m.TcKimlikNo == tc))
                throw new GecersizIslemException("Bu TC ile kayıtlı müşteri var.");

            Musteri musteri = new Musteri(adSoyad, tc);
            musteriler.Add(musteri);
            return musteri;
        }

        public Musteri MusteriBul(int id)
        {
            Musteri musteri = musteriler.FirstOrDefault(m => m.Id == id);
            if (musteri == null)
                throw new GecersizIslemException($"{id} numaralı müşteri bulunamadı.");
            return musteri;
        }

        private Hesap HesapBul(int id)
        {
            Hesap hesap = hesaplar.FirstOrDefault(h => h.Id == id);
            if (hesap == null)
                throw new GecersizIslemException($"{id} numaralı hesap bulunamadı.");
            return hesap;
        }

        public void HesapAc(Hesap hesap)
        {
            // kapali hesaplar 3 hesap sinirina sayilmiyor
            if (hesap.Sahip.Hesaplar.Count(h => h.Durum == HesapDurumu.Aktif) >= 3)
                throw new GecersizIslemException("Bir müşterinin en fazla 3 hesabı olabilir.");

            hesaplar.Add(hesap);
            hesap.Sahip.HesapEkle(hesap);
        }

        public List<IAranabilir> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new GecersizIslemException("Aranacak metin boş olamaz.");

            List<IAranabilir> tumu = new List<IAranabilir>();
            tumu.AddRange(musteriler);
            tumu.AddRange(hesaplar);
            return tumu.Where(x => x.Eslesir(metin.Trim())).ToList();
        }

        public void ParaYatir(int hesapId, decimal tutar)
        {
            HesapBul(hesapId).ParaYatir(tutar);
        }

        public void ParaCek(int hesapId, decimal tutar)
        {
            HesapBul(hesapId).ParaCek(tutar);
        }

        public void HesapKapat(int hesapId)
        {
            HesapBul(hesapId).Kapat();
        }

        public void FaizEkle(int hesapId)
        {
            if (HesapBul(hesapId) is BirikimHesabi birikim)
                birikim.FaizEkle();
            else
                throw new GecersizIslemException("Faiz sadece birikim hesabına eklenir.");
        }

        public List<string> MusteriBakiyeRaporu()
        {
            List<string> satirlar = new List<string>();
            foreach (Musteri m in musteriler)
                satirlar.Add($"{m.AdSoyad}: {m.Hesaplar.Count} hesap, toplam {m.Hesaplar.Sum(h => h.Bakiye):N2} TL");

            satirlar.Add($"Bankanın toplam mevduatı: {hesaplar.Sum(h => h.Bakiye):N2} TL");
            return satirlar;
        }
    }
}
