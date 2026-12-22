# Özel Okul Otomasyon Sistemi

Fırat Üniversitesi, YMH219 Nesne Tabanlı Programlama dersi projesi. Öğrenci, öğretmen, veli, yoklama, sınav, not ve ücret takibini tek yerde toplayan bir Windows masaüstü uygulaması.

Proje raporu: [docs/NTP_Proje_Raporu.docx](docs/NTP_Proje_Raporu.docx)

## Özellikler

- Kontrol paneli, öğrenci, öğretmen, veli, sınıf ve ders yönetimi
- Yoklama, sınav ve toplu not girişi
- Ücret ve ödeme takibi
- Beş rapor ve Excel'e aktarma
- Kural tabanlı öğrenci risk analizi
- Yapay zekâ (Groq): veli mesajı taslağı, öğretmen önerisi, karne yorumu, rapor özeti

## Teknolojiler

C#, .NET 8, WinForms, DevExpress 25.2, Entity Framework Core 8, SQL Server LocalDB

## Katmanlar

| Proje | Görevi |
|---|---|
| `SchoolAutomation.UI` | Ekranlar |
| `SchoolAutomation.BLL` | İş kuralları |
| `SchoolAutomation.DAL` | Veritabanı erişimi |
| `SchoolAutomation.Entities` | Tablo sınıfları ve DTO'lar |
| `SchoolAutomation.AI` | Groq bağlantısı |
| `SchoolAutomation.Common` | Tema ve metinler |

## Çalıştırma

Gerekenler: Visual Studio 2022, .NET 8 SDK, SQL Server LocalDB. DevExpress paketleri NuGet'ten iner, lisans yoksa deneme modunda çalışır.

1. `SchoolAutomation.sln` dosyasını Visual Studio 2022 ile açın.
2. `src/SchoolAutomation.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın. Yapay zekâ için kendi [Groq](https://console.groq.com/keys) anahtarınızı yazın.
3. `SchoolAutomation.UI` projesini başlangıç projesi yapıp F5'e basın. Veritabanı ilk açılışta oluşur.
4. `admin` / `Admin123!` ile girin. Bu yalnızca demo hesabıdır.

Örnek veri için program bir kez açıldıktan sonra `ornek_veri/ORNEK_VERI_YUKLE.cmd` dosyasını çalıştırın. Kişilerin tamamı uydurmadır.
