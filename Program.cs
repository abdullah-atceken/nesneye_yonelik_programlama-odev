using System;
using System.Globalization;
using System.Text;
using BankaSistemi;

Console.OutputEncoding = Encoding.UTF8;
Banka banka = new Banka();
OrnekVeriler();

while (true)
{
    Console.WriteLine("\n1. Müşteri ekle\n2. Hesap aç\n3. Tümünü listele\n4. Ara\n5. Para yatır\n6. Para çek\n7. Rapor\n8. Hesap kapat\n9. Faiz ekle\n0. Çıkış");
    string secim = Oku("Seçim: ");

    try
    {
        switch (secim)
        {
            case "1":
                Musteri yeni = banka.MusteriEkle(Oku("Ad soyad: "), Oku("TC kimlik no: "));
                Console.WriteLine("Eklendi. " + yeni);
                break;
            case "2":
                HesapAc();
                break;
            case "3":
                foreach (Hesap h in banka.Hesaplar)
                    Console.WriteLine(h);
                Console.WriteLine();
                foreach (Musteri m in banka.Musteriler)
                    Console.WriteLine(m);
                break;
            case "4":
                var sonuc = banka.Ara(Oku("Ad veya hesap no: "));
                if (sonuc.Count == 0) Console.WriteLine("Sonuç yok.");
                foreach (IAranabilir x in sonuc)
                    Console.WriteLine(x);
                break;
            case "5":
                banka.ParaYatir(SayiOku("Hesap Id: "), TutarOku("Tutar: "));
                Console.WriteLine("Para yatırıldı.");
                break;
            case "6":
                banka.ParaCek(SayiOku("Hesap Id: "), TutarOku("Tutar: "));
                Console.WriteLine("Para çekildi.");
                break;
            case "7":
                foreach (string satir in banka.MusteriBakiyeRaporu())
                    Console.WriteLine(satir);
                break;
            case "8":
                banka.HesapKapat(SayiOku("Hesap Id: "));
                Console.WriteLine("Hesap kapatıldı.");
                break;
            case "9":
                banka.FaizEkle(SayiOku("Hesap Id: "));
                Console.WriteLine("Faiz eklendi.");
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
    catch (GecersizIslemException hata)
    {
        Console.WriteLine("Hata: " + hata.Message);
    }
}

void HesapAc()
{
    Musteri musteri = banka.MusteriBul(SayiOku("Müşteri Id: "));
    string tur = Oku("Tür (1-Vadesiz, 2-Birikim, 3-Öğrenci): ");
    Hesap hesap;

    if (tur == "1")
        hesap = new VadesizHesap(musteri, TutarOku("Ek hesap limiti: "));
    else if (tur == "2")
        hesap = new BirikimHesabi(musteri, TutarOku("Aylık faiz oranı (%): "));
    else if (tur == "3")
        hesap = new OgrenciHesabi(musteri, Oku("Okul: "));
    else
        throw new GecersizIslemException("Geçersiz hesap türü.");

    banka.HesapAc(hesap);
    Console.WriteLine("Açıldı. " + hesap);
}

string Oku(string soru)
{
    Console.Write(soru);
    string girdi = Console.ReadLine();
    if (girdi == null) Environment.Exit(0);
    return girdi.Trim();
}

int SayiOku(string soru)
{
    if (!int.TryParse(Oku(soru), out int sayi))
        throw new GecersizIslemException("Lütfen bir tam sayı girin.");
    return sayi;
}

decimal TutarOku(string soru)
{
    // kurus icin virgul de nokta da olur, binlik ayirac yazilmaz
    string girdi = Oku(soru).Replace(',', '.');
    int nokta = girdi.IndexOf('.');
    bool gecerli = decimal.TryParse(girdi, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                    CultureInfo.InvariantCulture, out decimal tutar);

    if (!gecerli || (nokta >= 0 && girdi.Length - nokta - 1 > 2) || tutar > 1000000000)
        throw new GecersizIslemException("Geçersiz tutar. Örnek: 1500 veya 1500,50");
    return tutar;
}

void OrnekVeriler()
{
    Musteri ali = banka.MusteriEkle("Ali Yılmaz", "11111111111");
    Musteri ayse = banka.MusteriEkle("Ayşe Demir", "22222222222");

    banka.HesapAc(new VadesizHesap(ali, 1000));
    banka.HesapAc(new BirikimHesabi(ali, 3));
    banka.HesapAc(new OgrenciHesabi(ayse, "KMÜ"));

    banka.ParaYatir(1, 500);
    banka.ParaYatir(2, 10000);
    banka.ParaYatir(3, 3000);
}
