using IlkGorevUygulamam.Web.Data;
using IlkGorevUygulamam.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Controllers;

public class DuyurularController : Controller
{
    private readonly IlkGorevUygulamamDbContext _dbContext;

    public DuyurularController(IlkGorevUygulamamDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var duyurular = await _dbContext.Duyurular
            .AsNoTracking()
            .OrderBy(duyuru => duyuru.Id)
            .ToListAsync(cancellationToken);

        return View(duyurular);
    }
}
