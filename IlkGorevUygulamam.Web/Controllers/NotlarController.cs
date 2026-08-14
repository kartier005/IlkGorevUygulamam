using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers
{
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
                sorgu = sorgu.Where(not => not.OnemliMi == onemliMi.Value);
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
            if (notKaydi == null)
            {
                return NotFound();
            }
            return View(notKaydi);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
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
                new object[] { id }, cancellationToken);

            if (notKaydi == null)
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
                new object[] { id }, cancellationToken);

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
                new object[] { id }, cancellationToken);

            if (notKaydi is null)
            {
                return NotFound();
            }
            _dbContext.Notlar.Remove(notKaydi);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}