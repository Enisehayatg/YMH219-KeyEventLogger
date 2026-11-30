# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (NTP) dersi kapsamında geliştirilmiş, **eğitsel amaçlı** cross-platform bir **Key Event Logger** masaüstü uygulamasıdır. Uygulama, klavye olaylarının (`KeyDown` / `KeyUp`) nesne yönelimli bir mimariyle yakalanmasını, canlı olarak izlenmesini, temel istatistiklerin hesaplanmasını ve dosya sistemine aktarılmasını gösterir.

---

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform / Çatı:** .NET 8 (`net8.0`)
- **Kullanıcı Arayüzü:** Avalonia UI (`11.3.11`, Fluent Theme)
- **Mimari Yaklaşım:** Arayüz (`IFileExportService`), servis (`KeyLoggerService`, `FileExportService`) ve model (`KeyLogEntry`) katmanlarına ayrılmış temiz OOP mimarisi

### Proje Yapısı

```text
YMH219-KeyEventLogger/
├── KeyEventLogger.sln
├── README.md
├── .gitignore
├── screenshots/
│   ├── ss1.png
│   └── ss2.png
└── src/
    └── KeyEventLogger/
        ├── KeyEventLogger.csproj
        ├── Program.cs
        ├── App.axaml / App.axaml.cs
        ├── Interfaces/
        │   └── IFileExportService.cs
        ├── Models/
        │   └── KeyLogEntry.cs
        ├── Services/
        │   ├── FileExportService.cs
        │   └── KeyLoggerService.cs
        └── Views/
            └── MainWindow.axaml / MainWindow.axaml.cs
```

---

## Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (veya uyumlu üst sürüm .NET SDK)
- macOS veya Windows işletim sistemi

### Adımlar

1. Depoyu klonlayın ve proje dizinine geçin:

   ```bash
   git clone https://github.com/Enisehayatg/YMH219-KeyEventLogger.git
   cd YMH219-KeyEventLogger
   ```

2. Bağımlılıkları yükleyin:

   ```bash
   dotnet restore
   ```

3. Uygulamayı çalıştırın:

   ```bash
   dotnet run --project src/KeyEventLogger/KeyEventLogger.csproj
   ```

---

## Uygulamanın Temel Özellikleri ve Güvenlik Kapsamı

### Güvenlik Kapsamı

- Uygulama **kesinlikle global sistem hook'u (system-wide hook) kullanmaz**.
- Tuş girişleri **yalnızca uygulamanın kendi ana penceresi (`MainWindow`) aktifken / odaktayken** Avalonia'nın pencere düzeyindeki `KeyDown` ve `KeyUp` olayları (`RoutingStrategies.Tunnel`) aracılığıyla yakalanır.
- Pencere odak dışına çıktığında (`IsActive == false`) kayıt işlemi güvenlik gereği tuş yakalamayı durdurur ve arayüzdeki odak göstergesi durumu kullanıcıya bildirir.

### Temel Özellikler

- **Kayıt Kontrolü ve Durum Göstergesi:** Üst araç çubuğunda **Başlat**, **Durdur**, **Temizle** ve **Kaydet (.txt)** butonları ile `KeyUp` olaylarını filtreleme seçeneği bulunur. Kayıt durumu renkli rozetle (**Kayıt Aktif** - yeşil / **Durduruldu** - kırmızı) anlık olarak gösterilir.
- **Canlı Log Listesi:** Yakalanan her tuş olayı tarih-saat (`yyyy-MM-dd HH:mm:ss.fff`), olay türü (`KeyDown` / `KeyUp`), tuş adı ve varsa niteleyici tuşlar (`Shift`, `Control`, `Alt`, `Meta`) ile canlı olarak listelenir.
- **İstatistik Özeti:** Ekrandaki özet kartlarda **Toplam Basılan Tuş (`KeyDown`)**, **En Sık Kullanılan Tuş** ve **Toplam Log Kaydı** anlık olarak güncellenir.
- **Dosyaya Kaydetme (`.txt`):** **Kaydet (.txt)** butonuna basıldığında kullanıcının seçtiği konuma (veya dosya seçici desteklenmiyorsa varsayılan dizine) `FileExportService` içindeki `StreamWriter` ile UTF-8 formatında kayıt yapılır; olası dosya/GÇ hataları `try-catch` bloklarıyla yakalanarak kullanıcıya bildirilir.

---

## Ekran Görüntüleri

### Ana Uygulama Penceresi ve Canlı Log Listesi

![Ana Uygulama Penceresi](screenshots/ss1.png)

### Dosya Kaydetme (`.txt` Dışa Aktarım) Penceresi

![Dosya Kaydetme Penceresi](screenshots/ss2.png)

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- **Cross-Platform UI Tercihi:** Proje **macOS** geliştirme ortamında geliştirildiği ve ders kapsamında hem macOS hem Windows üzerinde sorunsuz çalışması hedeflendiği için Windows'a özgü WinForms/WPF yerine cross-platform **Avalonia UI** tercih edilmiştir.
- **Odak Kısıtlaması:** Eğitsel amaç ve güvenlik gereksinimleri doğrultusunda arka planda veya başka uygulamalar odaktayken tuş girişleri izlenmez.
- **Çalışma Zamanı Uyumluluğu:** Proje `net8.0` hedeflenerek yapılandırılmıştır; yalnızca .NET 9 veya .NET 10 runtime bulunan ortamlarda da doğrudan çalışabilmesi için `.csproj` dosyasında `<RollForward>Major</RollForward>` ayarı etkinleştirilmiştir.

---

## Öğrenci Bilgileri

- **Ad Soyad:** Enise Hayat Göğebakan
- **Öğrenci No:** 220541065
