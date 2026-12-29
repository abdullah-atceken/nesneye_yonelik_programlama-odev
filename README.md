# Banka ve Hesap Yönetim Sistemi

C# Nesne Yönelimli Programlama dönem ödevi (Ödev 3).

Ad: Abdullah Atçeken

Numara: 251109017

GitHub: -abdullahatceken4-create

Yaptığı kısım: Tüm proje (Modeller, Arayüzler, Hatalar, Servisler/Banka, Program.cs, README.md, .gitignore)

## Çalıştırma
.NET 8 SDK gerekir.

    dotnet run

## Sınıflar
- `Hesap`: soyut temel sınıf; para yatırma, çekme, kapatma
- `VadesizHesap`, `BirikimHesabi`, `OgrenciHesabi`: kendi çekim limiti olan alt sınıflar
- `Musteri`: müşteri bilgisi ve hesap listesi
- `IAranabilir`: arama arayüzü
- `GecersizIslemException`: iş kuralı hataları
- `Banka`: yönetici sınıf
- `Program.cs`: menü
