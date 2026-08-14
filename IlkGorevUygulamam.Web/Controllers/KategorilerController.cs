using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using IlkGorevUygulamam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace IlkGorevUygulamam.Web.Controllers
{
    public class KategorilerController : Controller
    {
        private readonly IlkGorevUygulamamDbContext _dbContext;

        public KategorilerController(IlkGorevUygulamamDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index(
            string? arama,
            bool? aktifMi,
            CancellationToken cancellationToken)
        {
            var sorgu = _dbContext.Kategoriler
                .AsNoTracking()
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(arama))
            {
                var temizArama = arama.Trim();
                sorgu = sorgu.Where(kategoriAdi =>
                EF.Functions.ILike(kategoriAdi.Ad, $"%{temizArama}%"));
            }
            if (aktifMi.HasValue)
            {
                sorgu = sorgu.Where(kategori => kategori.AktifMi == aktifMi.Value);
            }
            var kategoriler = await sorgu
            .OrderBy(kategori => kategori.Ad)
            .ToListAsync(cancellationToken);

            ViewBag.Arama = arama;
            ViewBag.AktifMi = aktifMi;

            return View(kategoriler);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var kategori = await _dbContext.Kategoriler
                .AsNoTracking()
                .FirstOrDefaultAsync(kayit => kayit.Id == id);

            if (kategori is null)
            {
                return NotFound();
            }

            return View(kategori);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Kategori());

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori kategori)
        {
            if (!ModelState.IsValid)
            {
                return View(kategori);
            }

            kategori.Ad = kategori.Ad.Trim();

            _dbContext.Kategoriler.Add(kategori);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var kategori = await _dbContext.Kategoriler.FindAsync(id);

            if (kategori is null)
            {
                return NotFound();
            }

            return View(kategori);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategori kategori)
        {
            if (id != kategori.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(kategori);
            }
            var kayit = await _dbContext.Kategoriler.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            kayit.Ad = kategori.Ad.Trim();
            kayit.AktifMi = kategori.AktifMi;

            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Gorevler(int id, CancellationToken cancellationToken)
        {
            var kategori = await _dbContext.Kategoriler
                .AsNoTracking()
                .FirstOrDefaultAsync(kayit => kayit.Id == id, cancellationToken);
            if (kategori is null)
            {
                return NotFound();
            }

            var gorevler = await _dbContext.Gorevler
                .AsNoTracking()
                .Include(gorev => gorev.Stajyer)
                .Where(gorev => gorev.KategoriId == id)
                .OrderByDescending(gorev => gorev.Id)
                .ToListAsync(cancellationToken);
            var viewModel = new KategoriGorevleriViewModel
            {
                Kategori = kategori,
                Gorevler = gorevler,
                ToplamGorevSayisi = gorevler.Count,
                TamamlananGorevSayisi = gorevler.Count(gorev => gorev.TamamlandiMi),
                BekleyenGorevSayisi = gorevler.Count(gorev => !gorev.TamamlandiMi)
            };

            return View(viewModel);
        }
    }
}


