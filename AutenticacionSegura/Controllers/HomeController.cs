using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AutenticacionSegura.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Administrador"))
                    return RedirectToAction("PanelAdmin");

                if (User.IsInRole("Cliente"))
                    return RedirectToAction("PanelCliente");
            }
            return Redirect("/Identity/Account/Login"); // que la raíz sea directo el Login
        }

        public IActionResult Privacy()
        {
            return View();
        }

        //para proteger los roles 
        [Authorize(Roles = "Administrador")]
        public IActionResult PanelAdmin()
        {
            return View();
        }

        [Authorize(Roles = "Cliente")]
        public IActionResult PanelCliente()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
