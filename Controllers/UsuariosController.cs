using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;

namespace PrimeVideoApp.Controllers;

// Asignacion CONTROLADA de roles: solo un Administrador puede cambiarlos.
[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : Controller
{
    private readonly UserManager<IdentityUser> _users;
    private readonly RoleManager<IdentityRole> _roles;
    public UsuariosController(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles)
    { _users = users; _roles = roles; }

    public async Task<IActionResult> Index()
    {
        var lista = new List<(IdentityUser Usuario, IList<string> Roles)>();
        foreach (var u in await _users.Users.OrderBy(u => u.Email).ToListAsync())
            lista.Add((u, await _users.GetRolesAsync(u)));
        ViewBag.RolesDisponibles = await _roles.Roles.Select(r => r.Name!).ToListAsync();
        return View(lista);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarRol(string userId, string rol)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user == null || !await _roles.RoleExistsAsync(rol)) return NotFound();

        // Un usuario tiene un unico rol: se quitan los actuales y se asigna el nuevo
        var actuales = await _users.GetRolesAsync(user);
        // Evita que el admin se quite su propio rol por error
        if (user.UserName == User.Identity!.Name && rol != Roles.Administrador)
        {
            TempData["Mensaje"] = "No puede quitarse su propio rol de Administrador.";
            return RedirectToAction(nameof(Index));
        }
        await _users.RemoveFromRolesAsync(user, actuales);
        await _users.AddToRoleAsync(user, rol);
        TempData["Mensaje"] = $"Rol de {user.Email} actualizado a {rol}.";
        return RedirectToAction(nameof(Index));
    }
}
