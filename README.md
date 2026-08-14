# İlk Görev Uygulamam

Staj süresinde geliştirilen, ASP.NET Core MVC mimarisi ile PostgreSQL veritabanı kullanan bir görev yönetim uygulamasıdır.

Görevler, stajyerler, notlar ve kategoriler gibi temel kayıtların oluşturulması, listelenmesi, düzenlenmesi ve silinmesi (CRUD) işlemlerini kapsar.

## Ekran Görüntüsü

> Uygulamayı çalıştırdıktan sonra `http://localhost:5175` adresinden erişebilirsiniz.

## Özellikler

- **Görev Yönetimi** — Görev oluştur, düzenle, sil; stajyer ve kategori ata; tamamlandı/bekliyor durumu takibi
- **Stajyer Yönetimi** — Ad-soyad, bölüm bilgisi ve aktif/pasif durumu ile stajyer kaydı
- **Not Defteri** — Kısa çalışma notları oluştur; önemli/normal olarak işaretle
- **Kategori Sistemi** — Görevleri kategorilere ayır; kategori bazlı görev listesi ve istatistik
- **Duyuru Sayfası** — Veritabanından okunan hazır duyurular (seed data)
- **Arama & Filtreleme** — Tüm listelerde başlık araması ve durum filtreleme
- **Türkçe Dil Desteği** — PostgreSQL ICU collation ile Türkçe sıralama ve büyük/küçük harf duyarsız arama

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Framework | ASP.NET Core MVC (.NET 10) |
| Veritabanı | PostgreSQL |
| ORM | Entity Framework Core 10 |
| Veritabanı Sağlayıcı | Npgsql |
| Ön Yüz | Bootstrap 5, jQuery |
| Doğrulama | Data Annotations + jQuery Validation |

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (yerel kurulum)

## Kurulum

### 1. Depoyu klonlayın

```bash
git clone https://github.com/KULLANICI_ADINIZ/IlkGorevUygulamam.git
cd IlkGorevUygulamam
```

### 2. PostgreSQL rolünü ve veritabanını oluşturun

PostgreSQL yönetim aracında (pgAdmin, psql vb.) aşağıdaki komutları çalıştırın:

```sql
CREATE ROLE ilkgorevuygulamam_app
WITH LOGIN PASSWORD 'KENDI_PAROLANIZ';

CREATE DATABASE ilkgorevuygulamam_dev
OWNER ilkgorevuygulamam_app;
```

> `KENDI_PAROLANIZ` yerine kendi belirlediğiniz parolayı yazın.

### 3. Bağlantı bilgisini User Secrets'e kaydedin

```powershell
dotnet user-secrets set "ConnectionStrings:IlkGorevUygulamamPostgreSQL" "Host=localhost;Port=5432;Database=ilkgorevuygulamam_dev;Username=ilkgorevuygulamam_app;Password=KENDI_PAROLANIZ" --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

> **Not:** Bağlantı bilgisi kaynak kodda tutulmaz, User Secrets ile güvenli şekilde saklanır.

### 4. Uygulamayı çalıştırın

```powershell
dotnet restore
dotnet tool restore
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

İlk çalıştırmada (Development ortamında) migration otomatik uygulanır ve aşağıdaki tablolar oluşturulur:

- `Duyurular` — 3 hazır duyuru seed data olarak eklenir
- `Gorevler`
- `Stajyerler`
- `Notlar`
- `Kategoriler`

Uygulama varsayılan olarak `http://localhost:5175` adresinde açılır.

## Proje Yapısı

```
IlkGorevUygulamam/
├── IlkGorevUygulamam.sln              # Solution dosyası
├── global.json                        # .NET SDK versiyon ayarı
├── .config/dotnet-tools.json          # dotnet-ef tool tanımı
│
├── IlkGorevUygulamam.Web/
│   ├── Program.cs                     # Uygulama giriş noktası
│   ├── Controllers/
│   │   ├── HomeController.cs          # Ana sayfa
│   │   ├── DuyurularController.cs     # Duyuru listeleme
│   │   ├── GorevlerController.cs      # Görev CRUD + filtreleme
│   │   ├── StajyerlerController.cs    # Stajyer CRUD + filtreleme
│   │   ├── NotlarController.cs        # Not CRUD + filtreleme
│   │   └── KategorilerController.cs   # Kategori CRUD + görev listesi
│   ├── Models/
│   │   ├── Gorev.cs                   # Görev modeli
│   │   ├── Stajyer.cs                 # Stajyer modeli
│   │   ├── Not.cs                     # Not modeli
│   │   ├── Kategori.cs               # Kategori modeli
│   │   └── Duyuru.cs                  # Duyuru modeli
│   ├── ViewModels/
│   │   └── KategoriGorevleriViewModel.cs
│   ├── Data/
│   │   ├── IlkGorevUygulamamDbContext.cs  # EF Core DbContext
│   │   └── Migrations/               # Veritabanı migration dosyaları
│   ├── Views/                         # Razor View dosyaları
│   └── wwwroot/                       # Statik dosyalar (CSS, JS)
│
└── docs/                              # Adım adım çalışma rehberi
```

## Veritabanı İlişkileri

```
Gorev ──→ Stajyer    (FK: StajyerId, ON DELETE SET NULL)
Gorev ──→ Kategori   (FK: KategoriId, ON DELETE SET NULL)
```

## Migration Geçmişi

| Tarih | Migration | Açıklama |
|-------|-----------|----------|
| 21.07.2026 | IlkKurulum | Duyurular tablosu + seed data |
| 23.07.2026 | GorevTablosunuEkle | Görevler tablosu |
| 24.07.2026 | StajyerTablosunuEkle | Stajyerler tablosu |
| 24.07.2026 | TurkceDilDestegi | ICU collation ekleme |
| 27.07.2026 | GoreveStajyerEkle | Görev-Stajyer ilişkisi |
| 28.07.2026 | NotTablosunuEkle | Notlar tablosu |
| 30.07.2026 | KategoriTablosunuEkle | Kategoriler tablosu |
| 31.07.2026 | KategoriIliskisiEklendi | Görev-Kategori ilişkisi |
| 31.07.2026 | GoreveKategoriEkle | Kategori alanı düzenlemesi |

## Güvenlik

- Veritabanı bağlantı bilgisi **User Secrets** ile saklanır, kaynak kodda parola bulunmaz
- Uygulama yalnızca `localhost` / `127.0.0.1` adresine ve `_dev` ile biten veritabanına bağlanır
- Tüm form işlemlerinde `ValidateAntiForgeryToken` CSRF koruması aktiftir

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---

**Geliştirici:** Kerem ATLI
