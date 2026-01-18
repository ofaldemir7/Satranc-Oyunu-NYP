# NYP Satranç Oyunu Projesi

Bu proje, BIL207 Nesne Yönelimli Programlama dersi kapsamında geliştirilmiş, C# Windows Forms tabanlı bir satranç oyunudur.

##  Kurulum ve Çalıştırma (Installation)

Projenin çalıştırılabilmesi için bilgisayarınızda **Visual Studio** yüklü olmalıdır.

1. Projeyi sağ üstteki yeşil `Code` butonuna basıp `Download ZIP` diyerek indirin.
2. Klasörü zipten çıkarın.
3. Klasör içindeki `SatrancOyunu.sln` dosyasına çift tıklayarak Visual Studio'da açın.
4. Çözüm Gezgini'nde (Solution Explorer) projeye sağ tıklayın ve "Derle" (Build) seçeneğini seçin.
5. Üst menüden **Start** butonuna basarak oyunu başlatın.

**Not:** Başlangıç formu `MenuForm` olarak ayarlanmıştır.

## Bağımlılıklar (Dependencies)

Proje saf **.NET Framework (Windows Forms)** kullanılarak yazılmıştır.
* Herhangi bir harici kütüphane (NuGet paketi) gerektirmez.
* Herhangi bir veritabanı kurulumu (SQL Server vb.) **gerektirmez**. Veriler bellek içi (In-Memory) yönetilmektedir.

##  Sürüm Geçmişi

* **v1.0:** Temel taş hareketleri, Polimorfizm yapısı, Interface entegrasyonu.
* **v1.1:** Rok, Terfi ve Şah/Mat kontrol mekanizmaları eklendi.
* **v1.2:** Arayüz iyileştirmeleri, Geri Alma (Undo) ve Süre (Timer) özellikleri eklendi.
