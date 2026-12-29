# Banka ve Hesap Yönetim Sistemi

C# Nesne Yönelimli Programlama dönem ödevi (Ödev 3).

## Grup üyeleri
| Ad | Numara | GitHub | Yaptığı kısım |
|----|--------|--------|---------------|
|    |        |        |               |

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
