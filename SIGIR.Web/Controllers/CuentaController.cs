using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIR.Web.Security;
using SIGIR.Web.ViewModels;

namespace SIGIR.Web.Controllers;

public class CuentaController(DemoCredentialService usuarios) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Ingresar() => View(new IngresarVm());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ingresar(IngresarVm form)
    {
        if (!ModelState.IsValid) return View(form);
        var rol = usuarios.Validar(form.Usuario, form.Clave);
        if (rol is null)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(form);
        }
        var claims = new[] {
            new Claim(ClaimTypes.Name, form.Usuario.Trim().ToLowerInvariant()),
            new Claim(ClaimTypes.Role, rol)
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = false });
        return RedirectToAction("Index", rol == "Administrador" ? "Home" : "Productos");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Ingresar));
    }

    [AllowAnonymous]
    public IActionResult Denegado() => View();
}
