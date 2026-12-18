using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PrimeVideoApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
}
