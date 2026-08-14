# İlk Görev Uygulamam

## Projenin kurulması ve veritabanı işlemleri

Bu rehberde önce yerel PostgreSQL bağlantısı hazırlanır ve uygulama çalıştırılır. Bağlantı doğruysa Duyurular sayfasında veritabanından okunan üç kayıt görünür.

Görev, Stajyer ve Notlar bölümleri sırayla hazırlanacaktır. Görev bölümünde model, tablo, listeleme, ekleme, düzenleme, silme ve arama işlemleri uygulanır. Stajyer bölümünde aynı işlemler daha kısa açıklamalarla tekrarlanır. Notlar bölümündeki işlemlerin bir kısmı alıştırma olarak bırakılır.

Eklenen kayıtlar PostgreSQL'de saklanır ve uygulama yeniden başlatıldığında korunur. Duyurular sayfası da aynı veritabanını kullanır.

Her bölümün sonunda uygulamayı çalıştırıp sonucu kontrol et. Bir hata varsa sonraki bölüme geçmeden düzelt.

Çalışacağımız ana klasör:

`C:\Projeler_test\IlkGorevUygulamam`

Çözüm dosyası:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.sln`

Web projesi:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web`

Bütün komutları ana klasörde çalıştır. Terminali açıp şu komutu yaz:

```powershell
Set-Location C:\Projeler_test\IlkGorevUygulamam
```

Komut satırındaki yol `IlkGorevUygulamam` ile bitmelidir.

---

## PostgreSQL rolünü ve veritabanını oluşturma

PostgreSQL bilgisayarında kurulu olmalıdır. Uygulamanın bağlantıda kullanacağı bir rol ve kayıtların tutulacağı bir veritabanı oluşturulacaktır. Rol bağlantıda kullanılan kullanıcı hesabıdır. Veritabanı uygulamanın tablolarını ve kayıtlarını tutar.

pgAdmin'i aç. Sunucuya bağlan, **Query Tool** penceresini aç ve aşağıdaki iki komutu çalıştır. `KENDI_PAROLANIZ` yerine bu çalışma için belirlediğin parolayı yaz.

```sql
CREATE ROLE ilkgorevuygulamam_app
WITH LOGIN
PASSWORD 'KENDI_PAROLANIZ';
```

```sql
CREATE DATABASE ilkgorevuygulamam_dev
WITH OWNER ilkgorevuygulamam_app
ENCODING 'UTF8';
```

SQL komutunda kullanılan parola, User Secrets komutunda da aynı olmalıdır. `KENDI_PAROLANIZ` metnini parola olarak kullanma. Parolayı kaynak dosyasına, ekran görüntüsüne veya çalışma notuna ekleme.

Komut başarılı olduğunda pgAdmin sol taraftaki **Login/Group Roles** bölümünde `ilkgorevuygulamam_app`, **Databases** bölümünde `ilkgorevuygulamam_dev` görünür. Liste hemen yenilenmezse ilgili başlığa sağ tıklayıp **Refresh** seçeneğine bas.

“role already exists” veya “database already exists” mesajı, aynı adla daha önce bir kayıt oluşturulduğunu gösterir. Kaydı silmeden önce bu uygulamaya ait olduğunu doğrula. Parola bilinmiyorsa eğitim sorumlusuyla birlikte rol parolasını yenile. Başka bir projeye ait olabilecek veritabanını silme.

Veritabanı adındaki `_dev` eki geliştirme veritabanını belirtir. Proje, yanlış bir veritabanına bağlanmayı önlemek için adı `_dev` ile bitmeyen bağlantıları kabul etmez.

### Bağlantı bilgisini User Secrets'a kaydetme

Uygulamanın sunucu, veritabanı ve rol bilgileri kaynak kodda tutulmaz. Bağlantı bilgisi .NET User Secrets alanına kaydedilir.

Terminalin `C:\Projeler_test\IlkGorevUygulamam` klasöründe olduğundan emin ol. Aşağıdaki komutta yine `KENDI_PAROLANIZ` bölümünü SQL komutunda kullandığın gerçek parolayla değiştir:

```powershell
dotnet user-secrets set "ConnectionStrings:IlkGorevUygulamamPostgreSQL" "Host=localhost;Port=5432;Database=ilkgorevuygulamam_dev;Username=ilkgorevuygulamam_app;Password=KENDI_PAROLANIZ" --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Komut başarılı olduğunda terminal kayıt mesajı gösterir. Bağlantı değerini `appsettings.json` dosyasına ekleme. User Secrets bilgisi yalnız yerel kullanıcı hesabında tutulur ve proje klasörüyle birlikte paylaşılmaz.

Önce projenin gerekli paketlerini indir:

```powershell
dotnet restore .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Ardından projenin kullandığı yerel aracı hazırla:

```powershell
dotnet tool restore
```

Gerekli `dotnet-ef` sürümü projenin araç bildiriminde tanımlıdır. Ayrıca global bir sürüm kurulması gerekmez.

Uygulamayı çalıştır:

```powershell
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

İlk açılış birkaç saniye sürebilir. Uygulama hazır migration dosyasını uygular ve `Duyurular` tablosunu oluşturur. Migration, kodda tanımlanan tablo değişikliğinin veritabanına hangi sırayla uygulanacağını kaydeden dosyadır. İlerleyen bölümlerde yeni migration dosyaları oluşturulacaktır.

Tarayıcıda **İlk Görev Uygulamam** sayfası açılmalıdır. Ana sayfada **Bağlantı kuruldu** bilgisi görünür. Üst menüde **Duyurular** bağlantısına bas. Şu üç kart görünmelidir:

- Veritabanı bağlantısı
- Ana sayfa metni
- Sonraki bölümler

Bu üç kayıt controller içinde yazılı bir listeden gelmez. PostgreSQL'deki `Duyurular` tablosundan okunur. pgAdmin'de `ilkgorevuygulamam_dev` veritabanına ait Query Tool'u aç ve şu sorguyu çalıştır:

```sql
SELECT "Id", "Baslik", "Aciklama"
FROM "Duyurular"
ORDER BY "Id";
```

Ekrandaki üç duyuru sorgu sonucunda da görünmelidir. Veritabanındaki `__EFMigrationsHistory` tablosu uygulanmış migration kayıtlarını tutar. Uygulama bu kayıtlar sayesinde tabloları her açılışta yeniden oluşturmaz.

Uygulamayı durdur, yeniden çalıştır ve Duyurular sayfasını tekrar aç. Kayıtlar yeniden görünmelidir. Bu sonuç bağlantının çalıştığını, tablonun oluştuğunu ve verilerin korunduğunu gösterir.

### Bağlantı hatalarını kontrol etme

Bağlantı kurulamazsa ilk hata satırını kontrol et.

- “Veritabanı bağlantısı bulunamadı” mesajı gelirse User Secrets komutundaki anahtarın tam olarak `ConnectionStrings:IlkGorevUygulamamPostgreSQL` olduğuna bak.
- “password authentication failed” mesajı, SQL komutundaki parola ile User Secrets içindeki parolanın aynı olmadığını söyler.
- “database does not exist” mesajında veritabanı adını kontrol et. Doğru ad `ilkgorevuygulamam_dev` olmalı.
- “connection refused” mesajı gelirse PostgreSQL hizmetinin çalışıp çalışmadığına ve portun `5432` olup olmadığına bak.
- Uygulama “yalnızca yerel PostgreSQL” diyorsa Host değerini `localhost` veya `127.0.0.1` yap.
- Uygulama veritabanı adının `_dev` ile bitmesini istiyorsa farklı bir veritabanı adı yazmışsındır.

Parolayı hata mesajını göstermek için ekrana yazdırma. Sorunu, bağlantıdaki parçaları tek tek kontrol ederek bul.

---

## Ana sayfadaki metni değiştirme

Ana sayfadaki metni değiştirmek için şu dosyayı aç:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Home\Index.cshtml`

Dosyada aşağıdaki satırı bul:

```cshtml
<p class="change-sentence">Bu uygulamada görev kayıtları takip edilir.</p>
```

Yalnız bu satırdaki cümleyi değiştir:

```cshtml
<p class="change-sentence">Görev, stajyer ve not kayıtları bu uygulamada yönetilir.</p>
```

Dosyayı kaydet ve sayfayı yenile. Yeni metin ana sayfada görünmelidir. `.cshtml` uzantılı bu dosya sayfanın görünümünü tanımlar ve **view** olarak adlandırılır.

Duyurular sayfasının metni şu dosyadadır:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Duyurular\Index.cshtml`

Başlığın altındaki şu paragrafı bul:

```cshtml
<p>Aşağıdaki kayıtlar PostgreSQL'deki Duyurular tablosundan okunur.</p>
```

Bu paragraf view dosyasında sabittir. Kart başlıkları ve açıklamaları ise veritabanından gelir. View metnini değiştirmek veritabanındaki duyuru kayıtlarını değiştirmez.

Duyurular bölümünde dört dosya birlikte çalışır. `Models\Duyuru.cs` bir duyurunun alanlarını tanımlar. `Data\IlkGorevUygulamamDbContext.cs` dosyası `Duyurular` tablosunu tanır. `Controllers\DuyurularController.cs` kayıtları veritabanından alır. `Views\Duyurular\Index.cshtml` gelen kayıtları kart olarak gösterir.

Duyuru kayıtları ekrana şu sırayla gelir:

**Duyuru kaydı → veritabanı tablosu → controller → view → ekrandaki kart**

Görev bölümü de aynı dosya sırasıyla hazırlanacaktır.

---

## Görev modelini oluşturma

Görev kaydında numara, başlık, isteğe bağlı açıklama ve tamamlanma bilgisi tutulacaktır. Bu alanları tanımlayan dosyayı oluştur.

`Models` klasöründe şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Models\Gorev.cs`

Dosyanın tamamı şöyle olsun:

```csharp
using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models;

public class Gorev
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Görev başlığını yazmalısın.")]
    [StringLength(100, ErrorMessage = "Görev başlığı 100 karakterden uzun olamaz.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama 500 karakterden uzun olamaz.")]
    public string? Aciklama { get; set; }

    public bool TamamlandiMi { get; set; }
}
```

Bu sınıf uygulamada model veya entity olarak adlandırılır. Sınıftaki property'ler bir görev kaydının alanlarını tanımlar.

`Id` her kaydı diğerlerinden ayıran numaradır ve yeni kayıt eklenirken PostgreSQL tarafından üretilir. `Baslik` alanı `Required` nedeniyle boş bırakılamaz. `StringLength(100)` başlığın en fazla 100 karakter olacağını belirtir. `Aciklama` yanındaki `?` bu alanın boş olabileceğini gösterir. `TamamlandiMi` doğru veya yanlış değeri tutar.

Bu dosyanın kaydedilmesi `Gorevler` tablosunu oluşturmaz. Modelin DbContext'e eklenmesi ve migration hazırlanması gerekir.

### Görev modelini DbContext'e ekleme

Şu dosyayı aç:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Data\IlkGorevUygulamamDbContext.cs`

`Duyurular` satırının hemen altına bu satırı ekle:

```csharp
public DbSet<Gorev> Gorevler => Set<Gorev>();
```

`DbSet<Gorev>`, controller'da görev kayıtlarına erişmek için kullanılır. `_dbContext.Gorevler` ifadesi bu tanımı kullanır.

`OnModelCreating` metodunda Duyuru ayarlarının kapanışından sonra ve metodun son `}` işaretinden önce Görev ayarlarını ekle:

```csharp
modelBuilder.Entity<Gorev>(entity =>
{
    entity.ToTable("Gorevler");

    entity.HasKey(gorev => gorev.Id);

    entity.Property(gorev => gorev.Baslik)
        .HasMaxLength(100)
        .IsRequired();

    entity.Property(gorev => gorev.Aciklama)
        .HasMaxLength(500);
});
```

Dosyanın bu aşamadaki tam hâli aşağıdadır. Eklediğin satırların yerini bu sürümle karşılaştır:

```csharp
using IlkGorevUygulamam.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Data;

public class IlkGorevUygulamamDbContext : DbContext
{
    public IlkGorevUygulamamDbContext(DbContextOptions<IlkGorevUygulamamDbContext> options)
        : base(options)
    {
    }

    public DbSet<Duyuru> Duyurular => Set<Duyuru>();
    public DbSet<Gorev> Gorevler => Set<Gorev>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Duyuru>(entity =>
        {
            entity.ToTable("Duyurular");

            entity.HasKey(duyuru => duyuru.Id);

            entity.Property(duyuru => duyuru.Baslik)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(duyuru => duyuru.Aciklama)
                .HasMaxLength(500)
                .IsRequired();

            entity.HasData(
                new Duyuru
                {
                    Id = 1,
                    Baslik = "Veritabanı bağlantısı",
                    Aciklama = "Bu kayıt Duyurular tablosundan okunur."
                },
                new Duyuru
                {
                    Id = 2,
                    Baslik = "Ana sayfa metni",
                    Aciklama = "Views/Home/Index.cshtml dosyasındaki açıklama metnini değiştir."
                },
                new Duyuru
                {
                    Id = 3,
                    Baslik = "Sonraki bölümler",
                    Aciklama = "Görev, Stajyer ve Notlar ekranları rehberde sırasıyla hazırlanır."
                });
        });

        modelBuilder.Entity<Gorev>(entity =>
        {
            entity.ToTable("Gorevler");

            entity.HasKey(gorev => gorev.Id);

            entity.Property(gorev => gorev.Baslik)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(gorev => gorev.Aciklama)
                .HasMaxLength(500);
        });
    }
}
```

Yukarıdaki karşılaştırma bloğunda adları kontrol et. Derlemeden önce yapıcı metot satırı şu biçimde olmalıdır:

```csharp
public IlkGorevUygulamamDbContext(DbContextOptions<IlkGorevUygulamamDbContext> options)
```

Dosyayı kaydet. Görev modeli kodda tanımlanmıştır; PostgreSQL tablosu ise migration uygulandıktan sonra oluşacaktır.

### Görev tablosu için migration oluşturma

Uygulama çalışıyorsa durdur. Terminalde çözüm kökünde olduğundan emin ol ve önce derle:

```powershell
dotnet build .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Derleme başarılıysa migration oluştur:

```powershell
dotnet ef migrations add GorevTablosunuEkle --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --startup-project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --output-dir Data\Migrations
```

`GorevTablosunuEkle` migration adıdır. Komut `Data\Migrations` klasörüne zaman damgalı bir migration dosyası ve güncel model kaydı ekler. Dosyada `CreateTable` ve `Gorevler` ifadeleri bulunmalıdır. Bu dosyayı elle değiştirme.

Migration'ı uygulamak için projeyi yeniden çalıştır:

```powershell
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Development ortamında uygulama açılırken bekleyen migration'ları kendisi uygular. Terminalde migration çalıştığını belirten satırlar görebilirsin. pgAdmin'de `ilkgorevuygulamam_dev` veritabanının **Schemas → public → Tables** bölümünü yenile. `Gorevler` tablosu görünmelidir.

Şu sorguyu çalıştır:

```sql
SELECT "Id", "Baslik", "Aciklama", "TamamlandiMi"
FROM "Gorevler"
ORDER BY "Id";
```

Henüz görev eklemediğimiz için sonuç boş olur. Boş sonuç hata değildir; tablonun hazır olduğunu gösterir. Uygulamayı bir kez daha kapatıp aç. `Gorevler` tablosunun yerinde kaldığını ve migration'ın yeniden tablo oluşturmaya çalışmadığını gör. `__EFMigrationsHistory` tablosunda `GorevTablosunuEkle` adını taşıyan kayıt da bulunur.

Migration sırasında “relation already exists” benzeri bir hata alınırsa veritabanını veya migration dosyalarını silme. Önce `__EFMigrationsHistory` kaydı ile `Data\Migrations` klasöründeki dosyaların aynı sırayı gösterip göstermediğini kontrol et. Sıralama farklıysa eğitim sorumlusuna bildir.

---

## Görevleri veritabanından listeleme

`Gorevler` tablosundaki kayıtları okumak için şu controller dosyasını oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Controllers\GorevlerController.cs`

Dosyanın başlangıç sürümü şöyledir:

```csharp
using IlkGorevUygulamam.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers;

public class GorevlerController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public GorevlerController(IlkGorevUygulamamDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var gorevler = await _dbContext.Gorevler
            .AsNoTracking()
            .OrderBy(gorev => gorev.Id)
            .ToListAsync(cancellationToken);

        return View(gorevler);
    }
}
```

Controller, sayfa açıldığında çalışacak işlemi tanımlar. `IlkGorevUygulamamDbContext` yapıcı metotla alınır ve `_dbContext` alanında tutulur. Controller içinde yeni bir bağlantı oluşturulmaz.

`_dbContext.Gorevler` görev tablosundan başlayan sorguyu tanımlar. `OrderBy` kayıtları küçük numaradan büyüğe sıralar. `ToListAsync` sorguyu PostgreSQL'e gönderir ve gelen kayıtları listeye çevirir. `await` veritabanı işlemi tamamlanana kadar action'ın uygun biçimde beklemesini sağlar.

`AsNoTracking`, yalnız okunacak kayıtların değişiklik takibine alınmasını önler. Düzenleme işlemlerinde kayıt farklı bir yöntemle alınacaktır.

View dosyası henüz olmadığı için menü bağlantısını eklemeden önce sayfayı tamamla.

### Görev listesi view'ını oluşturma

`Views` altında `Gorevler` klasörü oluştur. İçine şu dosyayı ekle:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\Index.cshtml`

Dosyanın tamamı şöyle olsun:

```cshtml
@model List<Gorev>

@{
    ViewData["Title"] = "Görevler";
}

<div class="mb-4">
    <p class="text-uppercase text-muted small mb-1">Veritabanı kayıtları</p>
    <h1>Görevler</h1>
    <p class="text-muted">Bu listedeki kayıtlar PostgreSQL'deki Gorevler tablosundan gelir.</p>
</div>

@if (Model.Count == 0)
{
    <div class="alert alert-info">
        Kayıtlı görev bulunamadı.
    </div>
}
else
{
    <div class="table-responsive">
        <table class="table table-striped align-middle">
            <thead>
                <tr>
                    <th>Başlık</th>
                    <th>Durum</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var gorev in Model)
                {
                    <tr>
                        <td>@gorev.Baslik</td>
                        <td>
                            @if (gorev.TamamlandiMi)
                            {
                                <span class="badge text-bg-success">Tamamlandı</span>
                            }
                            else
                            {
                                <span class="badge text-bg-warning">Bekliyor</span>
                            }
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
}
```

En üstteki `@model List<Gorev>` bu sayfanın bir görev listesi beklediğini belirtir. Controller'daki `return View(gorevler)` satırı bu listeyi view'a gönderir. Liste boşsa bilgi mesajı görünür. Liste doluysa `foreach` her görev için bir tablo satırı oluşturur.

Controller ve view tamamlandıktan sonra menü bağlantısını eklemek için şu dosyayı aç:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Shared\_Layout.cshtml`

**Duyurular** bağlantısının bulunduğu `li` bloğundan sonra şunu ekle:

```cshtml
<li class="nav-item">
    <a class="nav-link" asp-controller="Gorevler" asp-action="Index">Görevler</a>
</li>
```

Projeyi çalıştır ve menüden **Görevler** bağlantısına bas. “Kayıtlı görev bulunamadı” mesajı görünmelidir. Bu sonuç PostgreSQL sorgusunun çalıştığını ve boş listenin view tarafından doğru gösterildiğini doğrular.

---

## Görev ekleme işlemi

Bu bölümde kullanıcıdan başlık ve açıklama alan bir form hazırlanacaktır. Controller geçerli formu PostgreSQL'e kaydedecek ve görev listesine yönlendirecektir.

Önce `GorevlerController.cs` dosyasına, `Index` metodunun altına formu açan metodu ekle:

```csharp
[HttpGet]
public IActionResult Create()
{
    return View();
}
```

Bu action yalnız form sayfasını açar. Henüz veritabanına kayıt göndermez.

Aynı adla POST action'ını ekle:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    Gorev gorev,
    CancellationToken cancellationToken)
{
    if (!ModelState.IsValid)
    {
        return View(gorev);
    }

    _dbContext.Gorevler.Add(gorev);
    await _dbContext.SaveChangesAsync(cancellationToken);

    return RedirectToAction(nameof(Index));
}
```

Bu dosyada `Gorev` tanınmıyorsa en üste şu satırı ekle:

```csharp
using IlkGorevUygulamam.Web.Models;
```

İki `Create` metodunun adı aynı ama işleri farklıdır. GET olan formu gösterir. Kullanıcı Kaydet düğmesine bastığında POST olan çalışır. `ModelState.IsValid`, `Gorev` sınıfındaki boş bırakılamaz ve uzunluk kurallarına bakar. Bir sorun varsa aynı formu kullanıcının yazdığı değerlerle yeniden açar.

Her şey uygunsa `Add` yeni görevi veritabanına eklenmek üzere hazırlar. Asıl kayıt `SaveChangesAsync` çalıştığında PostgreSQL'e yazılır. Son satır liste ekranına yönlendirir. Sayfayı doğrudan döndürmek yerine yönlendirme yaptığımız için kullanıcı yenile düğmesine bastığında aynı kaydı yanlışlıkla bir kez daha göndermez.

### Görev ekleme view'ını oluşturma

Şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\Create.cshtml`

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Yeni Görev";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Yeni Görev</h1>
        <p class="text-muted">Görev PostgreSQL veritabanına kaydedilir.</p>

        <form asp-action="Create" method="post" class="card card-body shadow-sm">
            <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

            <div class="mb-3">
                <label asp-for="Baslik" class="form-label">Başlık</label>
                <input asp-for="Baslik" class="form-control" />
                <span asp-validation-for="Baslik" class="text-danger"></span>
            </div>

            <div class="mb-3">
                <label asp-for="Aciklama" class="form-label">Açıklama</label>
                <textarea asp-for="Aciklama" class="form-control" rows="4"></textarea>
                <span asp-validation-for="Aciklama" class="text-danger"></span>
            </div>

            <div class="form-check mb-3">
                <input asp-for="TamamlandiMi" class="form-check-input" />
                <label asp-for="TamamlandiMi" class="form-check-label">Tamamlandı</label>
            </div>

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

`asp-for` yazan yerler doğrudan `Gorev` içindeki alanlarla eşleşir. Başlık kutusuna yazılan değer POST action'ındaki `gorev.Baslik` alanına gelir. Form etiketi `method="post"` olduğu için Kaydet düğmesi POST action'ını çağırır.

`ValidateAntiForgeryToken` ve form tag helper, formun uygulamadaki sayfadan gönderildiğini doğrular. Gerekli gizli alan `<form asp-action="Create">` tarafından oluşturulur.

Index view'da başlık bölümünün altına ve boş liste kontrolünden önce ekleme düğmesini yerleştir:

```cshtml
<div class="mb-3">
    <a asp-action="Create" class="btn btn-primary">Yeni Görev</a>
</div>
```

Projeyi çalıştır. **Görevler → Yeni Görev** yolunu izle. Başlığı boş bırakıp Kaydet'e bas. “Görev başlığını yazmalısın” mesajı görünmeli ve açıklamaya yazdığın metin kaybolmamalı.

Şu bilgilerle geçerli bir kayıt ekle:

- Başlık: Duyurular sayfasını incele
- Açıklama: Kayıtların PostgreSQL'den geldiğini doğrula.
- Tamamlandı: işaretli

Kaydetme işleminden sonra görev listesi açılmalı ve yeni satır görünmelidir. Uygulamayı durdurup yeniden çalıştır. Görev listede kalıyorsa kayıt PostgreSQL'de saklanmıştır.

pgAdmin'de şu sorguyu da çalıştır:

```sql
SELECT "Id", "Baslik", "Aciklama", "TamamlandiMi"
FROM "Gorevler"
ORDER BY "Id";
```

Formda kaydedilen görev sorgu sonucunda da görünür. `Id` değeri PostgreSQL tarafından üretilmiştir.

İki görev daha ekle. Farklı uzunluklarda başlık ve açıklamalar kullan. Birini tamamlanmış, diğerini bekliyor olarak kaydet. Üç kaydın da listede göründüğünü kontrol et.

---

## Görev ayrıntı sayfasını oluşturma

Görev açıklamasını göstermek için seçilen kaydı açan ayrı bir ayrıntı sayfası hazırlanacaktır.

`GorevlerController.cs` dosyasına şu action'ı ekle:

```csharp
[HttpGet]
public async Task<IActionResult> Details(
    int id,
    CancellationToken cancellationToken)
{
    var gorev = await _dbContext.Gorevler
        .AsNoTracking()
        .SingleOrDefaultAsync(
            kayit => kayit.Id == id,
            cancellationToken);

    if (gorev is null)
    {
        return NotFound();
    }

    return View(gorev);
}
```

`SingleOrDefaultAsync` verilen numaraya uyan tek kaydı getirir. Kayıt yoksa `null` döner ve action `NotFound()` sonucunu gönderir.

Şu view dosyasını oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\Details.cshtml`

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Görev Ayrıntısı";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Görev Ayrıntısı</h1>

        <div class="card shadow-sm">
            <div class="card-body">
                <h2 class="h4">@Model.Baslik</h2>
                <p class="text-muted">
                    @(string.IsNullOrWhiteSpace(Model.Aciklama)
                        ? "Bu görev için açıklama yazılmamış."
                        : Model.Aciklama)
                </p>

                @if (Model.TamamlandiMi)
                {
                    <span class="badge text-bg-success">Tamamlandı</span>
                }
                else
                {
                    <span class="badge text-bg-warning">Bekliyor</span>
                }
            </div>
        </div>

        <a asp-action="Index" class="btn btn-outline-secondary mt-3">Listeye Dön</a>
    </div>
</div>
```

Index tablosuna ayrıntı bağlantısını ekle. Durum sütunundan sonra bir işlem başlığı ekle:

```cshtml
<th>İşlem</th>
```

Her satırdaki durum hücresinden sonra şu hücreyi ekle:

```cshtml
<td>
    <a asp-action="Details" asp-route-id="@gorev.Id" class="btn btn-sm btn-outline-primary">
        Ayrıntı
    </a>
</td>
```

Buradaki `asp-route-id`, tıkladığın görevin numarasını action'a gönderir. İlk görevin Ayrıntı düğmesine basınca `Details(int id)` metodundaki `id` o kaydın numarası olur.

Sayfayı kontrol etmek için açıklaması boş bir görev ekleyip ayrıntısını aç. View içindeki koşul boş açıklama için bilgi metni göstermelidir.

Kayıt bulunamazsa ne olacağını görmek için yalnız geliştirme sırasında, adres çubuğundaki son görev numarasını tabloda olmayan büyük bir sayıyla değiştir. Uygulama hata vermek yerine kayıt bulunamadı cevabı döndürür. Bu denemeden sonra normal liste bağlantısıyla geri dön.

---

## Görev düzenleme işlemi

Düzenleme iki adımda yapılır. İlk istek mevcut kaydı bulup dolu formu açar. İkinci istek kullanıcının değiştirdiği değerleri alıp aynı veritabanı kaydına yazar.

Controller'a önce GET action'ını ekle:

```csharp
[HttpGet]
public async Task<IActionResult> Edit(
    int id,
    CancellationToken cancellationToken)
{
    var gorev = await _dbContext.Gorevler.FindAsync(
        new object[] { id },
        cancellationToken);

    if (gorev is null)
    {
        return NotFound();
    }

    return View(gorev);
}
```

Burada `FindAsync` kullanılır. Bu yöntem kaydı anahtar alanı olan `Id` ile bulur. Ayrıntı action'ında kullanılan `SingleOrDefaultAsync` ise verilen koşula uyan tek kaydı döndürür. İki yöntem ilerleyen bölümlerde yeniden kullanılacaktır.

POST action'ını ekle:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    int id,
    Gorev gorev,
    CancellationToken cancellationToken)
{
    if (id != gorev.Id)
    {
        return BadRequest();
    }

    if (!ModelState.IsValid)
    {
        return View(gorev);
    }

    var kayit = await _dbContext.Gorevler.FindAsync(
        new object[] { id },
        cancellationToken);

    if (kayit is null)
    {
        return NotFound();
    }

    kayit.Baslik = gorev.Baslik;
    kayit.Aciklama = gorev.Aciklama;
    kayit.TamamlandiMi = gorev.TamamlandiMi;

    await _dbContext.SaveChangesAsync(cancellationToken);

    return RedirectToAction(nameof(Index));
}
```

Formdan gelen numara ile bağlantıdaki numara farklıysa işlem durdurulur. Veritabanındaki kayıt `FindAsync` ile bulunur ve yalnız izin verilen alanlar güncellenir. `SaveChangesAsync` değişikliği PostgreSQL'e yazar.

Edit view dosyasını oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\Edit.cshtml`

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Görevi Düzenle";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Görevi Düzenle</h1>
        <p class="text-muted">Mevcut görev kaydı güncellenir.</p>

        <form asp-action="Edit" asp-route-id="@Model.Id" method="post" class="card card-body shadow-sm">
            <input asp-for="Id" type="hidden" />
            <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

            <div class="mb-3">
                <label asp-for="Baslik" class="form-label">Başlık</label>
                <input asp-for="Baslik" class="form-control" />
                <span asp-validation-for="Baslik" class="text-danger"></span>
            </div>

            <div class="mb-3">
                <label asp-for="Aciklama" class="form-label">Açıklama</label>
                <textarea asp-for="Aciklama" class="form-control" rows="4"></textarea>
                <span asp-validation-for="Aciklama" class="text-danger"></span>
            </div>

            <div class="form-check mb-3">
                <input asp-for="TamamlandiMi" class="form-check-input" />
                <label asp-for="TamamlandiMi" class="form-check-label">Tamamlandı</label>
            </div>

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Değişiklikleri Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Bu form Create formuyla aynı alanları kullanır. Bir sonraki bölümde ortak alanlar tek bir dosyaya taşınacaktır.

Edit action'ı ve view hazır. Index'teki işlem hücresinde Ayrıntı bağlantısının yanına şunu ekle:

```cshtml
<a asp-action="Edit" asp-route-id="@gorev.Id" class="btn btn-sm btn-outline-secondary">
    Düzenle
</a>
```

Bir görevi aç, başlığına “güncellendi” yaz, durumunu değiştir ve kaydet. Listeye dönünce yeni değerleri gör. Uygulamayı yeniden başlatıp tekrar bak. Değişiklik hâlâ durmalıdır.

Başlığı tamamen silip kaydetmeyi de dene. Form hata mesajıyla geri gelmeli, `Id`, açıklama ve tamamlanma seçimi korunmalıdır. Geçersiz POST sırasında view'a aynı modeli geri göndermemizin nedeni budur.

---

## Görev silme işlemi

Silme bağlantısı önce kaydın gösterildiği bir onay sayfasını açacaktır. Kayıt, kullanıcı onay düğmesine bastıktan sonra veritabanından silinecektir.

Controller'a onay sayfasını hazırlayan GET action'ını ekle:

```csharp
[HttpGet]
public async Task<IActionResult> Delete(
    int id,
    CancellationToken cancellationToken)
{
    var gorev = await _dbContext.Gorevler
        .AsNoTracking()
        .SingleOrDefaultAsync(
            kayit => kayit.Id == id,
            cancellationToken);

    if (gorev is null)
    {
        return NotFound();
    }

    return View(gorev);
}
```

Silme işlemini yapan POST action'ını ekle:

```csharp
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(
    int id,
    CancellationToken cancellationToken)
{
    var gorev = await _dbContext.Gorevler.FindAsync(
        new object[] { id },
        cancellationToken);

    if (gorev is null)
    {
        return NotFound();
    }

    _dbContext.Gorevler.Remove(gorev);
    await _dbContext.SaveChangesAsync(cancellationToken);

    return RedirectToAction(nameof(Index));
}
```

Metodun C# tarafındaki adı `DeleteConfirmed`, formun kullandığı action adı ise `Delete` olur. Bu adlandırma GET ve POST işlemlerini ayırır. `Remove` kaydı silinmek üzere işaretler, `SaveChangesAsync` silme komutunu PostgreSQL'e gönderir.

Şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\Delete.cshtml`

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Görevi Sil";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <div class="alert alert-warning">
            Bu görevi silmek üzeresin. Bu işlemden sonra kayıt listede görünmez.
        </div>

        <div class="card shadow-sm mb-3">
            <div class="card-body">
                <h1 class="h4">@Model.Baslik</h1>
                <p class="mb-0">
                    @(string.IsNullOrWhiteSpace(Model.Aciklama)
                        ? "Açıklama yazılmamış."
                        : Model.Aciklama)
                </p>
            </div>
        </div>

        <form asp-action="Delete" asp-route-id="@Model.Id" method="post">
            <button type="submit" class="btn btn-danger">Evet, Sil</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
        </form>
    </div>
</div>
```

Silme action'ı ve onay view'ı hazır. Index'teki işlem hücresine bağlantıyı ekleyebilirsin:

```cshtml
<a asp-action="Delete" asp-route-id="@gorev.Id" class="btn btn-sm btn-outline-danger">
    Sil
</a>
```

Denemek için “Silme denemesi” başlıklı yeni bir görev oluştur. Sil düğmesine bas, önce **Vazgeç** ile geri dön ve kaydın durduğunu gör. Yeniden açıp **Evet, Sil** de. Listeye dönünce kaydın kaybolduğunu, pgAdmin sorgusunda da bulunmadığını doğrula.

```sql
SELECT "Id", "Baslik"
FROM "Gorevler"
ORDER BY "Id";
```

Silinen numaranın yeni bir görevde tekrar kullanılmaması normaldir. `Id` değerleri sıra numarası gibi aralıksız olmak zorunda değildir; asıl görevleri kayıtları birbirinden ayırmaktır.

---

## Ortak görev formunu oluşturma

Create ve Edit view'larında başlık, açıklama ve tamamlandı alanları tekrar eder. Bu alanlar ortak bir view parçasına taşınır. Böylece form alanlarında yapılacak değişiklik tek dosyada uygulanır.

Şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Gorevler\_GorevFormu.cshtml`

```cshtml
@model Gorev

<div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

<div class="mb-3">
    <label asp-for="Baslik" class="form-label">Başlık</label>
    <input asp-for="Baslik" class="form-control" />
    <span asp-validation-for="Baslik" class="text-danger"></span>
</div>

<div class="mb-3">
    <label asp-for="Aciklama" class="form-label">Açıklama</label>
    <textarea asp-for="Aciklama" class="form-control" rows="4"></textarea>
    <span asp-validation-for="Aciklama" class="text-danger"></span>
</div>

<div class="form-check mb-3">
    <input asp-for="TamamlandiMi" class="form-check-input" />
    <label asp-for="TamamlandiMi" class="form-check-label">Tamamlandı</label>
</div>
```

Başında alt çizgi bulunan bu dosya doğrudan açılan bir sayfa değildir. Başka view dosyalarında kullanılan bu tür dosyalara partial view denir.

`Create.cshtml` dosyasının tamamını şu hâle getir:

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Yeni Görev";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Yeni Görev</h1>
        <p class="text-muted">Görev PostgreSQL veritabanına kaydedilir.</p>

        <form asp-action="Create" method="post" class="card card-body shadow-sm">
            <partial name="_GorevFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Create GET action'ının boş model yerine yeni bir görev göndermesini sağla:

```csharp
[HttpGet]
public IActionResult Create()
{
    return View(new Gorev());
}
```

`Edit.cshtml` dosyasının tamamı da şöyle olsun:

```cshtml
@model Gorev

@{
    ViewData["Title"] = "Görevi Düzenle";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Görevi Düzenle</h1>
        <p class="text-muted">Mevcut görev kaydı güncellenir.</p>

        <form asp-action="Edit" asp-route-id="@Model.Id" method="post" class="card card-body shadow-sm">
            <input asp-for="Id" type="hidden" />
            <partial name="_GorevFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Değişiklikleri Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Yeni görev ekle ve mevcut bir görevi düzenle. İki işlem de eskisi gibi çalışmalı. Sonra `_GorevFormu.cshtml` içindeki Başlık etiketini geçici olarak “Görev Başlığı” yap. Değişiklik iki sayfada da görünmelidir. Bu kontrol, iki sayfanın aynı partial view dosyasını kullandığını gösterir.

Her tekrar eden satır grubu ayrı bir dosyaya taşınmaz. Yalnız aynı amaçla birlikte değişen alan grupları partial view dosyasına taşınmalıdır.

---

## Görevlerde arama ve filtreleme

Görev listesine başlık araması ve durum filtresi eklenecektir. Index action'ı gönderilen ölçütlere göre sorguyu daraltacak ve sonucu aynı Index view'ında gösterecektir.

Controller'daki mevcut `Index` action'ını şu kodla değiştir:

```csharp
public async Task<IActionResult> Index(
    string? arama,
    bool? tamamlandiMi,
    CancellationToken cancellationToken)
{
    var sorgu = _dbContext.Gorevler
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(arama))
    {
        var temizArama = arama.Trim();

        sorgu = sorgu.Where(gorev =>
            EF.Functions.ILike(gorev.Baslik, $"%{temizArama}%"));
    }

    if (tamamlandiMi.HasValue)
    {
        sorgu = sorgu.Where(gorev =>
            gorev.TamamlandiMi == tamamlandiMi.Value);
    }

    var gorevler = await sorgu
        .OrderBy(gorev => gorev.Id)
        .ToListAsync(cancellationToken);

    ViewBag.Arama = arama;
    ViewBag.TamamlandiMi = tamamlandiMi;

    return View(gorevler);
}
```

`sorgu` henüz çalıştırılmamış bir istektir. Arama yazılmışsa başlığında bu metin geçen kayıtlar seçilir. PostgreSQL'deki `ILIKE`, büyük ve küçük harf farkına bakmadan arar. Durum seçilmişse ikinci koşul da sorguya eklenir. Sorgu yalnız `ToListAsync` satırında veritabanına gönderilir.

Seçilen değerler `ViewBag` ile view'a geri gönderilir. Böylece arama sonrasında form alanları korunur.

Index view'da **Yeni Görev** düğmesinin üstüne şu formu ekle:

```cshtml
<form asp-action="Index" method="get" class="card card-body mb-3">
    <div class="row g-3 align-items-end">
        <div class="col-md-6">
            <label for="arama" class="form-label">Başlıkta ara</label>
            <input id="arama"
                   name="arama"
                   value="@ViewBag.Arama"
                   class="form-control"
                   placeholder="Örneğin: duyuru" />
        </div>

        <div class="col-md-3">
            <label for="tamamlandiMi" class="form-label">Durum</label>
            <select id="tamamlandiMi" name="tamamlandiMi" class="form-select">
                <option value="">Tümü</option>
                <option value="false" selected="@(ViewBag.TamamlandiMi is false ? "selected" : null)">Bekliyor</option>
                <option value="true" selected="@(ViewBag.TamamlandiMi is true ? "selected" : null)">Tamamlandı</option>
            </select>
        </div>

        <div class="col-md-3 d-flex gap-2">
            <button type="submit" class="btn btn-primary">Ara</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Temizle</a>
        </div>
    </div>
</form>
```

Aramayı birkaç kez dene:

- Bir başlığın tamamını yaz.
- Yalnız ortasındaki iki üç harfi yaz.
- Aynı kelimeyi farklı büyük-küçük harflerle yaz.
- Yalnız Bekliyor durumunu seç.
- Arama ile durumu birlikte kullan.
- Hiçbir kayda uymayan bir metin yaz.

Son denemede view içindeki `Model.Count == 0` bölümü “Kayıtlı görev bulunamadı” der. Filtre kullanıldığında görevler bulunmasına rağmen sonuç boş olabilir. Mesajı şöyle değiştir:

```cshtml
<div class="alert alert-info">
    Seçtiğin ölçütlere uygun görev bulunamadı.
</div>
```

Alıştırma: Sıralamayı en yeni görev en üstte olacak biçimde değiştir. `OrderBy` yerine ters sıralama yapan metodu kullan. Yeni bir görev ekleyerek ilk satırda göründüğünü kontrol et.

Doğru satır şöyledir:

```csharp
.OrderByDescending(gorev => gorev.Id)
```

### GorevlerController dosyasının son hâli

`GorevlerController.cs` dosyasını aşağıdaki tam sürümle karşılaştır. Eksik veya farklı satırları düzelttikten sonra projeyi yeniden derle.

```csharp
using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers;

public class GorevlerController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public GorevlerController(IlkGorevUygulamamDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index(
        string? arama,
        bool? tamamlandiMi,
        CancellationToken cancellationToken)
    {
        var sorgu = _dbContext.Gorevler
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var temizArama = arama.Trim();

            sorgu = sorgu.Where(gorev =>
                EF.Functions.ILike(gorev.Baslik, $"%{temizArama}%"));
        }

        if (tamamlandiMi.HasValue)
        {
            sorgu = sorgu.Where(gorev =>
                gorev.TamamlandiMi == tamamlandiMi.Value);
        }

        var gorevler = await sorgu
            .OrderByDescending(gorev => gorev.Id)
            .ToListAsync(cancellationToken);

        ViewBag.Arama = arama;
        ViewBag.TamamlandiMi = tamamlandiMi;

        return View(gorevler);
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var gorev = await _dbContext.Gorevler
            .AsNoTracking()
            .SingleOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (gorev is null)
        {
            return NotFound();
        }

        return View(gorev);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Gorev());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Gorev gorev,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(gorev);
        }

        _dbContext.Gorevler.Add(gorev);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var gorev = await _dbContext.Gorevler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (gorev is null)
        {
            return NotFound();
        }

        return View(gorev);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        Gorev gorev,
        CancellationToken cancellationToken)
    {
        if (id != gorev.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(gorev);
        }

        var kayit = await _dbContext.Gorevler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (kayit is null)
        {
            return NotFound();
        }

        kayit.Baslik = gorev.Baslik;
        kayit.Aciklama = gorev.Aciklama;
        kayit.TamamlandiMi = gorev.TamamlandiMi;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var gorev = await _dbContext.Gorevler
            .AsNoTracking()
            .SingleOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (gorev is null)
        {
            return NotFound();
        }

        return View(gorev);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        var gorev = await _dbContext.Gorevler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (gorev is null)
        {
            return NotFound();
        }

        _dbContext.Gorevler.Remove(gorev);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
```

Görev bölümünde listeleme, tek kayıt bulma, ekleme, doğrulama, güncelleme, silme ve filtreleme işlemleri aynı tablo üzerinde uygulanmıştır. Stajyer bölümünde aynı işlemler farklı alanlarla tekrarlanacaktır.

---

## Stajyer modelini ve tablosunu oluşturma

Stajyer bölümü de model, DbSet ve tablo ayarı, migration, controller ve view sırasıyla hazırlanacaktır.

Şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Models\Stajyer.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models;

public class Stajyer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Stajyerin adını ve soyadını yazmalısın.")]
    [StringLength(100, ErrorMessage = "Ad soyad 100 karakterden uzun olamaz.")]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Bölüm adı 100 karakterden uzun olamaz.")]
    public string? Bolum { get; set; }

    public bool AktifMi { get; set; } = true;
}
```

Stajyer modelinde `AdSoyad` zorunlu, `Bolum` isteğe bağlıdır. `AktifMi` alanının yeni kayıttaki başlangıç değeri doğrudur.

DbContext dosyasında `Gorevler` satırının altına şunu ekle:

```csharp
public DbSet<Stajyer> Stajyerler => Set<Stajyer>();
```

`OnModelCreating` içine, Görev ayarlarından sonra Stajyer ayarlarını ekle:

```csharp
modelBuilder.Entity<Stajyer>(entity =>
{
    entity.ToTable("Stajyerler");

    entity.HasKey(stajyer => stajyer.Id);

    entity.Property(stajyer => stajyer.AdSoyad)
        .HasMaxLength(100)
        .IsRequired();

    entity.Property(stajyer => stajyer.Bolum)
        .HasMaxLength(100);
});
```

Uygulamayı durdur, projeyi derle ve ikinci migration'ı oluştur:

```powershell
dotnet build .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

```powershell
dotnet ef migrations add StajyerTablosunuEkle --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --startup-project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --output-dir Data\Migrations
```

Yine uygulamayı açarak migration'ı uygulat:

```powershell
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

pgAdmin'de tabloları yenile. `Stajyerler` görünmeli. Şu sorgu boş sonuç döndürmeli:

```sql
SELECT "Id", "AdSoyad", "Bolum", "AktifMi"
FROM "Stajyerler"
ORDER BY "Id";
```

Aşağıdaki kontrol sorularını cevapla:

1. Yalnız `Stajyer.cs` yazsaydım tablo oluşur muydu? Hayır; DbContext ve migration eksik kalırdı.
2. Migration oluşturup uygulamayı hiç açmasaydım tablo hemen oluşur muydu? Hayır; dosya hazırlanır ama veritabanına uygulanmayı beklerdi.
3. Uygulamayı yeniden başlatınca tablo silinir mi? Hayır; migration geçmişi ve kayıtlar PostgreSQL'de kalır.

---

## StajyerlerController dosyasını oluşturma

Şu dosyayı oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Controllers\StajyerlerController.cs`

Controller'ın tamamını aşağıdaki kodla oluştur. Ardından metotları alttaki açıklamayla karşılaştır.

```csharp
using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers;

public class StajyerlerController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public StajyerlerController(IlkGorevUygulamamDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index(
        string? arama,
        bool? aktifMi,
        CancellationToken cancellationToken)
    {
        var sorgu = _dbContext.Stajyerler
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var temizArama = arama.Trim();

            sorgu = sorgu.Where(stajyer =>
                EF.Functions.ILike(stajyer.AdSoyad, $"%{temizArama}%") ||
                (stajyer.Bolum != null &&
                 EF.Functions.ILike(stajyer.Bolum, $"%{temizArama}%")));
        }

        if (aktifMi.HasValue)
        {
            sorgu = sorgu.Where(stajyer => stajyer.AktifMi == aktifMi.Value);
        }

        var stajyerler = await sorgu
            .OrderBy(stajyer => stajyer.AdSoyad)
            .ToListAsync(cancellationToken);

        ViewBag.Arama = arama;
        ViewBag.AktifMi = aktifMi;

        return View(stajyerler);
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var stajyer = await _dbContext.Stajyerler
            .AsNoTracking()
            .FirstOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (stajyer is null)
        {
            return NotFound();
        }

        return View(stajyer);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Stajyer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Stajyer stajyer,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(stajyer);
        }

        _dbContext.Stajyerler.Add(stajyer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var stajyer = await _dbContext.Stajyerler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (stajyer is null)
        {
            return NotFound();
        }

        return View(stajyer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        Stajyer stajyer,
        CancellationToken cancellationToken)
    {
        if (id != stajyer.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(stajyer);
        }

        var kayit = await _dbContext.Stajyerler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (kayit is null)
        {
            return NotFound();
        }

        kayit.AdSoyad = stajyer.AdSoyad;
        kayit.Bolum = stajyer.Bolum;
        kayit.AktifMi = stajyer.AktifMi;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var stajyer = await _dbContext.Stajyerler
            .AsNoTracking()
            .SingleOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (stajyer is null)
        {
            return NotFound();
        }

        return View(stajyer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        var stajyer = await _dbContext.Stajyerler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (stajyer is null)
        {
            return NotFound();
        }

        _dbContext.Stajyerler.Remove(stajyer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
```

`FirstOrDefaultAsync`, verilen koşula uyan ilk kaydı getirir; kayıt yoksa `null` döndürür. `Id` tekil olduğu için bu action'da doğru kayıt bulunur. Index sorgusu aynı arama değeriyle hem ad soyad hem bölüm alanını kontrol eder.

Menü bağlantısı eklenmeden önce Stajyer view dosyaları tamamlanacaktır.

### Stajyer formu için ortak view oluşturma

Stajyer ekleme ve düzenleme sayfaları aynı form parçasını kullanacaktır. `Views` altında `Stajyerler` klasörü oluştur ve şu dosyayı ekle:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\_StajyerFormu.cshtml`

```cshtml
@model Stajyer

<div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

<div class="mb-3">
    <label asp-for="AdSoyad" class="form-label">Ad Soyad</label>
    <input asp-for="AdSoyad" class="form-control" />
    <span asp-validation-for="AdSoyad" class="text-danger"></span>
</div>

<div class="mb-3">
    <label asp-for="Bolum" class="form-label">Bölüm</label>
    <input asp-for="Bolum" class="form-control" />
    <span asp-validation-for="Bolum" class="text-danger"></span>
</div>

<div class="form-check mb-3">
    <input asp-for="AktifMi" class="form-check-input" />
    <label asp-for="AktifMi" class="form-check-label">Aktif</label>
</div>
```

Create view dosyasını oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\Create.cshtml`

```cshtml
@model Stajyer

@{
    ViewData["Title"] = "Yeni Stajyer";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Yeni Stajyer</h1>

        <form asp-action="Create" method="post" class="card card-body shadow-sm">
            <partial name="_StajyerFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Edit view dosyası aynı form parçasını kullanır:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\Edit.cshtml`

```cshtml
@model Stajyer

@{
    ViewData["Title"] = "Stajyeri Düzenle";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Stajyeri Düzenle</h1>

        <form asp-action="Edit" asp-route-id="@Model.Id" method="post" class="card card-body shadow-sm">
            <input asp-for="Id" type="hidden" />
            <partial name="_StajyerFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Değişiklikleri Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Details view dosyasını ekle:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\Details.cshtml`

```cshtml
@model Stajyer

@{
    ViewData["Title"] = "Stajyer Ayrıntısı";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Stajyer Ayrıntısı</h1>

        <div class="card shadow-sm">
            <div class="card-body">
                <h2 class="h4">@Model.AdSoyad</h2>
                <p><strong>Bölüm:</strong> @(Model.Bolum ?? "Belirtilmedi")</p>
                <p class="mb-0">
                    <strong>Durum:</strong> @(Model.AktifMi ? "Aktif" : "Pasif")
                </p>
            </div>
        </div>

        <a asp-action="Index" class="btn btn-outline-secondary mt-3">Listeye Dön</a>
    </div>
</div>
```

Delete view dosyasını ekle:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\Delete.cshtml`

```cshtml
@model Stajyer

@{
    ViewData["Title"] = "Stajyeri Sil";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <div class="alert alert-warning">
            Bu stajyer kaydını silmek istediğine emin misin?
        </div>

        <div class="card card-body shadow-sm mb-3">
            <h1 class="h4">@Model.AdSoyad</h1>
            <p class="mb-0">Bölüm: @(Model.Bolum ?? "Belirtilmedi")</p>
        </div>

        <form asp-action="Delete" asp-route-id="@Model.Id" method="post">
            <button type="submit" class="btn btn-danger">Evet, Sil</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
        </form>
    </div>
</div>
```

Liste ve filtre ekranını oluştur:

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Stajyerler\Index.cshtml`

```cshtml
@model List<Stajyer>

@{
    ViewData["Title"] = "Stajyerler";
}

<div class="d-flex justify-content-between align-items-start gap-3 mb-3">
    <div>
        <h1>Stajyerler</h1>
        <p class="text-muted mb-0">Stajyer kayıtlarını ara ve düzenle.</p>
    </div>
    <a asp-action="Create" class="btn btn-primary">Yeni Stajyer</a>
</div>

<form asp-action="Index" method="get" class="card card-body mb-3">
    <div class="row g-3 align-items-end">
        <div class="col-md-6">
            <label for="arama" class="form-label">Ad, soyad veya bölüm</label>
            <input id="arama"
                   name="arama"
                   value="@ViewBag.Arama"
                   class="form-control" />
        </div>

        <div class="col-md-3">
            <label for="aktifMi" class="form-label">Durum</label>
            <select id="aktifMi" name="aktifMi" class="form-select">
                <option value="">Tümü</option>
                <option value="true" selected="@(ViewBag.AktifMi is true ? "selected" : null)">Aktif</option>
                <option value="false" selected="@(ViewBag.AktifMi is false ? "selected" : null)">Pasif</option>
            </select>
        </div>

        <div class="col-md-3 d-flex gap-2">
            <button type="submit" class="btn btn-primary">Ara</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Temizle</a>
        </div>
    </div>
</form>

@if (Model.Count == 0)
{
    <div class="alert alert-info">Seçtiğin ölçütlere uygun stajyer bulunamadı.</div>
}
else
{
    <div class="table-responsive">
        <table class="table table-striped align-middle">
            <thead>
                <tr>
                    <th>Ad Soyad</th>
                    <th>Bölüm</th>
                    <th>Durum</th>
                    <th>İşlem</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var stajyer in Model)
                {
                    <tr>
                        <td>@stajyer.AdSoyad</td>
                        <td>@(stajyer.Bolum ?? "Belirtilmedi")</td>
                        <td>@(stajyer.AktifMi ? "Aktif" : "Pasif")</td>
                        <td class="d-flex flex-wrap gap-1">
                            <a asp-action="Details" asp-route-id="@stajyer.Id" class="btn btn-sm btn-outline-primary">Ayrıntı</a>
                            <a asp-action="Edit" asp-route-id="@stajyer.Id" class="btn btn-sm btn-outline-secondary">Düzenle</a>
                            <a asp-action="Delete" asp-route-id="@stajyer.Id" class="btn btn-sm btn-outline-danger">Sil</a>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
}
```

Action ve view dosyaları tamamlandıktan sonra `_Layout.cshtml` içindeki Görevler bağlantısından sonra Stajyerler bağlantısını ekle:

```cshtml
<li class="nav-item">
    <a class="nav-link" asp-controller="Stajyerler" asp-action="Index">Stajyerler</a>
</li>
```

### Stajyer ekranını kontrol etme

Stajyerler ekranında şu denemeleri sırayla yap:

1. Ad soyadı boş bırakarak kaydet. Doğrulama mesajını gör.
2. “Örnek Stajyer Bir” ve “Yazılım” bilgileriyle aktif kayıt ekle.
3. “Örnek Stajyer İki” ve “Harita” bilgileriyle ikinci kayıt ekle.
4. İkinci kaydı düzenleyip bölümünü “Planlama” yap.
5. İlk kaydın ayrıntısını aç.
6. `örnek`, `YAZILIM` ve `plan` kelimeleriyle ayrı ayrı arama yap.
7. İkinci kaydı pasif yap, sonra yalnız Pasif filtresini seç.
8. “Silme Stajyeri” adlı üçüncü bir kayıt ekleyip onay sayfasından sil.
9. Uygulamayı kapatıp yeniden aç; kalan iki kaydın durduğunu doğrula.

Bu işlemlerde Görev bölümündeki yöntemler farklı alan adlarıyla tekrar kullanılmıştır. Controller DbContext alır, Index `AsNoTracking` ile okur, Create `Add` ve `SaveChangesAsync` kullanır, Edit kaydı `FindAsync` ile bulur, Delete ise onaydan sonra çalışır.

pgAdmin'de son durumu kontrol et:

```sql
SELECT "Id", "AdSoyad", "Bolum", "AktifMi"
FROM "Stajyerler"
ORDER BY "Id";
```

Tarayıcıdaki listeyle sorgu sonucunun aynı kayıtları gösterdiğini görmelisin.

---

## Görev ile stajyer arasında ilişki kurma

Bir görev isteğe bağlı olarak bir stajyere atanacaktır. Atanmamış görevler de kaydedilebilir. Stajyer silindiğinde görev korunacak ve yalnız atama alanı boşaltılacaktır.

`Models\Gorev.cs` dosyasında `TamamlandiMi` alanından sonra şu iki property'yi ekle:

```csharp
public int? StajyerId { get; set; }

public Stajyer? Stajyer { get; set; }
```

`StajyerId` veritabanında görev satırının hangi stajyere ait olduğunu tutar. `?` işareti atamanın boş olabileceğini söyler. `Stajyer` ise view'da yalnız numarayı değil kişinin adını gösterebilmemizi sağlar.

DbContext'teki `modelBuilder.Entity<Gorev>` bloğunda, açıklama ayarından sonra ilişkiyi ekle:

```csharp
entity.HasOne(gorev => gorev.Stajyer)
    .WithMany()
    .HasForeignKey(gorev => gorev.StajyerId)
    .OnDelete(DeleteBehavior.SetNull);
```

`SetNull` seçimi önemli: bir stajyer silindiğinde ona bağlı görevler silinmez, görevlerin `StajyerId` değeri boş yapılır.

Uygulamayı durdur, derle ve ilişki migration'ını oluştur:

```powershell
dotnet build .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

```powershell
dotnet ef migrations add GoreveStajyerEkle --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --startup-project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --output-dir Data\Migrations
```

Projeyi yeniden çalıştır:

```powershell
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Uygulama açılırken migration uygulanır. Daha önce eklediğin görevler silinmez; yalnız yeni `StajyerId` alanları boş başlar. pgAdmin'de kontrol et:

```sql
SELECT "Id", "Baslik", "StajyerId"
FROM "Gorevler"
ORDER BY "Id";
```

### Görev formunda stajyer listesini hazırlama

`GorevlerController.cs` dosyasının using satırlarına şunu ekle:

```csharp
using Microsoft.AspNetCore.Mvc.Rendering;
```

Controller sınıfının en altına, son action'dan sonra şu yardımcı metodu ekle:

```csharp
private async Task StajyerSecenekleriniHazirlaAsync(
    int? seciliStajyerId,
    CancellationToken cancellationToken)
{
    var stajyerler = await _dbContext.Stajyerler
        .AsNoTracking()
        .Where(stajyer =>
            stajyer.AktifMi || stajyer.Id == seciliStajyerId)
        .OrderBy(stajyer => stajyer.AdSoyad)
        .ToListAsync(cancellationToken);

    ViewBag.Stajyerler = new SelectList(
        stajyerler,
        nameof(Stajyer.Id),
        nameof(Stajyer.AdSoyad),
        seciliStajyerId);
}
```

Yeni Görev sayfasındaki açılır listede yalnız aktif stajyerler görünür. Mevcut görev pasif bir stajyere atanmışsa düzenleme sırasında bu seçim korunur. Sorgu aktif kayıtları ve mevcut seçili kaydı birlikte getirir.

Form açıkken seçilen stajyer silinebilir veya pasif yapılabilir. Kaydetme sırasında bu durumu kontrol etmek için controller'ın sonuna ikinci bir yardımcı metot ekle:

```csharp
private async Task StajyerSeciminiDogrulaAsync(
    int? stajyerId,
    int? mevcutStajyerId,
    CancellationToken cancellationToken)
{
    if (!stajyerId.HasValue)
    {
        return;
    }

    var secilebilirMi = await _dbContext.Stajyerler
        .AnyAsync(
            stajyer =>
                stajyer.Id == stajyerId.Value &&
                (stajyer.AktifMi || stajyer.Id == mevcutStajyerId),
            cancellationToken);

    if (!secilebilirMi)
    {
        ModelState.AddModelError(
            nameof(Gorev.StajyerId),
            "Seçtiğin stajyer artık kullanılamıyor. Listeden yeniden seç.");
    }
}
```

Yeni görevde `mevcutStajyerId` boş olur. Düzenlemede görevin önceki stajyer numarası gönderilir. Böylece mevcut pasif seçim korunur; yeni ve geçersiz bir seçim kaydedilmez.

Create GET action'ını async hâle getir ve seçenekleri hazırla:

```csharp
[HttpGet]
public async Task<IActionResult> Create(CancellationToken cancellationToken)
{
    await StajyerSecenekleriniHazirlaAsync(null, cancellationToken);

    return View(new Gorev());
}
```

Create POST action'ında `if (!ModelState.IsValid)` satırından hemen önce seçim kontrolünü çalıştır. O bölüm şu hâle gelsin:

```csharp
await StajyerSeciminiDogrulaAsync(
    gorev.StajyerId,
    null,
    cancellationToken);

if (!ModelState.IsValid)
{
    await StajyerSecenekleriniHazirlaAsync(
        gorev.StajyerId,
        cancellationToken);

    return View(gorev);
}
```

Geçersiz form yeniden gösterilirken stajyer seçenekleri de hazırlanmalıdır. Aksi durumda doğrulama mesajı görünürken seçim kutusu boş kalır.

Edit GET action'ında `return View(gorev);` satırından hemen önce şunu ekle:

```csharp
await StajyerSecenekleriniHazirlaAsync(
    gorev.StajyerId,
    cancellationToken);
```

Edit POST action'ı önce veritabanındaki kaydı bulur. Önceki stajyer ataması bu kayıt üzerinden kontrol edilir. Action'ın tamamını aşağıdaki sürümle karşılaştır:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    int id,
    Gorev gorev,
    CancellationToken cancellationToken)
{
    if (id != gorev.Id)
    {
        return BadRequest();
    }

    var kayit = await _dbContext.Gorevler.FindAsync(
        new object[] { id },
        cancellationToken);

    if (kayit is null)
    {
        return NotFound();
    }

    await StajyerSeciminiDogrulaAsync(
        gorev.StajyerId,
        kayit.StajyerId,
        cancellationToken);

    if (!ModelState.IsValid)
    {
        await StajyerSecenekleriniHazirlaAsync(
            gorev.StajyerId,
            cancellationToken);

        return View(gorev);
    }

    kayit.Baslik = gorev.Baslik;
    kayit.Aciklama = gorev.Aciklama;
    kayit.TamamlandiMi = gorev.TamamlandiMi;
    kayit.StajyerId = gorev.StajyerId;

    await _dbContext.SaveChangesAsync(cancellationToken);

    return RedirectToAction(nameof(Index));
}
```

Bu sürümde `kayit` yalnız bir kez bulunur. Formdaki değerler doğrudan yeni bir kayıt gibi eklenmez; veritabanından bulunan kaydın izin verdiğimiz alanları tek tek güncellenir.

`_GorevFormu.cshtml` dosyasında açıklama alanından sonra ve tamamlandı kutusundan önce seçim alanını ekle:

```cshtml
<div class="mb-3">
    <label asp-for="StajyerId" class="form-label">Atanan Stajyer</label>
    <select asp-for="StajyerId" asp-items="ViewBag.Stajyerler" class="form-select">
        <option value="">Atama yapılmadı</option>
    </select>
    <span asp-validation-for="StajyerId" class="text-danger"></span>
</div>
```

Yeni Görev sayfasında bir stajyer seçip kaydet. Düzenleme sayfasında başka bir stajyer seç, ardından atamayı boşaltıp yeniden kaydet. Alanı seçili, değiştirilmiş ve boş bırakılmış durumlarda kontrol et.

Stajyer seçiliyken formu açık bırak. Stajyeri başka bir sekmede pasif yapıp formu kaydet. Veritabanı hata sayfası yerine formun altında “Seçtiğin stajyer artık kullanılamıyor” mesajı görünmelidir.

### Görev ekranlarında stajyer adını gösterme

`StajyerId` yalnız kayıt numarasını taşır. Ad soyadı göstermek için ilişkili stajyer `Include` ile görev sorgusuna eklenir. Index action'ındaki sorgu başlangıcını şöyle değiştir:

```csharp
var sorgu = _dbContext.Gorevler
    .AsNoTracking()
    .Include(gorev => gorev.Stajyer)
    .AsQueryable();
```

Details ve Delete GET action'larında kayıt sorgusuna, `AsNoTracking()` satırından sonra şunu ekle:

```csharp
.Include(gorev => gorev.Stajyer)
```

Index view tablosunda Durum başlığından sonra yeni başlık ekle:

```cshtml
<th>Atanan Stajyer</th>
```

Her satırda durum hücresinden sonra şunu ekle:

```cshtml
<td>@(gorev.Stajyer?.AdSoyad ?? "Atanmadı")</td>
```

Details view'da açıklamanın altına şu paragrafı ekle:

```cshtml
<p>
    <strong>Atanan stajyer:</strong>
    @(Model.Stajyer?.AdSoyad ?? "Atanmadı")
</p>
```

Delete view'daki kartta da kullanıcıya ilişkiyi göster:

```cshtml
<p class="mb-0">
    Atanan stajyer: @(Model.Stajyer?.AdSoyad ?? "Atanmadı")
</p>
```

Bir görevi stajyere ata ve listede adını gör. Ayrıntı ile silme onay sayfalarında da aynı adın geldiğini doğrula.

### Görev listesine stajyer filtresi ekleme

Index action parametrelerine `int? stajyerId` ekle:

```csharp
public async Task<IActionResult> Index(
    string? arama,
    bool? tamamlandiMi,
    int? stajyerId,
    CancellationToken cancellationToken)
```

Durum filtresinden sonra şu koşulu ekle:

```csharp
if (stajyerId.HasValue)
{
    sorgu = sorgu.Where(gorev => gorev.StajyerId == stajyerId.Value);
}
```

Listeyi veritabanından aldıktan sonra filtre seçeneklerini hazırla:

```csharp
var stajyerler = await _dbContext.Stajyerler
    .AsNoTracking()
    .OrderBy(stajyer => stajyer.AdSoyad)
    .ToListAsync(cancellationToken);

ViewBag.StajyerFiltresi = new SelectList(
    stajyerler,
    nameof(Stajyer.Id),
    nameof(Stajyer.AdSoyad),
    stajyerId);
```

Index view'daki filtre formunda Durum alanından sonra yeni bir sütun ekle. Alanların Bootstrap genişliklerini ekranına göre ayarlayabilirsin.

```cshtml
<div class="col-md-3">
    <label for="stajyerId" class="form-label">Stajyer</label>
    <select id="stajyerId"
            name="stajyerId"
            asp-items="ViewBag.StajyerFiltresi"
            class="form-select">
        <option value="">Tümü</option>
    </select>
</div>
```

Başlık, durum ve stajyer filtrelerini önce ayrı ayrı, sonra birlikte kontrol et. Index view'ı seçilen ölçütlere göre oluşan sorgunun sonucunu gösterir.

### Stajyer silindiğinde görevin korunmasını kontrol etme

`SetNull` ayarını aşağıdaki adımlarla kontrol et:

1. “İlişki Denemesi” adlı yeni bir stajyer ekle.
2. “İlişkili Görev Denemesi” adlı görevi bu stajyere ata.
3. Görev listesinde atanan adı gör.
4. Stajyerler ekranından “İlişki Denemesi” kaydını sil.
5. Görevler ekranına dön.

Görev hâlâ durmalı, Atanan Stajyer alanında “Atanmadı” yazmalıdır. PostgreSQL'de de kontrol et:

```sql
SELECT "Id", "Baslik", "StajyerId"
FROM "Gorevler"
WHERE "Baslik" = 'İlişkili Görev Denemesi';
```

`StajyerId` boş görünür. Bu sonucu `DeleteBehavior.SetNull` ayarı sağladı.

---

## Görev verisini farklı biçimlerde gösterme

`Gorevler` tablosundaki veri yeni tablo oluşturmadan dört farklı action ile gösterilecektir: bekleyen görevler, tamamlanan görevler, son eklenen görev ve toplam görev sayısı. İlk üç action mevcut view dosyalarını kullanacak, sayım action'ı düz metin döndürecektir.

### Yalnız bekleyen görevleri listeleme

`GorevlerController.cs` dosyasına şu action'ı ekle:

```csharp
[HttpGet]
public async Task<IActionResult> Bekleyenler(CancellationToken cancellationToken)
{
    var gorevler = await _dbContext.Gorevler
        .AsNoTracking()
        .Include(gorev => gorev.Stajyer)
        .Where(gorev => !gorev.TamamlandiMi)
        .OrderByDescending(gorev => gorev.Id)
        .ToListAsync(cancellationToken);

    var stajyerler = await _dbContext.Stajyerler
        .AsNoTracking()
        .OrderBy(stajyer => stajyer.AdSoyad)
        .ToListAsync(cancellationToken);

    ViewBag.TamamlandiMi = false;
    ViewBag.StajyerFiltresi = new SelectList(
        stajyerler,
        nameof(Stajyer.Id),
        nameof(Stajyer.AdSoyad));

    return View("Index", gorevler);
}
```

Bu action için `Bekleyenler.cshtml` adlı yeni bir view oluşturulmaz. `return View("Index", gorevler)` mevcut Index view'ını yalnız bekleyen kayıtlarla açar. Stajyer filtresinin dolu kalması için seçenekler action içinde yeniden hazırlanır.

Action hazır olduğuna göre Görevler sayfasında **Yeni Görev** düğmesinin yanına bağlantıyı ekle:

```cshtml
<a asp-action="Bekleyenler" class="btn btn-outline-warning">Yalnız Bekleyenler</a>
```

Önce en az bir tamamlanmış ve bir bekleyen görev olduğundan emin ol. Düğmeye basınca aynı tablo görünmeli fakat tamamlanmış görevler gelmemeli. Sonra filtre formundaki **Temizle** bağlantısına bas; normal Index action'ına dönüp bütün kayıtları görmelisin.

Alıştırma: `Tamamlananlar` adlı bir action yaz. Yeni view oluşturma; yine Index view'ını kullan. Koşulda tamamlanmış kayıtları seç ve action çalıştıktan sonra düğmesini ekle.

Karşılaştırmak için örnek kod:

```csharp
[HttpGet]
public async Task<IActionResult> Tamamlananlar(CancellationToken cancellationToken)
{
    var gorevler = await _dbContext.Gorevler
        .AsNoTracking()
        .Include(gorev => gorev.Stajyer)
        .Where(gorev => gorev.TamamlandiMi)
        .OrderByDescending(gorev => gorev.Id)
        .ToListAsync(cancellationToken);

    var stajyerler = await _dbContext.Stajyerler
        .AsNoTracking()
        .OrderBy(stajyer => stajyer.AdSoyad)
        .ToListAsync(cancellationToken);

    ViewBag.TamamlandiMi = true;
    ViewBag.StajyerFiltresi = new SelectList(
        stajyerler,
        nameof(Stajyer.Id),
        nameof(Stajyer.AdSoyad));

    return View("Index", gorevler);
}
```

Action eklendikten sonra kullanılacak düğme:

```cshtml
<a asp-action="Tamamlananlar" class="btn btn-outline-success">Yalnız Tamamlananlar</a>
```

### Son eklenen görevi açma

`FirstOrDefaultAsync` metodunu kullanarak son eklenen kaydı açan action'ı controller'a ekle:

```csharp
[HttpGet]
public async Task<IActionResult> SonEklenen(CancellationToken cancellationToken)
{
    var gorev = await _dbContext.Gorevler
        .AsNoTracking()
        .Include(kayit => kayit.Stajyer)
        .OrderByDescending(kayit => kayit.Id)
        .FirstOrDefaultAsync(cancellationToken);

    if (gorev is null)
    {
        return RedirectToAction(nameof(Index));
    }

    return View("Details", gorev);
}
```

Kayıtlar numaraya göre büyükten küçüğe sıralanır ve ilk kayıt alınır. Görev yoksa liste sayfasına yönlendirme yapılır. Kayıt bulunduğunda mevcut Details view'ı açılır.

Action hazır olduğunda görev sayfasına bağlantı ekle:

```cshtml
<a asp-action="SonEklenen" class="btn btn-outline-primary">Son Eklenen Görev</a>
```

Yeni bir görev ekleyip düğmeye bas. Son eklenen görev açılmalıdır. Bir görev daha ekleyip sonucu tekrar kontrol et.

### View kullanmadan görev sayısını gösterme

Bir action `.cshtml` dosyası kullanmadan da metin döndürebilir. Controller'a şu action'ı ekle:

```csharp
[HttpGet]
public async Task<IActionResult> Sayim(CancellationToken cancellationToken)
{
    var gorevSayisi = await _dbContext.Gorevler
        .CountAsync(cancellationToken);

    return Content($"Veritabanında {gorevSayisi} görev var.");
}
```

`CountAsync` bütün satırları uygulamaya taşımadan PostgreSQL'den sayıyı ister. `Content` ise bir view açmadan düz metin döndürür. Action hazır olduktan sonra görev ekranına şu bağlantıyı ekleyebilirsin:

```cshtml
<a asp-action="Sayim" class="btn btn-outline-dark">Görev Sayısını Göster</a>
```

Düğmeye basıp sayıyı kontrol et. Listeye dön, yeni görev ekle ve sayım sayfasını tekrar aç. Sonuç bir artmalıdır.

### Breakpoint ile üç kontrol

Kodun çalışmasını incelemek için şu üç denemeyi yap:

1. Görev Index action'ında `ToListAsync` satırına breakpoint koy. Görevler sayfasını aç. Çalışma durduğunda `arama`, `tamamlandiMi` ve `stajyerId` değerlerine bak. Devam ettir ve sonuç listesini gör.
2. Create POST action'ında `ModelState.IsValid` satırına breakpoint koy. Başlığı boş gönder, sonra dolu gönder. Aynı satırda iki farklı sonucu karşılaştır.
3. Edit POST action'ında `SaveChangesAsync` satırına breakpoint koy. `kayit.Baslik` değerinin formdaki yeni başlığı taşıdığını gör; devam ettirdiğinde PostgreSQL güncellenir.

Breakpoint uygulamayı belirlenen satırda durdurur ve o andaki değerleri incelemeyi sağlar. Bir form kaydolmadığında ilgili action'da breakpoint kullanarak gelen değerler ve `ModelState` durumu kontrol edilebilir.

Bu bölümde aynı veri filtrelenmiş liste, tamamlanmış liste, tek kayıt ayrıntısı ve düz metin sayısı olarak gösterildi. `View`, adı belirtilen başka bir view, `RedirectToAction` ve `Content` dönüşleri farklı action'larda kullanıldı.

---

## Notlar bölümünü oluşturma

Notlar bölümünde model, tablo, controller ve view dosyaları yeniden hazırlanacaktır. İlk adımları tamamladıktan sonra örnek çözümlerle karşılaştır.

Not kaydında şu alanlar olsun:

- `Id`: veritabanının ürettiği numara
- `Baslik`: zorunlu, en fazla 120 karakter
- `Icerik`: isteğe bağlı, en fazla 1000 karakter
- `OnemliMi`: doğru veya yanlış

Notlar ekranında şunlar çalışmalı:

- Veritabanından listeleme
- Başlık ve içerikte arama
- Yalnız önemli veya yalnız normal notları süzme
- Ayrıntı açma
- Yeni not ekleme
- Not düzenleme
- Onaydan sonra silme
- Uygulama yeniden başladığında kayıtları koruma

Önce aşağıdaki ipuçlarını kullanarak dosyaları hazırlamayı dene:

1. `Gorev.cs` dosyasını yanına alıp alan adlarını değiştir.
2. DbContext'te hem `DbSet<Not>` satırı hem `modelBuilder.Entity<Not>` ayarı gerekir.
3. Migration adı tam olarak `NotTablosunuEkle` olmalı.
4. Controller yapısı `StajyerlerController` ile neredeyse aynıdır.
5. Aramada başlık ile içeriği `||` kullanarak birleştirebilirsin.
6. Create ve Edit aynı `_NotFormu.cshtml` parçasını kullanabilir.
7. Menü bağlantısını bütün action ve view'lar hazır olduktan sonra ekle.

Dosyaları hazırladıktan sonra aşağıdaki örnek çözümlerle karşılaştır. Derleme hatası alınırsa önce ilk hata satırını düzelt; sonraki hatalar çoğu zaman ilk hatanın devamıdır.

### Örnek çözüm: entity, DbContext ve migration

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Models\Not.cs` dosyasının tam hâli:

```csharp
using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models;

public class Not
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Not başlığını yazmalısın.")]
    [StringLength(120, ErrorMessage = "Not başlığı 120 karakterden uzun olamaz.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Not içeriği 1000 karakterden uzun olamaz.")]
    public string? Icerik { get; set; }

    public bool OnemliMi { get; set; }
}
```

DbContext'teki DbSet satırı:

```csharp
public DbSet<Not> Notlar => Set<Not>();
```

`OnModelCreating` içine eklenecek ayar:

```csharp
modelBuilder.Entity<Not>(entity =>
{
    entity.ToTable("Notlar");

    entity.HasKey(notKaydi => notKaydi.Id);

    entity.Property(notKaydi => notKaydi.Baslik)
        .HasMaxLength(120)
        .IsRequired();

    entity.Property(notKaydi => notKaydi.Icerik)
        .HasMaxLength(1000);
});
```

Uygulamayı durdurup şu komutları çözüm kökünde sırayla çalıştır:

```powershell
dotnet build .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

```powershell
dotnet ef migrations add NotTablosunuEkle --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --startup-project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --output-dir Data\Migrations
```

```powershell
dotnet run --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Uygulama açılırken migration uygulanır. pgAdmin'de `Notlar` tablosunu görmelisin:

```sql
SELECT "Id", "Baslik", "Icerik", "OnemliMi"
FROM "Notlar"
ORDER BY "Id";
```

### Örnek çözüm: NotlarController

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Controllers\NotlarController.cs` dosyasının tam hâli:

```csharp
using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers;

public class NotlarController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public NotlarController(IlkGorevUygulamamDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index(
        string? arama,
        bool? onemliMi,
        CancellationToken cancellationToken)
    {
        var sorgu = _dbContext.Notlar
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var temizArama = arama.Trim();

            sorgu = sorgu.Where(notKaydi =>
                EF.Functions.ILike(notKaydi.Baslik, $"%{temizArama}%") ||
                (notKaydi.Icerik != null &&
                 EF.Functions.ILike(notKaydi.Icerik, $"%{temizArama}%")));
        }

        if (onemliMi.HasValue)
        {
            sorgu = sorgu.Where(notKaydi => notKaydi.OnemliMi == onemliMi.Value);
        }

        var notlar = await sorgu
            .OrderByDescending(notKaydi => notKaydi.Id)
            .ToListAsync(cancellationToken);

        ViewBag.Arama = arama;
        ViewBag.OnemliMi = onemliMi;

        return View(notlar);
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var notKaydi = await _dbContext.Notlar
            .AsNoTracking()
            .SingleOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (notKaydi is null)
        {
            return NotFound();
        }

        return View(notKaydi);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Not());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Not formModeli,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(formModeli);
        }

        _dbContext.Notlar.Add(formModeli);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var notKaydi = await _dbContext.Notlar.FindAsync(
            new object[] { id },
            cancellationToken);

        if (notKaydi is null)
        {
            return NotFound();
        }

        return View(notKaydi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        Not formModeli,
        CancellationToken cancellationToken)
    {
        if (id != formModeli.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(formModeli);
        }

        var kayit = await _dbContext.Notlar.FindAsync(
            new object[] { id },
            cancellationToken);

        if (kayit is null)
        {
            return NotFound();
        }

        kayit.Baslik = formModeli.Baslik;
        kayit.Icerik = formModeli.Icerik;
        kayit.OnemliMi = formModeli.OnemliMi;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var notKaydi = await _dbContext.Notlar
            .AsNoTracking()
            .SingleOrDefaultAsync(
                kayit => kayit.Id == id,
                cancellationToken);

        if (notKaydi is null)
        {
            return NotFound();
        }

        return View(notKaydi);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken)
    {
        var notKaydi = await _dbContext.Notlar.FindAsync(
            new object[] { id },
            cancellationToken);

        if (notKaydi is null)
        {
            return NotFound();
        }

        _dbContext.Notlar.Remove(notKaydi);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
```

Bu controller, önceki bölümlerde kullanılan yöntemleri Not alanlarıyla tekrar eder. Index'te `AsNoTracking`, ayrıntıda `SingleOrDefaultAsync`, düzenleme ve silmede `FindAsync`, kayıt işlemlerinde `SaveChangesAsync` kullanılır.

### Örnek çözüm: form ve liste

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\_NotFormu.cshtml`:

```cshtml
@model Not

<div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

<div class="mb-3">
    <label asp-for="Baslik" class="form-label">Başlık</label>
    <input asp-for="Baslik" class="form-control" />
    <span asp-validation-for="Baslik" class="text-danger"></span>
</div>

<div class="mb-3">
    <label asp-for="Icerik" class="form-label">İçerik</label>
    <textarea asp-for="Icerik" class="form-control" rows="5"></textarea>
    <span asp-validation-for="Icerik" class="text-danger"></span>
</div>

<div class="form-check mb-3">
    <input asp-for="OnemliMi" class="form-check-input" />
    <label asp-for="OnemliMi" class="form-check-label">Önemli</label>
</div>
```

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\Index.cshtml`:

```cshtml
@model List<Not>

@{
    ViewData["Title"] = "Notlar";
}

<div class="d-flex justify-content-between align-items-start gap-3 mb-3">
    <div>
        <h1>Notlar</h1>
        <p class="text-muted mb-0">Kısa çalışma notlarını veritabanında sakla.</p>
    </div>
    <a asp-action="Create" class="btn btn-primary">Yeni Not</a>
</div>

<form asp-action="Index" method="get" class="card card-body mb-3">
    <div class="row g-3 align-items-end">
        <div class="col-md-6">
            <label for="arama" class="form-label">Notlarda ara</label>
            <input id="arama" name="arama" value="@ViewBag.Arama" class="form-control" />
        </div>

        <div class="col-md-3">
            <label for="onemliMi" class="form-label">Tür</label>
            <select id="onemliMi" name="onemliMi" class="form-select">
                <option value="">Tümü</option>
                <option value="true" selected="@(ViewBag.OnemliMi is true ? "selected" : null)">Önemli</option>
                <option value="false" selected="@(ViewBag.OnemliMi is false ? "selected" : null)">Normal</option>
            </select>
        </div>

        <div class="col-md-3 d-flex gap-2">
            <button type="submit" class="btn btn-primary">Ara</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Temizle</a>
        </div>
    </div>
</form>

@if (Model.Count == 0)
{
    <div class="alert alert-info">Seçtiğin ölçütlere uygun not bulunamadı.</div>
}
else
{
    <div class="table-responsive">
        <table class="table table-striped align-middle">
            <thead>
                <tr>
                    <th>Başlık</th>
                    <th>Tür</th>
                    <th>İşlem</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var notKaydi in Model)
                {
                    <tr>
                        <td>@notKaydi.Baslik</td>
                        <td>@(notKaydi.OnemliMi ? "Önemli" : "Normal")</td>
                        <td class="d-flex flex-wrap gap-1">
                            <a asp-action="Details" asp-route-id="@notKaydi.Id" class="btn btn-sm btn-outline-primary">Ayrıntı</a>
                            <a asp-action="Edit" asp-route-id="@notKaydi.Id" class="btn btn-sm btn-outline-secondary">Düzenle</a>
                            <a asp-action="Delete" asp-route-id="@notKaydi.Id" class="btn btn-sm btn-outline-danger">Sil</a>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
}
```

### Örnek çözüm: Create, Edit, Details ve Delete

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\Create.cshtml`:

```cshtml
@model Not

@{
    ViewData["Title"] = "Yeni Not";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Yeni Not</h1>

        <form asp-action="Create" method="post" class="card card-body shadow-sm">
            <partial name="_NotFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\Edit.cshtml`:

```cshtml
@model Not

@{
    ViewData["Title"] = "Notu Düzenle";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Notu Düzenle</h1>

        <form asp-action="Edit" asp-route-id="@Model.Id" method="post" class="card card-body shadow-sm">
            <input asp-for="Id" type="hidden" />
            <partial name="_NotFormu" model="Model" />

            <div class="d-flex gap-2">
                <button type="submit" class="btn btn-primary">Değişiklikleri Kaydet</button>
                <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\Details.cshtml`:

```cshtml
@model Not

@{
    ViewData["Title"] = "Not Ayrıntısı";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <h1>Not Ayrıntısı</h1>

        <div class="card shadow-sm">
            <div class="card-body">
                <h2 class="h4">@Model.Baslik</h2>
                <p>@(Model.Icerik ?? "İçerik yazılmamış.")</p>
                <span class="badge @(Model.OnemliMi ? "text-bg-danger" : "text-bg-secondary")">
                    @(Model.OnemliMi ? "Önemli" : "Normal")
                </span>
            </div>
        </div>

        <a asp-action="Index" class="btn btn-outline-secondary mt-3">Listeye Dön</a>
    </div>
</div>
```

`C:\Projeler_test\IlkGorevUygulamam\IlkGorevUygulamam.Web\Views\Notlar\Delete.cshtml`:

```cshtml
@model Not

@{
    ViewData["Title"] = "Notu Sil";
}

<div class="row justify-content-center">
    <div class="col-lg-7">
        <div class="alert alert-warning">Bu notu silmek istediğine emin misin?</div>

        <div class="card card-body shadow-sm mb-3">
            <h1 class="h4">@Model.Baslik</h1>
            <p class="mb-0">@(Model.Icerik ?? "İçerik yazılmamış.")</p>
        </div>

        <form asp-action="Delete" asp-route-id="@Model.Id" method="post">
            <button type="submit" class="btn btn-danger">Evet, Sil</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Vazgeç</a>
        </form>
    </div>
</div>
```

Bütün dosyalar hazır olduktan sonra `_Layout.cshtml` menüsüne Notlar bağlantısını ekle:

```cshtml
<li class="nav-item">
    <a class="nav-link" asp-controller="Notlar" asp-action="Index">Notlar</a>
</li>
```

---

## Uygulamanın son kontrolü

Notlar bölümünü şu adımlarla kontrol et:

1. Başlığı boş bir not göndermeyi dene; doğrulama mesajı gelmeli.
2. “Migration sırasını unutma” başlıklı önemli bir not ekle.
3. “Form kontrolü” başlıklı normal bir not daha ekle.
4. İlk notu açıp içeriğini düzenle.
5. `migration` kelimesiyle ara.
6. Yalnız Önemli filtresini seç.
7. İkinci notu onay sayfasından sil.
8. Uygulamayı kapatıp yeniden aç.
9. Kalan notun hâlâ veritabanından geldiğini doğrula.

Görev formunda bir stajyer seç ve formu açık bırak. Stajyeri başka bir sekmede pasif yapıp görevi kaydet. Seçim alanının altında doğrulama mesajı görünmelidir. Ardından aktif bir stajyer seçerek kaydı tamamla.

Dört tablodaki kayıt sayılarını kontrol et:

```sql
SELECT
    (SELECT COUNT(*) FROM "Duyurular") AS "DuyuruSayisi",
    (SELECT COUNT(*) FROM "Gorevler") AS "GorevSayisi",
    (SELECT COUNT(*) FROM "Stajyerler") AS "StajyerSayisi",
    (SELECT COUNT(*) FROM "Notlar") AS "NotSayisi";
```

Migration sırasını görmek için çözüm kökünde şu komutu çalıştırabilirsin:

```powershell
dotnet ef migrations list --project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj --startup-project .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj
```

Listede hazır ilk migration'ın ardından şu adları sırayla görmelisin:

- `GorevTablosunuEkle`
- `StajyerTablosunuEkle`
- `GoreveStajyerEkle`
- `NotTablosunuEkle`

Projeyi son kez derle:

```powershell
dotnet build .\IlkGorevUygulamam.Web\IlkGorevUygulamam.Web.csproj -c Release
```

Derleme bittikten sonra açık kalan derleme hizmetlerini kapat:

```powershell
dotnet build-server shutdown
```

Uygulamada Duyuru, Görev, Stajyer ve Not kayıtları PostgreSQL'de tutulur. Görevler bir stajyere atanabilir; stajyer silindiğinde görev korunur. Yeni bir kayıt türü eklenirken sırasıyla model, DbContext ayarı, migration, controller ve view dosyaları hazırlanır.

Bir hata oluştuğunda son değiştirilen bölümü kontrol et. Yeni tablo görünmüyorsa migration dosyasına ve migration geçmişine bak. Sayfa açılmıyorsa action ve view adlarını karşılaştır. Form değerleri kaydolmuyorsa `ModelState` ile `SaveChangesAsync` satırını kontrol et. Liste boşsa sorguyu ve kullanılan veritabanı adını doğrula.

Son kontrol için iki görev, iki stajyer ve iki not kaydı ekle. Görevlerden birini stajyere ata, diğerini atamasız bırak. Stajyerlerden birini pasif yap. Notlardan birini önemli olarak işaretle. Uygulamayı kapatıp yeniden aç. Dört bölümdeki kayıtlar değişmeden geliyorsa veritabanı bağlantısı ve migration'lar çalışıyor demektir.
