using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IlkGorevUygulamam.Web.Controllers;

public class GorevlerController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public GorevlerController(IlkGorevUygulamamDbContext dbContext) => _dbContext = dbContext;

    public async Task<IActionResult> Index(
    string? arama,
    bool? tamamlandiMi,
    int? stajyerId,
    int? kategoriId,
    CancellationToken cancellationToken)
    {
        var sorgu = _dbContext.Gorevler
        .AsNoTracking()
        .Include(gorev => gorev.Stajyer)
        .Include(gorev => gorev.Kategori)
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
        if (stajyerId.HasValue)
        {
            sorgu = sorgu.Where(gorev => gorev.StajyerId == stajyerId.Value);
        }
        if (kategoriId.HasValue)
        {
            sorgu = sorgu.Where(gorev => gorev.KategoriId == kategoriId.Value);
        }
        var gorevler = await sorgu
        .OrderByDescending(gorev => gorev.Id)
        .ToListAsync(cancellationToken);
        ViewBag.Arama = arama;
        ViewBag.TamamlandiMi = tamamlandiMi;
        var stajyerler = await _dbContext.Stajyerler
            .AsNoTracking()
            .OrderBy(stajyer => stajyer.AdSoyad)
            .ToListAsync(cancellationToken);
        ViewBag.StajyerFiltresi = new SelectList(
            stajyerler,
            nameof(Stajyer.Id),
            nameof(Stajyer.AdSoyad),
            stajyerId);

        var kategoriler = await _dbContext.Kategoriler
            .AsNoTracking()
            .OrderBy(kategori => kategori.Ad)
            .ToListAsync(cancellationToken);
        ViewBag.KategoriFiltresi = new SelectList(
            kategoriler,
            nameof(Kategori.Id),
            nameof(Kategori.Ad),
            kategoriId);
        return View(gorevler);
    }
    [HttpGet]
    public async Task<IActionResult> Details(
    int id,
    CancellationToken cancellationToken)
    {
        var gorev = await _dbContext.Gorevler
        .AsNoTracking()
        .Include(gorev => gorev.Stajyer)
        .Include(gorev => gorev.Kategori)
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
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await StajyerSecenekleriniHazirlaAsync(null, cancellationToken);
        await KategoriListesiniHazirlaAsync();
        return View(new Gorev());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    Gorev gorev,
    CancellationToken cancellationToken)
    {
        await StajyerSeciminiDogrulaAsync(
            gorev.StajyerId,
            null,
            cancellationToken);
        await KategoriSeciminiDogrulaAsync(gorev.KategoriId,
            null,
            cancellationToken);
        if (!ModelState.IsValid)
        {
            await StajyerSecenekleriniHazirlaAsync(
                gorev.StajyerId,
                cancellationToken);
            await KategoriListesiniHazirlaAsync(gorev.KategoriId);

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
    await StajyerSecenekleriniHazirlaAsync(gorev.StajyerId, cancellationToken);
    await KategoriListesiniHazirlaAsync(gorev.KategoriId);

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
        var kayit = await _dbContext.Gorevler.FindAsync(
            new object[] { id },
            cancellationToken);

        if (kayit is null)
        {
            return NotFound();
        }

        await KategoriSeciminiDogrulaAsync(gorev.KategoriId, kayit.KategoriId, cancellationToken);

        if (!ModelState.IsValid)
        {
            await StajyerSecenekleriniHazirlaAsync(gorev.StajyerId, cancellationToken);
            await KategoriListesiniHazirlaAsync(gorev.KategoriId);
            _dbContext.Entry(kayit).State = EntityState.Detached;

            return View(gorev);
        }
        kayit.KategoriId = gorev.KategoriId;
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
        .Include(gorev => gorev.Stajyer)
        .Include(gorev => gorev.Kategori)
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
    [HttpGet]
    public async Task<IActionResult> Sayim(CancellationToken cancellationToken)
    {
        var gorevSayisi = await _dbContext.Gorevler
            .CountAsync(cancellationToken);

        return Content($"Veritabanında {gorevSayisi} gorev var. ");
    }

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

    private async Task KategoriListesiniHazirlaAsync(int? mevcutKategoriId = null)
    {
        var sorgu = _dbContext.Kategoriler
            .AsNoTracking()
            .AsQueryable();
        if (mevcutKategoriId.HasValue)
        {
            sorgu = sorgu.Where(kategori => kategori.AktifMi || kategori.Id == mevcutKategoriId.Value);
        }
        else
        {
            sorgu = sorgu.Where(kategori => kategori.AktifMi);
        }
        var kategoriler = await sorgu.OrderBy(kategori => kategori.Ad)
            .ToListAsync();
        ViewBag.Kategoriler = new SelectList(kategoriler, "Id", "Ad", mevcutKategoriId);
    }

    private async Task KategoriSeciminiDogrulaAsync(
        int? kategoriId,
        int? mevcutKategoriId,
        CancellationToken cancellationToken)
    {
        if (!kategoriId.HasValue)
        {
            return;
        }

        var secilebilirMi = await _dbContext.Kategoriler
            .AnyAsync(
                kategori =>
                    kategori.Id == kategoriId.Value &&
                    (kategori.AktifMi || kategori.Id == mevcutKategoriId),
                cancellationToken);
        
        if (!secilebilirMi)
        {
            ModelState.AddModelError(
                nameof(Gorev.KategoriId),
                "Seçtiğin kategori artık kullanılamıyor. Listeden yeniden seç.");
        }
    }
}