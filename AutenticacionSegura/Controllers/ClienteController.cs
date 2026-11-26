using Autenticacion3capasBM.Data;
using Autenticacion3capasBM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Autenticacion3capasBM.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class ClienteController:Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ClienteController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: obtiene los datos básicos del usuario autenticado y muestra el formulario
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return Challenge();
            }

            ViewBag.NombreCompleto = !string.IsNullOrWhiteSpace(usuario.NombreCompleto)
                ? usuario.NombreCompleto
                : usuario.UserName;
            ViewBag.Email = usuario.Email;
            ViewBag.UserName = usuario.UserName;

            return View(new CambiarPasswordViewModel());
        }

        // POST: valida la contraseña actual y actualiza a la nueva contraseña
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(CambiarPasswordViewModel model)
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return Challenge();
            }

            ViewBag.NombreCompleto = !string.IsNullOrWhiteSpace(usuario.NombreCompleto)
                ? usuario.NombreCompleto
                : usuario.UserName;
            ViewBag.Email = usuario.Email;
            ViewBag.UserName = usuario.UserName;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado = await _userManager.ChangePasswordAsync(
                usuario,
                model.PasswordActual,
                model.NuevaPassword);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                ViewBag.NombreCompleto = !string.IsNullOrWhiteSpace(usuario.NombreCompleto)
                    ? usuario.NombreCompleto
                    : usuario.UserName;
                ViewBag.Email = usuario.Email;
                ViewBag.UserName = usuario.UserName;
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(usuario);
            TempData["StatusMessage"] = "Tu contraseña se ha actualizado correctamente.";
            return RedirectToAction(nameof(Perfil));
        }
    }
}
