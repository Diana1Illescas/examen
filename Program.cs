using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models.PrimeVideo;
using PrimeVideoApp.Services;

var builder = WebApplication.CreateBuilder(args);

// 1) Contexto Database First (negocio)
builder.Services.AddDbContext<PrimeVideoDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoConnection")));

// 2) Contexto Identity (independiente)
builder.Services.AddDbContext<AppIdentityContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("IdentityConnection")));

// 3) Identity + roles + UI por defecto (se sobreescribe con Areas/Identity/Pages)
builder.Services.AddDefaultIdentity<IdentityUser>(o =>
    {
        o.SignIn.RequireConfirmedAccount = false;   // true si activa el extra de SMTP
        o.Password.RequireDigit = true;
        o.Password.RequiredLength = 8;
        o.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityContext>();

// 4) Correo SMTP (extra)
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

// 5) Google (extra): solo se registra si hay credenciales
var gid = builder.Configuration["Authentication:Google:ClientId"];
var gsec = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(gid) && !string.IsNullOrWhiteSpace(gsec))
{
    builder.Services.AddAuthentication().AddGoogle(g =>
    {
        g.ClientId = gid;
        g.ClientSecret = gsec;
    });
}

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Seed de roles y usuario administrador
using (var scope = app.Services.CreateScope())
{
    try { await Seed.InicializarAsync(scope.ServiceProvider); }
    catch (Exception ex)
    {
        // Ocurre si aun no se aplico la migracion (dotnet ef database update)
        app.Logger.LogWarning(ex, "Seed omitido: aplique primero la migracion de Identity.");
    }
}

app.Run();
