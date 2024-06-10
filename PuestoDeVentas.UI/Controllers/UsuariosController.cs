using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PuestoDeVentas.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly PuestoDeVentas.BL.IAdministradorDeUsuarios ElAdministrador;


        public UsuariosController(PuestoDeVentas.BL.IAdministradorDeUsuarios administrador)
        {
            ElAdministrador = administrador;
        }

        // GET: UsuariosController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LoginGoogle(string returnUrl = "Home/Index")
        {
            var properties = new AuthenticationProperties { RedirectUri = returnUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string clave)
        {
            var usuario = ElAdministrador.ObtenElUsuario(correo, clave);

            if (TempData["IntentosFallidos"] == null)
            {
                TempData["IntentosFallidos"] = 0;
            }

            int intentosFallidos = (int)TempData["IntentosFallidos"];

            if (correo == "google" && clave == "google")
            {
                var properties = new AuthenticationProperties
                {
                    RedirectUri = Url.Action("GoogleLoginCallback")
                };
                return Challenge(properties, "Google");
            }

            if (intentosFallidos < 3)
            {
                if (usuario != null && !ElAdministrador.CompruebeSiEstaBloqueado(correo))
                {
                    ElAdministrador.NotifiqueElIngresoAlUsuario(usuario);
                    TempData.Remove("IntentosFallidos");
                    ElAdministrador.ElimineElBloqueoDelUsuario(usuario);
                    HttpContext.Session.SetString("Username", correo);

                    return RedirectToAction("Index", "Home");
                }
                else if (ElAdministrador.ExisteElCorreoDelUsuario(correo) && !ElAdministrador.CompruebeSiEstaBloqueado(correo))
                {
                    intentosFallidos++;
                    TempData["IntentosFallidos"] = intentosFallidos;
                    TempData.Keep("IntentosFallidos");

                    if (intentosFallidos == 3)
                    {
                        ElAdministrador.BloqueaElUsuario(correo);
                        TempData["ErrorMessage"] = "Usuario bloqueado.";
                        TempData["IntentosFallidos"] = 0;
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Correo electrónico o contraseña incorrectos.";
                        return RedirectToAction("Login");
                    }
                }
                else if (ElAdministrador.CompruebeSiEstaBloqueado(correo))
                {                     
                        ElAdministrador.NotifiqueElIntentoDeIngresoAlUsuarioBloqueado(correo);
                    
                    TempData["ErrorMessage"] = "Usuario bloqueado.";
                    return RedirectToAction("Login");
                }
                else
                {
                    TempData["ErrorMessage"] = "Correo electrónico o contraseña incorrectos.";
                    return RedirectToAction("Login");
                }
            }
            else
            {
                return RedirectToAction("Login");
            }
        }


        // GET: UsuariosController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuariosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuariosController/Create
        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult Create(Model.Usuario usuario)
        {
            try
            {
                ElAdministrador.AgregaElUsuario(usuario);
                return RedirectToAction(nameof(Login));
            }
            catch (Exception excepcion)
            {
                TempData["ErrorMessage"] = excepcion.Message;
                return View();
            }
        }

        // GET: UsuariosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UsuariosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuariosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsuariosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
