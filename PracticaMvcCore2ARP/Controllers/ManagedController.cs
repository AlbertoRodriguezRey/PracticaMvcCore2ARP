using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2ARP.Data;
using PracticaMvcCore2ARP.Models;
using PracticaMvcCore2ARP.Repositories;
using System.Security.Claims;

namespace PracticaMvcCore2ARP.Controllers
{
    public class ManagedController : Controller
    {
        public RepositoryLibros repo;
        public LibrosContext context;

        public ManagedController(RepositoryLibros repo, LibrosContext context)
        {
            this.repo = repo;
            this.context = context;
        }

        public async Task<IActionResult> Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var consulta = this.context.Usuarios.Where(x => x.Email == username);
            Usuarios user = await consulta.FirstOrDefaultAsync();

            if (user.Pass == password)
            {
                ClaimsIdentity identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

                Claim claimname = new Claim(ClaimTypes.Name, user.Nombre);
                identity.AddClaim(claimname);


                Claim claimid = new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString());
                identity.AddClaim(claimid);

                Claim claimfoto = new Claim(ClaimTypes.Locality, user.Foto.ToString());
                identity.AddClaim(claimfoto);

                Claim claimImagenPerfil = new Claim(ClaimTypes.Email, username);
                identity.AddClaim(claimImagenPerfil);

                Claim claimapellido = new Claim("Apellido", user.Apellido);
                identity.AddClaim(claimapellido);



                ClaimsPrincipal userPrincipal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, userPrincipal);

                string controller = TempData["controller"].ToString();
                string action = TempData["action"].ToString();

                if (TempData["id"] != null)
                {
                    string id = TempData["id"].ToString();
                    return RedirectToAction(action, controller, new { id = id });

                }
                else
                {
                    return RedirectToAction(action, controller);
                }

            }
            else
            {
                ViewData["MENSAJE"] = "Usuario/Password incorrectos";
                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Libros");
        }
    }
}
