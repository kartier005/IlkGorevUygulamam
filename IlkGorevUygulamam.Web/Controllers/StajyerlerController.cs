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
            // buyuk kucuk harf duyarlılıgı kaldırma
            var temizArama = arama.Trim().ToLower();

            sorgu = sorgu.Where(stajyer =>
                stajyer.AdSoyad.ToLower().Contains(temizArama) ||
                (stajyer.Bolum != null && stajyer.Bolum.ToLower().Contains(temizArama)));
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