using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Models.PrimeVideo;

namespace PrimeVideoApp.Controllers;

[Authorize]   // cualquier usuario autenticado puede consultar el catalogo
public class CatalogoController : Controller
{
    private readonly PrimeVideoDbContext _db;
    public CatalogoController(PrimeVideoDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? titulo, string? tipo)
    {
        var query = _db.Contents.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(titulo))
            query = query.Where(c => EF.Functions.ILike(c.Title, $"%{titulo}%"));

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(c => c.ContentType == tipo);

        ViewBag.Tipos = await _db.Contents.Select(c => c.ContentType).Distinct().OrderBy(t => t).ToListAsync();
        ViewBag.Titulo = titulo;
        ViewBag.Tipo = tipo;

        var lista = await query.OrderBy(c => c.Title).ToListAsync();
        return View(lista);
    }

    public async Task<IActionResult> Details(int id)
    {
        var content = await _db.Contents.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
        return content == null ? NotFound() : View(content);
    }
}

