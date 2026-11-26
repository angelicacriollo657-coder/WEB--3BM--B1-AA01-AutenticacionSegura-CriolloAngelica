using Autenticacion3capasBM.Data;
using Autenticacion3capasBM.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Autenticacion3capasBM.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController:Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Usuarios()
        {
            var usuarios = _userManager.Users.ToList();

            var lista = new List<UsuarioAdminViewModel>();

            foreach (var usuario in usuarios)
            {
                var roles =
                    await _userManager.GetRolesAsync(usuario);

                lista.Add(new UsuarioAdminViewModel
                {
                    Id = usuario.Id,
                    Nombre = !string.IsNullOrWhiteSpace(usuario.NombreCompleto)
                        ? usuario.NombreCompleto
                        : usuario.UserName,
                    Correo = usuario.Email,
                    Rol = roles.FirstOrDefault(),

                    Bloqueado =
                        usuario.LockoutEnd != null &&
                        usuario.LockoutEnd > DateTimeOffset.Now
                });
            }

            return View(lista);
        }

        //POST's
        //bloquea un usuario para que no pueda iniciar sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bloquear(string id)
        {
            //para evitar bloquearse a uno mismo
            var adminActual = _userManager.GetUserId(User);
            if (adminActual == id)
            {
                TempData["Error"] = "No puedes modificar tu propia cuenta.";
                return RedirectToAction(nameof(Usuarios));
            }

            //busca el usuario por id
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            usuario.LockoutEnd = DateTimeOffset.Now.AddYears(100);

            await _userManager.UpdateAsync(usuario);

            return RedirectToAction(nameof(Usuarios));
        }

        //desbloquear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desbloquear(string id)
        {
            var usuario =
                await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            usuario.LockoutEnd = null;

            await _userManager.UpdateAsync(usuario);

            return RedirectToAction(nameof(Usuarios));
        }

        //cambiar rol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string id)
        {
            var usuario =
                await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return NotFound();

            var rolesActuales =
                await _userManager.GetRolesAsync(usuario);

            await _userManager.RemoveFromRolesAsync(
                usuario,
                rolesActuales);

            if (rolesActuales.Contains("Cliente"))
            {
                await _userManager.AddToRoleAsync(
                    usuario,
                    "Administrador");
            }
            else
            {
                await _userManager.AddToRoleAsync(
                    usuario,
                    "Cliente");
            }

            return RedirectToAction(nameof(Usuarios));
        }


    }
}
