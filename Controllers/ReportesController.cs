using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models.PrimeVideo;

namespace PrimeVideoApp.Controllers;

[Authorize(Roles = Roles.Administrador)]   // solo Administrador
public class ReportesController : Controller
{
    private readonly PrimeVideoDbContext _db;
    public ReportesController(PrimeVideoDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        // Reporte A: cantidad de contenido por tipo (GroupBy + Select + OrderBy)
        var porTipo = await _db.Contents
            .GroupBy(c => c.ContentType)
            .Select(g => new FilaReporte { Etiqueta = g.Key, Cantidad = g.Count() })
            .OrderByDescending(r => r.Cantidad)
            .ToListAsync();

        // Reporte B: Top 5 anios (Where + GroupBy + Select + OrderByDescending + Take)
        var topAnios = await _db.Contents
            .Where(c => c.ReleaseYear != null)
            .GroupBy(c => c.ReleaseYear)
            .Select(g => new FilaReporte { Etiqueta = g.Key!.Value.ToString(), Cantidad = g.Count() })
            .OrderByDescending(r => r.Cantidad)
            .ThenByDescending(r => r.Etiqueta)
            .Take(5)
            .ToListAsync();

        ViewBag.TopAnios = topAnios;
        return View(porTipo);
    }
}

public class FilaReporte
{
    public string Etiqueta { get; set; } = "";
    public int Cantidad { get; set; }
}

