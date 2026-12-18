using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;
using PrimeVideoApp.Models.PrimeVideo;

namespace PrimeVideoApp.Controllers;

[Authorize]
public class FavoritosController : Controller
{
    private readonly AppIdentityContext _identity;
    private readonly PrimeVideoDbContext _db;
    public FavoritosController(AppIdentityContext identity, PrimeVideoDbContext db)
    { _identity = identity; _db = db; }

    public async Task<IActionResult> Index()
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var favs = await _identity.Favoritos.Where(f => f.UserId == uid)
            .OrderByDescending(f => f.FechaRegistro).ToListAsync();

        var ids = favs.Select(f => f.IdContenido).ToList();
        var contenidos = await _db.Contents.Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id);

        ViewBag.Contents = contenidos;
        return View(favs);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Agregar(int idContenido)
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var existe = await _identity.Favoritos.AnyAsync(f => f.UserId == uid && f.IdContenido == idContenido);
        if (!existe && await _db.Contents.AnyAsync(c => c.Id == idContenido))
        {
            _identity.Favoritos.Add(new Favorito { UserId = uid, IdContenido = idContenido, FechaRegistro = DateTime.UtcNow });
            await _identity.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Quitar(int id)
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var fav = await _identity.Favoritos.FirstOrDefaultAsync(f => f.IdFavorito == id && f.UserId == uid);
        if (fav != null) { _identity.Favoritos.Remove(fav); await _identity.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}

